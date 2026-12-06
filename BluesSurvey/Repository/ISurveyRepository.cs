using BlueSurveyLib.Models;

namespace BluesSurvey.Repository
{
    public interface ISurveyRepository
    {
        Task<List<tblMahaweb7Questions>> GetQuestionsWithResponsesAsync(CancellationToken cancellationToken = default);
        Task<List<tblData>> GetSavedDataAsync(CancellationToken cancellationToken = default);
        Task<bool> HasAccountAttendedAsync(int accountId, CancellationToken cancellationToken = default);
        Task SaveSurveyResponsesAsync(int accountId, IReadOnlyDictionary<int, int> answers, int langId = 1, CancellationToken cancellationToken = default);
    }
}
