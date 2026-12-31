using System.Threading;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Contract
{
    public interface IEmailSender
    {
        // Throws if the email could not be handed to the mail server, so Hangfire can try again.
        Task SendAsync(string toAddress, string subject, string htmlBody, CancellationToken cancellationToken = default);
    }
}
