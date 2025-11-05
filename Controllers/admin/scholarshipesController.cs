using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class scholarshipesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public scholarshipesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        /*        [Authorize]
 */
        [Route("admin/scholarshipes")]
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

            var scholarships = await _context.Scholarships.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/scholarshipes/Anunual.cshtml", scholarships);
        }

        /* [Route("admin/scholarshipes/Project")]
         [HttpGet]
         public async Task<IActionResult> Project()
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

             var scholarships = await _context.Scholarships.Where(s => s.Type == "project").OrderByDescending(s => s.CreatedAt).ToListAsync();
             return View("~/Views/admin/scholarshipes/Project.cshtml", scholarships);
         }
 */

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
