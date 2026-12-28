using MediatR;
using OnlineShop.Domain.Events;
using System.Net;
using System.Net.Mail;

namespace OnlineShop.Application.Features.Users.EventHandlers
{
    /// <summary>
    /// 建立驗證 Token 後寄送啟用信。由 Outbox 背景服務在交易 Commit 後觸發，
    /// 不需要知道是哪個 RequestHandler 或哪個進入點建立了 Token。
    /// </summary>
    public sealed class SendVerificationEmailHandler : INotificationHandler<VerificationTokenCreatedDomainEvent>
    {
        public async Task Handle(VerificationTokenCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            string senderEmail = "";
            string appPassword = ""; // 16 碼應用程式密碼
            string recipientEmail = "";

            using var mail = new MailMessage();
            mail.From = new MailAddress(senderEmail, "Yen");
            mail.To.Add(recipientEmail);
            mail.Subject = "Csharp test email";
            mail.Body = $"<h1>Hello</h1><p>這是透過 C# 與 Gmail 寄出的測試信件。</p><a href='http://localhost:5139/api/user/active?token={notification.Token}'>啟用連結</a>";
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(senderEmail, appPassword),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail, cancellationToken);
        }
    }
}
