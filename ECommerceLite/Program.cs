using CloudinaryDotNet;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models.usermodels;
using ShopEase.Infrastructure.DBcontext;
using ShopEase.Infrastructure.Repository;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using StackExchange.Redis;
using ShopEase.Core.Models.Email;
using Microsoft.OpenApi.Models;

namespace ECommerceLite
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // --- 1. DATABASES (SQL & REDIS) ---
            builder.Services.AddDbContext<ApplicationDBcontext>(options =>
            {
                options.UseLazyLoadingProxies()
                       .UseSqlServer(builder.Configuration.GetConnectionString("ccsd"));
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var connString = builder.Configuration.GetConnectionString("Redis")
                                 ?? throw new Exception("Cannot get Redis connection string");

                var configuration = ConfigurationOptions.Parse(connString, true);

                // CHANGE THIS TO FALSE to test if your plan supports SSL
                configuration.Ssl = false;
                configuration.AbortOnConnectFail = false;

                return ConnectionMultiplexer.Connect(configuration);
            });

            // --- 2. IDENTITY CONFIGURATION ---
            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options => {
                options.Password.RequiredLength = 5;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
            })
            .AddEntityFrameworkStores<ApplicationDBcontext>()
            .AddDefaultTokenProviders();

            // --- 3. AUTHENTICATION (JWT) ---
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                };
            });

            builder.Services.AddAuthorization();

            // Handle API-friendly 401/403 instead of Identity Cookie Redirects
            builder.Services.ConfigureApplicationCookie(o =>
            {
                o.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = ctx => {
                        ctx.Response.StatusCode = 401;
                        return Task.CompletedTask;
                    },
                    OnRedirectToAccessDenied = ctx => {
                        ctx.Response.StatusCode = 403;
                        return Task.CompletedTask;
                    }
                };
            });

            // --- 4. REPOSITORIES & SERVICES ---
            builder.Services.AddTransient(typeof(Irepository<>), typeof(repository<>));
            builder.Services.AddScoped<IOrederRepository, OrederRepository>();
            builder.Services.AddScoped<IPhotoService, PhotoService>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<IJWT, JWT>();

            // Email
            builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
            builder.Services.AddTransient<IEmailSender, MailKitEmailSender>();

            // Cloudinary
            var cloudinaryAccount = new Account(
                builder.Configuration["CloudinarySettings:CloudName"],
                builder.Configuration["CloudinarySettings:ApiKey"],
                builder.Configuration["CloudinarySettings:ApiSecret"]
            );
            builder.Services.AddSingleton(new Cloudinary(cloudinaryAccount));

            // --- 5. CONTROLLERS & CORS ---
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddControllers(options =>
            {
                options.CacheProfiles.Add("D30", new CacheProfile() { Duration = 30 });
            })
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            builder.Services.AddResponseCaching();
            builder.Services.AddEndpointsApiExplorer();

            // --- 6. SWAGGER ---
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopEase API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token like: Bearer {your token}"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] {}
                    }
                });
            });

            // --- 7. PIPELINE ---
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAngular"); // Always after HttpsRedirection, before Auth

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}