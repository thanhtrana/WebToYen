using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace WebToYen.Areas.Admin.Repository
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {

            var client = new SmtpClient("smtp.gmail.com" , 587)
            {

            EnableSsl = true, // bao mat
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential("tranthanh.pw@gmail.com", "ciqmkjtaqfgxpcln")
            //throw new NotImplementedException();
            };
            return client.SendMailAsync(
                new MailMessage(from: "tranthanh.pw@gmail.com",
                to: email,
                subject,
                message

                ));
        }

        
    }
}
