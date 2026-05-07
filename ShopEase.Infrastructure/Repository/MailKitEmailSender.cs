using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models.Email;

namespace ShopEase.Infrastructure.Repository
{
   
    public sealed class MailKitEmailSender : IEmailSender
    {
        private readonly EmailOptions _opts;

        public MailKitEmailSender(IOptions<EmailOptions> opts)
        {
            _opts = opts.Value;
        }

        public async Task SendAsync(EmailRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.To))
                throw new ArgumentException("Recipient address is required.", nameof(request.To));

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_opts.FromName, _opts.FromAddress));
            message.To.Add(MailboxAddress.Parse(request.To));
            message.Subject = request.Subject ?? string.Empty;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = request.HtmlBody ?? string.Empty
            };

            // Attachments (validate and stream)
            if (request.Attachments != null)
            {
                foreach (var file in request.Attachments)
                {
                    if (file.Length <= 0) continue;

                    // Optional: basic validation (size/type)
                    if (file.Length > 25 * 1024 * 1024) // 25 MB per file example
                        throw new InvalidOperationException($"Attachment {file.FileName} is too large.");

                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms, ct);
                    ms.Position = 0;

                    bodyBuilder.Attachments.Add(file.FileName, ms.ToArray(), ContentType.Parse(file.ContentType));
                }
            }

            message.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();

            // Recommended: explicit cancellation token on network ops
            await smtp.ConnectAsync(_opts.SmtpHost, _opts.SmtpPort,
                _opts.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto, ct);

            if (!string.IsNullOrEmpty(_opts.Username))
            {
                await smtp.AuthenticateAsync(_opts.Username, _opts.Password, ct);
            }

            await smtp.SendAsync(message, ct);
            await smtp.DisconnectAsync(true, ct);
        }
    }
}
