using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class scholarshipsController : Controller
    {
        private readonly ILogger<scholarshipsController> _logger;
        private readonly CompanyDBContext _context;
        public scholarshipsController(ILogger<scholarshipsController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Contacts.ToListAsync();
            return View(messages);
        }



        [HttpPost]
        public async Task<object> annualMessage([Bind("FirstName,LastName,SchoolCollegeUniversity,Email, ParentGuardian,ProgrammeDiscipline, Phone, Subject, EntranceDate, ExpectedGraduationDate, Age, Gender, Message")] Scholarship ScholarshipData)
        {
            object data = null;
            Scholarship scholarship = new Scholarship();


            DateTime date = DateTime.Now;
            scholarship.FirstName = ScholarshipData.FirstName;
            scholarship.LastName = ScholarshipData.LastName;
            scholarship.SchoolCollegeUniversity = ScholarshipData.SchoolCollegeUniversity;
            scholarship.Email = ScholarshipData.Email;
            scholarship.ParentGuardian = ScholarshipData.ParentGuardian;
            scholarship.ProgrammeDiscipline = ScholarshipData.ProgrammeDiscipline;
            scholarship.Phone = ScholarshipData.Phone;
            scholarship.Subject = ScholarshipData.Subject;
            scholarship.EntranceDate = ScholarshipData.EntranceDate;
            scholarship.ExpectedGraduationDate = ScholarshipData.ExpectedGraduationDate;
            scholarship.Age = ScholarshipData.Age;
            scholarship.Gender = ScholarshipData.Gender;
            scholarship.Message = ScholarshipData.Message;
            scholarship.CreatedAt = date;
            scholarship.UpdatedAt = date;
            _context.Add(scholarship);
            await _context.SaveChangesAsync();

            bool mailstatus = await send_mailAsync(ScholarshipData.FirstName, ScholarshipData.LastName, ScholarshipData.SchoolCollegeUniversity, ScholarshipData.Email, ScholarshipData.ParentGuardian, ScholarshipData.ProgrammeDiscipline, ScholarshipData.Phone, ScholarshipData.Subject, ScholarshipData.EntranceDate, ScholarshipData.ExpectedGraduationDate, ScholarshipData.Age, ScholarshipData.Gender, ScholarshipData.Message);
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
        /*[HttpPost]
        public async Task<object> consultingMessage([Bind("FirstName,LastName,SchoolCollegeUniversity,Email, ParentGuardian,ProgrammeDiscipline, Phone, Subject, EntranceDate, ExpectedGraduationDate, Age, Gender, Message")] Scholarship ScholarshipData)
        {
            object data = null;
            Scholarship scholarship = new Scholarship();


            DateTime date = DateTime.Now;
            scholarship.FirstName = ScholarshipData.FirstName;
            scholarship.LastName = ScholarshipData.LastName;
            scholarship.SchoolCollegeUniversity = ScholarshipData.SchoolCollegeUniversity;
            scholarship.Email = ScholarshipData.Email;
            scholarship.ParentGuardian = ScholarshipData.ParentGuardian;
            scholarship.ProgrammeDiscipline = ScholarshipData.ProgrammeDiscipline;
            scholarship.Phone = ScholarshipData.Phone;
            scholarship.Subject = ScholarshipData.Subject;
            scholarship.EntranceDate = ScholarshipData.EntranceDate;
            scholarship.ExpectedGraduationDate = ScholarshipData.ExpectedGraduationDate;
            scholarship.Age = ScholarshipData.Age;
            scholarship.Gender = ScholarshipData.Gender;
            scholarship.Message = ScholarshipData.Message;
            scholarship.CreatedAt = date;
            scholarship.UpdatedAt = date;
            _context.Add(scholarship);
            await _context.SaveChangesAsync();

            bool mailstatus = await send_mailAsync(ScholarshipData.FirstName, ScholarshipData.LastName, ScholarshipData.SchoolCollegeUniversity, ScholarshipData.Email, ScholarshipData.ParentGuardian, ScholarshipData.ProgrammeDiscipline, ScholarshipData.Phone, ScholarshipData.Subject, ScholarshipData.EntranceDate, ScholarshipData.ExpectedGraduationDate, ScholarshipData.Age, ScholarshipData.Gender, ScholarshipData.Message);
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
        }*/
        public async Task<bool> send_mailAsync(string FirstName, string LastName, string SchoolCollegeUniversity, string Email, string ParentGuardian, string ProgrammeDiscipline, string Phone, string Subject, string EntranceDate, string ExpectedGraduationDate, int Age, string Gender, string Message)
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
            message.Subject = Subject;
            string Body1 = @"<html>
                            <body>
                                <p>Triumph Project Consulting Inc</p>
                                <p>{0}</p>
                                <p>Name:{1} {2}</p>
                                <p>Email:{4}</p
                                <p>phone number:{7}</p>
                                <p>Gender:{11}</p>
                                <p>Age:{10}</p>
                                <p>School/college/university:{3}</p>
                                <p>Parent/Guardian:{5}</p>
                                <p>programme/discipline:{6}</p>
                                <p>entrance date:{8}</p>
                                <p>expected graduation date:{9}</p>
                                <p>Thank you. Best Regards</p>
                                <p>{1} {2}</p>
                                </body>
                            </html>";
            string Body = string.Format(Body1, Message, FirstName, LastName, SchoolCollegeUniversity, Email, ParentGuardian, ProgrammeDiscipline, Phone, EntranceDate, ExpectedGraduationDate, Age, Gender);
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
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
