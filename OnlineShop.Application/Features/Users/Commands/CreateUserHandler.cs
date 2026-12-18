using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Database.Entities;
using System.Net;
using System.Net.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnlineShop.Application.Features.Products.Commands.CreateProductSPUHandler;
using static OnlineShop.Application.Features.Users.Commands.CreateUserHandler;
using OnlineShop.Application.Contracts.Data.Repositories;

namespace OnlineShop.Application.Features.Users.Commands
{
    public class CreateUserHandler : IRequestHandler<CreateUserRequest, Result<User>>
    {
        public record CreateUserRequest(string account, string password, string name, string phone, string gender, string address) : IRequest<Result<User>>;

        public IUserRepository userRepository { get; set; }
        public IValidationTokenRepository validationTokenRepository { get; set; }

        public CreateUserHandler(IUserRepository userRepository, IValidationTokenRepository validationTokenRepository)
        {
            this.userRepository = userRepository;
            this.validationTokenRepository = validationTokenRepository;
        }

        public async Task<Result<User>> Handle(CreateUserRequest request, CancellationToken cancellationToken)
        {
            User user = new User()
            {
                Account = request.account,
                Name = request.name,
                Phone = request.phone,
                Gender = request.gender,
                Address = request.address,

                Accounts = new List<Account>() {
                    new Account() {
                        Password = Cryptography.Hash(request.password),
                        Provider = "local",
                        ProviderEmail = request.account,
                    }
                },
            };

            await userRepository.CreateUser(user);
            VerificationToken verificationToken = CreateUserToken(user);
            validationTokenRepository.CreateToken(verificationToken);
            Sendmail(request.account, verificationToken.Token);
            return Result<User>.Success(user);
        }


        public void Sendmail(string email, string token)
        {
            string senderEmail = "panthercookie@gmail.com";
            string appPassword = "vtsy ispb huee nyex"; // 16 碼應用程式密碼
            string recipientEmail = "panthercookie@gmail.com";

            using var mail = new MailMessage();
            mail.From = new MailAddress(senderEmail, "Yen");
            mail.To.Add(recipientEmail);
            mail.Subject = "Csharp test email";
            mail.Body = $"<h1>Hello</h1><p>這是透過 C# 與 Gmail 寄出的測試信件。</p><a href='http://localhost:5139/api/user/active?token={token}'>啟用連結</a>";
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(senderEmail, appPassword),
                EnableSsl = true
            };

            smtp.Send(mail);
        }


        public VerificationToken CreateUserToken(User user)
        {
            VerificationToken verificationToken = new VerificationToken();
            verificationToken.UserId = user.SeqId;
            verificationToken.Purpose = "啟用帳號";
            verificationToken.Token = Guid.NewGuid().ToString();
            verificationToken.ExpiresAt = DateTime.UtcNow.AddMinutes(10);

            return verificationToken;
        }

    }
}
