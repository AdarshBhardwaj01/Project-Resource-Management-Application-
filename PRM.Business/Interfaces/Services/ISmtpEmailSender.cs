namespace PRM.Business.Interfaces.Services;

public interface ISmtpEmailSender
{
    Task SendAsync(
        IReadOnlyList<string> toAddresses,
        IReadOnlyList<string> ccAddresses,
        string subject,
        string body,
        CancellationToken cancellationToken = default);
}
