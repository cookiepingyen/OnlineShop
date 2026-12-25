using MediatR;
using OnlineShop.Application.Common.Exceptions;
using OnlineShop.Application.Common.Models;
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
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.ValueObjects;
using OnlineShop.Application.Contracts.Data;

namespace OnlineShop.Application.Features.Users.Commands
{
    public class CreateUserHandler : IRequestHandler<CreateUserRequest, Result<User>>
    {
        public record CreateUserRequest(string account, string password, string name, string phone, string gender, string address) : IRequest<Result<User>>;

        public IUserRepository userRepository { get; set; }
        public IValidationTokenRepository validationTokenRepository { get; set; }
        public IUnitOfWork unitOfWork;
        public CreateUserHandler(IUserRepository userRepository, IValidationTokenRepository validationTokenRepository, IUnitOfWork unitOfWork)
        {
            this.userRepository = userRepository;
            this.validationTokenRepository = validationTokenRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<User>> Handle(CreateUserRequest request, CancellationToken cancellationToken)
        {

            // 交易由 TransactionBehavior 統一處理：回傳 Success 時 Commit，Failure 或例外時 Rollback

            // 1. Email 格式驗證（由 Email 值物件負責）
            if (!Email.TryCreate(request.account, out Email? email, out string? emailError))
                return Result<User>.Failure(Error.Validation("User.InvalidEmail", emailError));

            // 2. 帳號重複檢查
            if (await userRepository.IsAccountRegistered(email, cancellationToken))
                return Result<User>.Failure(Error.Conflict("User.EmailAlreadyRegistered", "此 Email 已被註冊"));

            User user = User.Register(email, Cryptography.Hash(request.password), request.name, request.phone, request.gender, request.address);
            await userRepository.CreateUser(user);
            try
            {
                await this.unitOfWork.SaveChangesAsync(cancellationToken);   // 第一次存檔：由資料庫產生 user.Id / user.SeqId
            }
            catch (UniqueConstraintViolationException)
            {
                // 2 的檢查與寫入之間，若有另一個請求搶先註冊同一個 Email，會被資料庫唯一索引 UX_User_Account 擋下
                return Result<User>.Failure(Error.Conflict("User.EmailAlreadyRegistered", "此 Email 已被註冊"));
            }

            VerificationToken verificationToken = VerificationToken.Create(user.SeqId, "建立帳號");
            validationTokenRepository.CreateToken(verificationToken);
            Sendmail(email.Value, verificationToken.Token);
            await this.unitOfWork.SaveChangesAsync(cancellationToken);   // 第二次存檔：寫入 VerificationToken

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

    }
}
