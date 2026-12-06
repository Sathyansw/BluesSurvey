using BluesSurvey.Repository;
using BluesSurvey.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BluesSurvey.Controllers
{
    public class SurveyController : Controller
    {
        private readonly ISurveyRepository _surveyRepository;

        public SurveyController(ISurveyRepository surveyRepository)
        {
            _surveyRepository = surveyRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? accountId, CancellationToken cancellationToken)
        {
            if (accountId is null or <= 0)
            {
                return RedirectToAction("Index", "Account");
            }

            if (await _surveyRepository.HasAccountAttendedAsync(accountId.Value, cancellationToken))
            {
                TempData["AccountError"] = "This Account Id has already attended the survey.";
                return RedirectToAction("Index", "Account");
            }

            var questions = await _surveyRepository.GetQuestionsWithResponsesAsync(cancellationToken);

            var viewModel = new SurveyPageViewModel
            {
                AccountId = accountId.Value.ToString(),
                LangId = 1,
                Questions = questions
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetSurveyByLanguage(int langId = 1, CancellationToken cancellationToken = default)
        {
            var normalizedLangId = langId == 2 ? 2 : 1;
            var questions = await _surveyRepository.GetQuestionsWithResponsesAsync(cancellationToken);

            var payload = questions.Select(q => new
            {
                qid = q.qid,
                qorder = q.qorder ?? q.qid,
                questionText = normalizedLangId == 2
                    ? (!string.IsNullOrWhiteSpace(q.spantext) ? q.spantext : q.qtext)
                    : q.qtext,
                responses = q.Responses
                    .Where(r => normalizedLangId == 2 ? r.Responseid >= 100 : r.Responseid < 100)
                    .OrderBy(r => r.Responseid)
                    .Select(r => new
                    {
                        responseId = r.Responseid,
                        responseText = r.ResponseText
                    })
                    .ToList()
            });

            return Json(new { langId = normalizedLangId, questions = payload });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int? accountId, int langId, Dictionary<int, int>? answers, CancellationToken cancellationToken)
        {
            if (accountId is null or <= 0)
            {
                return RedirectToAction("Index", "Account");
            }

            if (await _surveyRepository.HasAccountAttendedAsync(accountId.Value, cancellationToken))
            {
                TempData["AccountError"] = "This Account Id has already attended the survey.";
                return RedirectToAction("Index", "Account");
            }

            var normalizedLangId = langId == 2 ? 2 : 1;
            var selected = answers ?? new Dictionary<int, int>();

            if (selected.Count > 0)
            {
                await _surveyRepository.SaveSurveyResponsesAsync(accountId.Value, selected, normalizedLangId, cancellationToken);
            }

            var questions = await _surveyRepository.GetQuestionsWithResponsesAsync(cancellationToken);

            var summary = questions.Select(q =>
            {
                var hasChoice = selected.TryGetValue(q.qid, out var responseId);
                var responseText = hasChoice
                    ? q.Responses.FirstOrDefault(r => r.Responseid == responseId)?.ResponseText ?? $"Response #{responseId}"
                    : "Not answered";

                var questionText = normalizedLangId == 2
                    ? (!string.IsNullOrWhiteSpace(q.spantext) ? q.spantext : q.qtext)
                    : q.qtext;

                return new SurveyAnswerSummary
                {
                    QuestionId = q.qid,
                    QuestionText = questionText ?? $"Question {q.qid}",
                    SelectedResponse = responseText
                };
            }).ToList();

            var result = new SurveyResultViewModel
            {
                AccountId = accountId.Value.ToString(),
                LangId = normalizedLangId,
                Answers = summary
            };

            return View("Result", result);
        }
    }
}
