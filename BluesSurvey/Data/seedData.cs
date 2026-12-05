using BlueSurveyLib.Models;
using Microsoft.EntityFrameworkCore;

namespace BluesSurvey.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<BlueSurveyDbContext>();
            Seed(context);
        }

        public static void Seed(DbContext context)
        {
            // Note: The current tables use HasNoKey(), so EF Core cannot track entities for AddRange/SaveChanges.
            // ExecuteSqlInterpolated inserts rows directly with parameterized SQL until primary keys are added.

            if (!context.Set<tblMahaweb7Questions>().Any())
            {
                foreach (var q in GetQuestions())
                {
                    context.Database.ExecuteSqlInterpolated(
                        $"INSERT INTO [dbo].[tblMahaweb7Questions] ([qid], [qtext], [qdisplay], [qorder], [spantext], [spanid]) VALUES ({q.qid}, {q.qtext}, {q.qdisplay}, {q.qorder}, {q.spantext}, {q.spanid})");
                }
            }

            if (!context.Set<tblMahaweb7response>().Any())
            {
                foreach (var r in GetResponses())
                {
                    context.Database.ExecuteSqlInterpolated(
                        $"INSERT INTO [dbo].[tblMahaweb7response] ([responseid], [responsetext], [qid]) VALUES ({r.responseid}, {r.responsetext}, {r.qid})");
                }
            }
        }

        public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
        {
            if (!await context.Set<tblMahaweb7Questions>().AnyAsync(cancellationToken))
            {
                foreach (var q in GetQuestions())
                {
                    await context.Database.ExecuteSqlInterpolatedAsync(
                        $"INSERT INTO [dbo].[tblMahaweb7Questions] ([qid], [qtext], [qdisplay], [qorder], [spantext], [spanid]) VALUES ({q.qid}, {q.qtext}, {q.qdisplay}, {q.qorder}, {q.spantext}, {q.spanid})",
                        cancellationToken);
                }
            }

            if (!await context.Set<tblMahaweb7response>().AnyAsync(cancellationToken))
            {
                foreach (var r in GetResponses())
                {
                    await context.Database.ExecuteSqlInterpolatedAsync(
                        $"INSERT INTO [dbo].[tblMahaweb7response] ([responseid], [responsetext], [qid]) VALUES ({r.responseid}, {r.responsetext}, {r.qid})",
                        cancellationToken);
                }
            }
        }

        private static IReadOnlyList<tblMahaweb7Questions> GetQuestions() =>
        [
            new() { qid = true, qtext = "What is your name?", qdisplay = 1, qorder = 1, spantext = "Personal Details", spanid = 101 },
            new() { qid = false, qtext = "What is your age?", qdisplay = 1, qorder = 2, spantext = "Personal Details", spanid = 101 },
            new() { qid = true, qtext = "What is your email?", qdisplay = 1, qorder = 3, spantext = "Contact Details", spanid = 102 },
            new() { qid = false, qtext = "What is your phone?", qdisplay = 1, qorder = 4, spantext = "Contact Details", spanid = 102 },
            new() { qid = true, qtext = "What is your address?", qdisplay = 0, qorder = 5, spantext = "Address Details", spanid = 103 },
            new() { qid = false, qtext = "What is your city?", qdisplay = 1, qorder = 6, spantext = "Address Details", spanid = 103 }
        ];

        private static IReadOnlyList<tblMahaweb7response> GetResponses() =>
        [
            new() { responseid = 1, responsetext = "Strongly Agree", qid = 1 },
            new() { responseid = 2, responsetext = "Agree", qid = 1 },
            new() { responseid = 3, responsetext = "Neutral", qid = 1 },
            new() { responseid = 4, responsetext = "Disagree", qid = 1 },
            new() { responseid = 5, responsetext = "Strongly Disagree", qid = 1 },
            new() { responseid = 6, responsetext = "Yes", qid = 2 },
            new() { responseid = 7, responsetext = "No", qid = 2 },
            new() { responseid = 8, responsetext = "Excellent", qid = 3 },
            new() { responseid = 9, responsetext = "Good", qid = 3 },
            new() { responseid = 10, responsetext = "Average", qid = 3 }
        ];
    }
}

