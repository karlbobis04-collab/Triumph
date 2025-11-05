using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class productController : Controller
    {
        private readonly ILogger<productController> _logger;
        private readonly CompanyDBContext _context;
        public productController(ILogger<productController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Contacts.ToListAsync();
            return View(messages);
        }
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
