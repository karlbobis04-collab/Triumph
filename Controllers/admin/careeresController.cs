using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class careeresController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public careeresController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        [Route("admin/careeres")]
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

            var careers = await _context.Careers.OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View("~/Views/admin/careeres/index.cshtml", careers);
        }
    }
}
