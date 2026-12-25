using OnlineShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Contracts.Data.Repositories
{
    public interface IUserRepository
    {
        public Task CreateUser(User user);

        public Task<User?> GetUserBySeqId(int seqId);

    }
}
