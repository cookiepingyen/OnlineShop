using OnlineShop.Domain.Entities;
using OnlineShop.Domain.ValueObjects;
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

        /// <summary>此 Email 是否已被註冊為帳號</summary>
        public Task<bool> IsAccountRegistered(Email email, CancellationToken cancellationToken = default);

    }
}
