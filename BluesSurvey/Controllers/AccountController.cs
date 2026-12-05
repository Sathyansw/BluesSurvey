using BluesSurvey.Data;
using Microsoft.AspNetCore.Mvc;

namespace BluesSurvey.Controllers
{
    public class AccountController : Controller
    {
        private readonly BlueSurveyDbContext _context;

        public AccountController(BlueSurveyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string? accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
            {
                ModelState.AddModelError(nameof(accountId), "Account Id is required.");
                return View();
            }

            ViewBag.SubmittedAccountId = accountId.Trim();
            return View();
        }
    }
}
