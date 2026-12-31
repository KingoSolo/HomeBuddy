using HomeBuddy.Core.Contract;
using HomeBuddy.Core.Extension;
using System.Net;
using System.Threading.Tasks;

namespace HomeBuddy.Core.Implementation
{
    // Decides what each email says. IEmailSender does the sending.
    public class NotificationService : INotificationService
    {
        private readonly IEmailSender _emailSender;

        public NotificationService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public Task SendPasswordResetToken(string userName, string url, string firstName, string email)
        {
            // Encode the values: names are typed by people and must not be able to add HTML to our emails.
            var body = EmailTemplates.GetPasswordResetEmail(
                WebUtility.HtmlEncode(userName), WebUtility.HtmlEncode(firstName), WebUtility.HtmlEncode(url));

            return _emailSender.SendAsync(email, "Set your HomeBuddy password", body);
        }
    }
}
