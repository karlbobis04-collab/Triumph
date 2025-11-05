using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;
namespace Triumph.Controllers.admin
{
    public class sliderController : Controller
    {
        private readonly CompanyDBContext _context;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public sliderController(CompanyDBContext context, IConfiguration config, ITokenService tokenService)
        {
            _context = context;
            _config = config;
            _tokenService = tokenService;
        }
        /*        [Authorize]
 */
        [Route("admin/slider")]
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

            var sliders = await _context.Sliders.ToListAsync();
            return View("~/Views/admin/slider/index.cshtml", sliders);
        }
        /* [Authorize]*/
        [Route("admin/slider/save")]
        [HttpPost]
        public async Task<object> save([Bind("Id,Title,Text,ImageUrl")] Slider sliderData)
        {
            object data = null;
            Slider slider = await _context.Sliders.FindAsync(sliderData.Id);
            if (slider != null)
            {
                slider.Title = sliderData.Title;
                slider.Text = sliderData.Text;
                slider.ImageUrl = sliderData.ImageUrl;
                _context.Update(slider);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "The Slider updated successfully!"
                };
            }
            else
            {
                slider = new Slider();
                slider.Title = sliderData.Title;
                slider.Text = sliderData.Text;
                slider.ImageUrl = sliderData.ImageUrl;
                _context.Add(slider);
                await _context.SaveChangesAsync();
                data = new
                {
                    status = 1,
                    message = "New Slider added succesfully!"
                };
            }
            return data;
        }
        [Route("admin/slider/get")]
        [HttpPost]
        public async Task<object> get([Bind("Id")] Slider sliderData)
        {
            object data = null;
            Slider slider = await _context.Sliders.FindAsync(sliderData.Id);
            data = new
            {
                status = 1,
                data = slider
            };
            return data;
        }
        [Route("admin/slider/delete")]
        [HttpPost]
        public async Task<object> delete([Bind("Id")] Slider sliderData)
        {
            object data = null;
            Slider slider = await _context.Sliders.FindAsync(sliderData.Id);
            _context.Sliders.Remove(slider);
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
