using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class supportsController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public supportsController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        /*        [Authorize]
*/
        [Route("admin/supports")]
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
            var support = new SupportModel();
            var webconfigs = await _context.Webconfig.ToListAsync();
            var url = webconfigs.Where(x => x.Item == "Support_Url").FirstOrDefault();
            support.Support_Url = (url != null) ? url.Content : "";
            return View("~/Views/admin/supports/index.cshtml", support);
        }
        /* [Authorize]*/
        [Route("admin/supports/update")]
        [HttpPost]
        public async Task<IActionResult> Update(SupportModel support)
        {
            string token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return (RedirectToAction("Index"));
            }

            if (!_tokenService.IsTokenValid(_config["Jwt:Key"].ToString(),
                _config["Jwt:Issuer"].ToString(), token))
            {
                return (RedirectToAction("Index"));
            }

            var webconfigs = await _context.Webconfig.ToListAsync();
            var Support_Url = webconfigs.Where(x => x.Item == "Support_Url").FirstOrDefault();

            if (Support_Url != null)
            {
                Support_Url.Content = support.Support_Url;
                _context.Update(Support_Url);
            }
            else
            {
                Support_Url = new Webconfig();
                Support_Url.Item = "Support_Url";
                Support_Url.Content = support.Support_Url;
                _context.Add(Support_Url);
            }


            await _context.SaveChangesAsync();
            TempData["status"] = "1";
            TempData["message"] = "Support Link updated successfully!.";
            return (RedirectToAction("Index"));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
