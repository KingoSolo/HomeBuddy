using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract
{
    public interface INotificationService
    {
        Task SendPasswordResetToken(string userName, string url, string firstName, string email);
    }
}
