using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Database;
using OnlineShop.Database.Entities;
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
            await db.SaveChangesAsync();
        }

        public async Task ActivateUser(User user)
        {
            user.IsActive = true;
            await db.SaveChangesAsync();
        }
    }
}
