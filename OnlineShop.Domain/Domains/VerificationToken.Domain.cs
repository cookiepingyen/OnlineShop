using OnlineShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Domain.Entities
{
    public partial class VerificationToken
    {
        public static VerificationToken Create(int UserId, string Purpose)
        {
            VerificationToken verification = new VerificationToken()
            {
                UserId = UserId,
                Purpose = Purpose,
                Token = Guid.NewGuid().ToString(),
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            };

            return verification;
        }
    }
}
