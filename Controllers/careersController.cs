using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class careersController : Controller
    {
        private readonly ILogger<careersController> _logger;
        private readonly CompanyDBContext _context;
        public careersController(ILogger<careersController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<object> SendMessage([Bind("Name,Email, Phone, Message")] Career careerData, IFormFile attachments)
        {

            object data = null;
            string fileNames = null;
            string file_name = null;
            if (attachments != null)
            {

                var path = Path.Combine("wwwroot/", "uploads", attachments.FileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    _ = attachments.CopyToAsync(stream);
                    file_name = attachments.FileName;
                }
                fileNames = path;

            }
            Career career = new Career();

            DateTime date = DateTime.Now;
            career.Name = careerData.Name;
            career.Email = careerData.Email;
            career.Message = careerData.Message;
            career.DocumentUrl = file_name;
            career.Phone = careerData.Phone;
            career.CreatedAt = date;
            _context.Add(career);
            await _context.SaveChangesAsync();

            bool mailstatus = await send_mailAsync(careerData.Email, careerData.Name, careerData.Phone, careerData.Message, fileNames);
            if (mailstatus)
            {
                data = new
                {
                    status = 1,
                    message = "Email has been successfully sent."
                };
            }
            else
            {
                data = new
                {
                    status = 0,
                    message = "Send Failed"
                };
            }

            return data;
        }
        public async Task<bool> send_mailAsync(string email, string name, string Phone, string Message, string attachments)
        {
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            var From_Email = webconfigs.Where(x => x.Item == "From_Email").FirstOrDefault();
            var From_Name = webconfigs.Where(x => x.Item == "From_Name").FirstOrDefault();
            string Smtpemail = (Smtp_Email != null) ? Smtp_Email.Content : "";
            string Smtppassword = (Smtp_Password != null) ? Smtp_Password.Content : "";
            string Smtphost = (Smtp_Host != null) ? Smtp_Host.Content : "";
            string port = (Smtp_Port != null) ? Smtp_Port.Content : "";
            string from_email = (From_Email != null) ? From_Email.Content : "";
            string from_name = (From_Name != null) ? From_Name.Content : "";
            int Smtpport = int.Parse(port);
            string to_email = (To_Email != null) ? To_Email.Content : "";
            MailAddress from = new MailAddress(from_email, from_name, System.Text.Encoding.UTF8);
            MailAddress to = new MailAddress(to_email);
            MailMessage message = new MailMessage(from, to);
            message.Subject = "Career Opportunities";
            string Body1 = @"<html>
                            <body>
                                <p>Triumph Project Consulting Inc</p>
                                <p>{3}</p>
                                <p>Name:{0}</p>
                                <p>Email:{1}</p>
                                <p>Phone:{2}</p>
                                <p>Thank you. Best Regards</p>
                                <p>{0}</p>
                                </body>
                            </html>";
            string Body = string.Format(Body1, name, email, Phone, Message);
            message.Body = Body;

            message.IsBodyHtml = true;
            if (attachments != null)
            {

                message.Attachments.Add(new Attachment(attachments));

            }
            SmtpClient smtp = new SmtpClient();
            smtp.Host = Smtphost; //Or Your SMTP Server Address
            smtp.Port = Smtpport;
            smtp.Credentials = new NetworkCredential(Smtpemail, Smtppassword);
            smtp.EnableSsl = true;
            try
            {
                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
       
    }
}
