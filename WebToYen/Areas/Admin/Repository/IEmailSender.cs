namespace WebToYen.Areas.Admin.Repository
{
    public interface IEmailSender
    {
        // ham gui email
        Task SendEmailAsync(string email , string subject, string message); 
    }
}
