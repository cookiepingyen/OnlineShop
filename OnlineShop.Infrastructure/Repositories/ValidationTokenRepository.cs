using System;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Contracts.Data.Repositories;

namespace OnlineShop.Infrastructure.Repositories
{
    public class ValidationTokenRepository : IValidationTokenRepository
    {
        public DBContext db;

        public ValidationTokenRepository(DBContext db)
        {
            this.db = db;
        }

        public void CreateToken(VerificationToken verificationToken)
        {
            db.VerificationTokens.Add(verificationToken);
        }

        public Task<VerificationToken> GetToken(string token)
        {
            return db.VerificationTokens.FirstOrDefaultAsync(x => x.Token == token);
        }
    }
}
