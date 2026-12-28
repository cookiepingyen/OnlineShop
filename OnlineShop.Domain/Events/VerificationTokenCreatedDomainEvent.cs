using OnlineShop.Domain.Common;

namespace OnlineShop.Domain.Events
{
    public sealed record VerificationTokenCreatedDomainEvent(int UserId, string Token, string Purpose) : IDomainEvent;
}
