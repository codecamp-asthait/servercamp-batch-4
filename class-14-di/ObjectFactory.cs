namespace learning_di_v2;

public static class ObjectFactory
{
    public static T GetRequiredService<T>()
    {
        if(typeof(T) == typeof(NotificationService))
        {
            var emailService = GetRequiredService<IEmailService>();
            return (T)(object)new NotificationService(emailService);
        }

        if(typeof(T) == typeof(IEmailService))
        {
            return (T)(object)new EmailService();
        }  
        
        throw new ArgumentException("Invalid key provided.");
    }
}