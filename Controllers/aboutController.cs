using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class aboutController : Controller
    {
        private readonly ILogger<aboutController> _logger;
        private readonly CompanyDBContext _context;
        public aboutController(ILogger<aboutController> logger, CompanyDBContext context)
        {
            _logger = logger;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var messages = await _context.Contacts.ToListAsync();
            return View(messages);
        }
        
    }
}
