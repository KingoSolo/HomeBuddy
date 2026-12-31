using HomeBuddy.Domain.Entities;
using HomeBuddy.Domain.Entities.Base;
using HomeBuddy.Domain.Enum;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract.Repository
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        Task InsertAuditLog<T>(T oldEntity, T newEntity, AuditEventType eventType, string userId) where T : AuditableEntity;
    }
}
