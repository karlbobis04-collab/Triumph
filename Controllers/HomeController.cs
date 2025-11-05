using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CompanyDBContext _context;
        public HomeController(ILogger<HomeController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();
            return View(sliders);
        }
        [HttpPost]
        [Route("/home/SendSubscribe")]
        public async Task<object> SendSubscribe([Bind("Email,Name")] Subscribe subscribeData)
        {
            object data = null;
            Subscribe subscribe = new Subscribe();


            DateTime date = DateTime.Now;
            subscribe.Email = subscribeData.Email;
            subscribe.CreatedAt = date;
            subscribe.UpdatedAt = date;
            _context.Add(subscribe);
            await _context.SaveChangesAsync();
            bool mailstatus = await send_mailAsync(subscribeData.Email, "Client");
            if (mailstatus)
            {
                data = new
                {
                    status = 1,
                    message = "You have been successfully added to Triumph Consulting Inc. mailing list"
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
        public async Task<bool> send_mailAsync(string email, string name)
        {
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var From_Email = webconfigs.Where(x => x.Item == "From_Email").FirstOrDefault();
            var From_Name = webconfigs.Where(x => x.Item == "From_Name").FirstOrDefault();

            string Smtpemail = (Smtp_Email != null) ? Smtp_Email.Content : "";
            string Smtppassword = (Smtp_Password != null) ? Smtp_Password.Content : "";
            string Smtphost = (Smtp_Host != null) ? Smtp_Host.Content : "";
            string port = (Smtp_Port != null) ? Smtp_Port.Content : "";
            string to_email = (To_Email != null) ? To_Email.Content : "";
            string from_email = (From_Email != null) ? From_Email.Content : "";
            string from_name = (From_Name != null) ? From_Name.Content : "";
            int Smtpport = int.Parse(port);

            MailAddress from = new MailAddress(from_email, from_name, System.Text.Encoding.UTF8);
            MailAddress to = new MailAddress(to_email);
            MailMessage message = new MailMessage(from, to);
            message.Subject = "Subscribe Now";
            string Body1 = @"<html>
                            <body>
                                <p>You have been successfully added to Triumph Project Consulting Inc mailing list.</p>
                                <p>{0}</p>                                
                                <p>Thank you, Regards</p>
                                <p>{1}</p>   
                                </body>
                            </html>";
            string Body = string.Format(Body1, email, name);
            message.Body = Body;

            message.IsBodyHtml = true;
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
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
