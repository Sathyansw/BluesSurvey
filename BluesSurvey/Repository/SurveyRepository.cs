using BlueSurveyLib.Models;
using BluesSurvey.Data;
using Microsoft.EntityFrameworkCore;

namespace BluesSurvey.Repository
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly BlueSurveyDbContext _context;

        public SurveyRepository(BlueSurveyDbContext context)
        {
            _context = context;
        }

        public async Task<List<tblMahaweb7Questions>> GetQuestionsWithResponsesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.tblMahaweb7Questions
                .AsNoTracking()
                .Include(q => q.Responses.OrderBy(r => r.Responseid))
                .OrderBy(q => q.qorder)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<tblData>> GetSavedDataAsync(CancellationToken cancellationToken = default)
        {
            return await _context.tblData
                .AsNoTracking()
                .OrderBy(d => d.id)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HasAccountAttendedAsync(int accountId, CancellationToken cancellationToken = default)
        {
            return await _context.tblData
                .AsNoTracking()
                .AnyAsync(d => d.userid == accountId, cancellationToken);
        }

        public async Task SaveSurveyResponsesAsync(int accountId, IReadOnlyDictionary<int, int> answers, int langId = 1, CancellationToken cancellationToken = default)
        {
            if (answers.Count == 0)
            {
                return;
            }

            var nextId = (await _context.tblData.MaxAsync(d => (int?)d.id, cancellationToken) ?? 0) + 1;

            int? GetResponse(int qid) => answers.TryGetValue(qid, out var responseId) ? responseId : null;

            var entry = new tblData
            {
                id = nextId,
                userid = accountId,
                resid1 = GetResponse(1),
                resid2 = GetResponse(2),
                resid3 = GetResponse(3),
                resid4 = GetResponse(4),
                resid5 = GetResponse(5),
                resid6 = GetResponse(6),
                resid7 = GetResponse(7),
                resid8 = GetResponse(8),
                langid = langId
            };

            await _context.tblData.AddAsync(entry, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
