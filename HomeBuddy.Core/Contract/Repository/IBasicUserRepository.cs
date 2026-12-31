using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Enum;
using System.Threading;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract.Repository
{
    public interface IBasicUserRepository : IRepository<BasicUser>
    {
        Task<BasicUser> GetBasicUserByApiKey(string apiKey, CancellationToken cancellationToken, BasicAuthStatus? status = null);
    }
}
