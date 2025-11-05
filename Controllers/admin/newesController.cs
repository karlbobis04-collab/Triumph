using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class newesController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public newesController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        /*        [Authorize]
  */
        [Route("admin/newes")]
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

            var news = await _context.News.OrderByDescending(s => s.PublishDate).ToListAsync();
            return View("~/Views/admin/newes/index.cshtml", news);
        }
        /* [Authorize]*/
        [Route("admin/newes/save")]
        [HttpPost]
        public async Task<object> save([Bind("Id,Title,Text,PublishDate,Hyperlink,ImageUrl")] New newData)
        {
            object data = null;
            New news = await _context.News.FindAsync(newData.Id);
            if (news != null)
            {
                news.Title = newData.Title;
                news.Text = newData.Text;
                news.PublishDate = newData.PublishDate;
                news.Hyperlink = newData.Hyperlink;
                news.ImageUrl = newData.ImageUrl;
                _context.Update(news);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "The News updated successfully!"
                };
            }
            else
            {
                news = new New();
                news.Title = newData.Title;
                news.Text = newData.Text;
                news.PublishDate = newData.PublishDate;
                news.Hyperlink = newData.Hyperlink;
                news.ImageUrl = newData.ImageUrl;
                _context.Add(news);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "News added succesfully!"
                };
            }
            return data;
        }
        [Route("admin/newes/get")]
        [HttpPost]
        public async Task<object> get([Bind("Id")] New newData)
        {
            object data = null;
            New newes = await _context.News.FindAsync(newData.Id);
            data = new
            {
                status = 1,
                data = newes
            };
            return data;
        }
        [Route("admin/newes/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] New newData)
        {
            object data = null;
            New newess = await _context.News.FindAsync(newData.Id);
            _context.News.Remove(newess);
            await _context.SaveChangesAsync();
            data = new
            {
                status = 1,
                message = "The record removed successfully!."
            };
            return data;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
