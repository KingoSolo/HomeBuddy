using HomeBuddy.Persistence;
using System.Linq;

namespace HomeBuddy.Core.Contract.Repository
{
    public interface IQuery<TOut>
    {
        IQueryable<TOut> Run(ApplicationDbContext dbContext);
    }
}
