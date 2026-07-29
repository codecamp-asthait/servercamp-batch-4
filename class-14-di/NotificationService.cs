namespace learning_di_v2;

public class NotificationService(IEmailService emailService)
{
    public void NotifyUser(string userEmail, string message)
    {
        emailService.SendEmail(userEmail, "Notification", message);
    }
}

public class EmailService : IEmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        Console.WriteLine($"Sending email to: {to}");
    }
}

public interface IEmailService
{
    public void SendEmail(string to, string subject, string body);
}