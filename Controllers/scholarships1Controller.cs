using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Triumph.Models;

namespace Triumph.Controllers
{
    public class scholarships1Controller : Controller
    {
        private readonly ILogger<scholarships1Controller> _logger;
        private readonly CompanyDBContext _context;
        public scholarships1Controller(ILogger<scholarships1Controller> logger, CompanyDBContext context)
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
