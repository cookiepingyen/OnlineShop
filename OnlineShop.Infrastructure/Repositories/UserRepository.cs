using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        public DBContext db;
        public UserRepository(DBContext db)
        {
            this.db = db;
        }

        public async Task CreateUser(User user)
        {
            db.Users.Add(user);
        }

        public Task<User?> GetUserBySeqId(int seqId)
        {
            return db.Users.FirstOrDefaultAsync(x => x.SeqId == seqId);
        }

        public Task<bool> IsAccountRegistered(Email email, CancellationToken cancellationToken = default)
        {
            // 資料庫欄位為不分大小寫的定序（CI），Email 本身也已正規化為小寫
            return db.Users.AnyAsync(x => x.Account == email.Value, cancellationToken);
        }
    }
}
