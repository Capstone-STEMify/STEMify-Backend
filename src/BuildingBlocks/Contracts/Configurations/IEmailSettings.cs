namespace Contracts.Configurations
{
    public interface IEmailSettings
    {

        string SMTPServer { get; set; }

        int Port { get; set; }

        string Username { get; set; }

        string Password { get; set; }

        string UseSSL { get; set; }

        string DisplayName { get; set; }
        bool EnableVerification { get; set; }
        string From { get; set; }
    }
}
