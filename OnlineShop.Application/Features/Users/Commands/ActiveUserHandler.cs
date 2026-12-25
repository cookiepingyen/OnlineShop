using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnlineShop.Application.Features.Users.Commands.ActiveUserHandler;

namespace OnlineShop.Application.Features.Users.Commands
{
    public class ActiveUserHandler : IRequestHandler<ActiveUserRequest, Result<string>>
    {
        public IValidationTokenRepository validationTokenRepository { get; set; }
        public IUserRepository UserRepository { get; set; }
        public IUnitOfWork unitOfWork;

        public ActiveUserHandler(IValidationTokenRepository validationTokenRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            this.validationTokenRepository = validationTokenRepository;
            UserRepository = userRepository;
            this.unitOfWork = unitOfWork;
        }


        public record ActiveUserRequest(string token) : IRequest<Result<string>>;
        public async Task<Result<string>> Handle(ActiveUserRequest request, CancellationToken cancellationToken)
        {
            VerificationToken verificationToken = await validationTokenRepository.GetToken(request.token);
            if (verificationToken == null)
                return Result<string>.Failure(Error.Validation("401", "無效的驗證連結"));

            if (DateTime.UtcNow > verificationToken.ExpiresAt)
                return Result<string>.Failure(Error.Validation("401", "無效的驗證連結"));

            // VerificationToken 與 User 是不同的 Aggregate：只透過 UserId 參照，再由 User 自己的 Repository 讀取
            User user = await UserRepository.GetUserBySeqId(verificationToken.UserId);
            if (user == null)
                return Result<string>.Failure(Error.NotFound("404", "找不到對應的使用者"));

            user.Activate();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<string>.Success("激活成功");
        }


    }
}
