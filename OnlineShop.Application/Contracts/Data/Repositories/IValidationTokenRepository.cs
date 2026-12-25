using OnlineShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Contracts.Data.Repositories
{
    public interface IValidationTokenRepository
    {
        public void CreateToken(VerificationToken verificationToken);

        public Task<VerificationToken> GetToken(string token);
    }
}
