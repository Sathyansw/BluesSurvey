using BluesSurvey.Repository;
using Microsoft.AspNetCore.Mvc;

namespace BluesSurvey.Controllers
{
    public class AccountController : Controller
    {
        private readonly ISurveyRepository _surveyRepository;

        public AccountController(ISurveyRepository surveyRepository)
        {
            _surveyRepository = surveyRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (TempData["AccountError"] is string accountError)
            {
                ModelState.AddModelError("accountId", accountError);
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string? accountId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(accountId))
            {
                ModelState.AddModelError(nameof(accountId), "Account Id is required.");
                return View();
            }

            var trimmed = accountId.Trim();
            if (!int.TryParse(trimmed, out var parsedAccountId) || parsedAccountId <= 0)
            {
                ModelState.AddModelError(nameof(accountId), "Account Id must be a valid positive number.");
                ViewBag.SubmittedAccountId = trimmed;
                return View();
            }

            if (await _surveyRepository.HasAccountAttendedAsync(parsedAccountId, cancellationToken))
            {
                ModelState.AddModelError(nameof(accountId), "This Account Id has already attended the survey.");
                ViewBag.SubmittedAccountId = trimmed;
                return View();
            }

            return RedirectToAction("Index", "Survey", new { accountId = parsedAccountId });
        }
    }
}
