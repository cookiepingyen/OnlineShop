using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Domain.Entities;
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
    }
}
