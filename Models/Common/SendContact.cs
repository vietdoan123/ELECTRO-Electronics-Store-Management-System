using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace ShopElectronic.Models.Common
{
    public class SendContact
    {
        private static string password = ConfigurationManager.AppSettings["PasswordEmail"];
        private static string Email = ConfigurationManager.AppSettings["Email"];

        public static bool SendMail(string name, string subject, string content, string toMail)
        {
            bool rs = false;
            try
            {
                MailMessage message = new MailMessage();
                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587, // TLS port number
                    EnableSsl = true, // Enable SSL
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential
                    {
                        UserName = Email,
                        Password = password
                    }
                };

                MailAddress fromAddress = new MailAddress(Email, name);
                message.From = fromAddress;
                message.To.Add(toMail);
                message.Subject = subject;
                message.IsBodyHtml = true;
                message.Body = content;

                smtp.Send(message);
                rs = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error sending email: " + ex.Message);
                rs = false;
            }
            return rs;
        }
    }
}
