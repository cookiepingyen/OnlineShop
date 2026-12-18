using System;
using OnlineShop.Database;
using OnlineShop.Database.Entities;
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

        public async Task CreateToken(VerificationToken verificationToken)
        {
            db.VerificationTokens.Add(verificationToken);
            await db.SaveChangesAsync();
        }

        public Task<VerificationToken> GetToken(string token)
        {
            return db.VerificationTokens.Include(x => x.User).FirstOrDefaultAsync(x => x.Token == token);
        }
    }
}
