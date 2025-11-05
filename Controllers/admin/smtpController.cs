using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class smtpController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public smtpController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        /*        [Authorize]
*/
        [Route("admin/smtp")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return Redirect("/login");
            }

            if (!_tokenService.IsTokenValid(_config["Jwt:Key"].ToString(),
                _config["Jwt:Issuer"].ToString(), token))
            {
                return Redirect("/login");
            }
            var smtp = new SmtpModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            smtp.Smtp_Host = (Smtp_Host != null) ? Smtp_Host.Content : "";
            smtp.Smtp_Port = (Smtp_Port != null) ? Smtp_Port.Content : "";
            smtp.Smtp_Email = (Smtp_Email != null) ? Smtp_Email.Content : "";
            smtp.Smtp_Password = (Smtp_Password != null) ? Smtp_Password.Content : "";
            smtp.To_Email = (To_Email != null) ? To_Email.Content : "";
            return View("~/Views/admin/smtp/index.cshtml", smtp);
        }
        /* [Authorize]*/
        [Route("admin/smtp/update")]
        [HttpPost]
        public async Task<IActionResult> Update(SmtpModel smtp)
        {
            /*string token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return (RedirectToAction("Index"));
            }

            if (!_tokenService.IsTokenValid(_config["Jwt:Key"].ToString(),
                _config["Jwt:Issuer"].ToString(), token))
            {
                return (RedirectToAction("Index"));
            }*/

            var webconfigs = await _context.Webconfig.ToListAsync();
            var Smtp_Host = webconfigs.Where(x => x.Item == "Smtp_Host").FirstOrDefault();
            var Smtp_Port = webconfigs.Where(x => x.Item == "Smtp_Port").FirstOrDefault();
            var Smtp_Email = webconfigs.Where(x => x.Item == "Smtp_Email").FirstOrDefault();
            var Smtp_Password = webconfigs.Where(x => x.Item == "Smtp_Password").FirstOrDefault();
            var To_Email = webconfigs.Where(x => x.Item == "To_Email").FirstOrDefault();
            if (To_Email != null)
            {
                To_Email.Content = smtp.To_Email;
                _context.Update(To_Email);
            }
            else
            {
                To_Email = new Webconfig();
                To_Email.Item = "To_Email";
                To_Email.Content = smtp.To_Email;
                _context.Add(To_Email);
            }
            if (Smtp_Host != null)
            {
                Smtp_Host.Content = smtp.Smtp_Host;
                _context.Update(Smtp_Host);
            }
            else
            {
                Smtp_Host = new Webconfig();
                Smtp_Host.Item = "Smtp_Host";
                Smtp_Host.Content = smtp.Smtp_Host;
                _context.Add(Smtp_Host);
            }
            if (Smtp_Port != null)
            {
                Smtp_Port.Content = smtp.Smtp_Port;
                _context.Update(Smtp_Port);
            }
            else
            {
                Smtp_Port = new Webconfig();
                Smtp_Port.Item = "Smtp_Port";
                Smtp_Port.Content = smtp.Smtp_Port;
                _context.Add(Smtp_Port);
            }
            if (Smtp_Email != null)
            {
                Smtp_Email.Content = smtp.Smtp_Email;
                _context.Update(Smtp_Email);
            }
            else
            {
                Smtp_Email = new Webconfig();
                Smtp_Email.Item = "Smtp_Email";
                Smtp_Email.Content = smtp.Smtp_Email;
                _context.Add(Smtp_Email);
            }
            if (Smtp_Password != null)
            {
                Smtp_Password.Content = smtp.Smtp_Password;
                _context.Update(Smtp_Password);
            }
            else
            {
                Smtp_Password = new Webconfig();
                Smtp_Password.Item = "Smtp_Password";
                Smtp_Password.Content = smtp.Smtp_Password;
                _context.Add(Smtp_Password);
            }
            await _context.SaveChangesAsync();
            TempData["status"] = "1";
            TempData["message"] = "Smtp information updated successfully!.";
            return (RedirectToAction("Index"));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
