using Hangfire.Dashboard;

namespace HomeBuddy.Infrastructure.Filters
{
    // The dashboard shows job details, including password-reset links, so only this machine may open it.
    public class HangfireAuthFilter : IDashboardAuthorizationFilter
    {
        private static readonly LocalRequestsOnlyAuthorizationFilter LocalOnly = new();

        public bool Authorize(DashboardContext context) => LocalOnly.Authorize(context);
    }
}
