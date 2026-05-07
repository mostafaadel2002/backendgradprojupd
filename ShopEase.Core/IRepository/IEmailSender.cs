using ShopEase.Core.Models.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.IRepository
{
    public interface IEmailSender
    {
        Task SendAsync(EmailRequest request, CancellationToken ct = default);

    }
}
