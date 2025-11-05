using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class newsController : Controller
    {
        private readonly ILogger<newsController> _logger;
        private readonly CompanyDBContext _context;
        public newsController(ILogger<newsController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var news = await _context.News.OrderByDescending(s => s.PublishDate).ToListAsync();
            return View(news);
        }
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
