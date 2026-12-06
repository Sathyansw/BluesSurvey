using BlueSurveyLib.Models;

namespace BluesSurvey.ViewModels
{
    public class SurveyPageViewModel
    {
        public string AccountId { get; set; } = string.Empty;
        public int LangId { get; set; } = 1;
        public int PageSize { get; set; } = 4;
        public List<tblMahaweb7Questions> Questions { get; set; } = new();
    }

    public class SurveyResultViewModel
    {
        public string AccountId { get; set; } = string.Empty;
        public int LangId { get; set; } = 1;
        public List<SurveyAnswerSummary> Answers { get; set; } = new();
    }

    public class SurveyAnswerSummary
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string SelectedResponse { get; set; } = string.Empty;
    }
}
