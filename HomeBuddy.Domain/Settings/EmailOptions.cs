namespace HomeBuddy.Domain.Settings
{
    public class EmailOptions
    {
        public string Host { get; set; }
        public int Port { get; set; }
        // Leave UserName empty for a server that needs no sign-in, such as the local test inbox.
        public string UserName { get; set; }
        public string Password { get; set; }
        // Turn on for every real mail server.
        public bool UseTls { get; set; } = true;
        public string FromAddress { get; set; }
        public string FromName { get; set; }
    }
}
