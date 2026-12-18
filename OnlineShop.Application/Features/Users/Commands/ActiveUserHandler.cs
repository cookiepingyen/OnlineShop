using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Database.Entities;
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

        public ActiveUserHandler(IValidationTokenRepository validationTokenRepository, IUserRepository userRepository)
        {
            this.validationTokenRepository = validationTokenRepository;
            UserRepository = userRepository;
        }


        public record ActiveUserRequest(string token) : IRequest<Result<string>>;
        public async Task<Result<string>> Handle(ActiveUserRequest request, CancellationToken cancellationToken)
        {
            VerificationToken verificationToken = await validationTokenRepository.GetToken(request.token);

            if (DateTime.UtcNow > verificationToken.ExpiresAt)
                return Result<string>.Failure(Error.Validation("401", "無效的驗證連結"));

            UserRepository.ActivateUser(verificationToken.User);

            return Result<string>.Success("激活成功");
        }


    }
}
