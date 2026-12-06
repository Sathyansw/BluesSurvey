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
            var changed = false;

            if (!context.Set<tblMahaweb7Questions>().Any())
            {
                context.Set<tblMahaweb7Questions>().AddRange(GetQuestions());
                changed = true;
            }

            if (!context.Set<tblMahaweb7response>().Any())
            {
                context.Set<tblMahaweb7response>().AddRange(GetResponses());
                changed = true;
            }

            if (changed)
            {
                context.SaveChanges();
            }
        }

        public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
        {
            var changed = false;

            if (!await context.Set<tblMahaweb7Questions>().AnyAsync(cancellationToken))
            {
                await context.Set<tblMahaweb7Questions>().AddRangeAsync(GetQuestions(), cancellationToken);
                changed = true;
            }

            if (!await context.Set<tblMahaweb7response>().AnyAsync(cancellationToken))
            {
                await context.Set<tblMahaweb7response>().AddRangeAsync(GetResponses(), cancellationToken);
                changed = true;
            }

            if (changed)
            {
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        public static IReadOnlyList<tblMahaweb7Questions> GetQuestions() =>
        [
            new() { qid = 1, qtext = "What is your name?", qdisplay = 1, qorder = 1, spantext = "¿Cuál es tu nombre?", spanid = 101 },
            new() { qid = 2, qtext = "What is your age?", qdisplay = 1, qorder = 2, spantext = "¿Cuál es tu edad?", spanid = 102 },
            new() { qid = 3, qtext = "What is your email?", qdisplay = 1, qorder = 3, spantext = "¿Cuál es tu correo electrónico?", spanid = 103 },
            new() { qid = 4, qtext = "What is your phone number?", qdisplay = 1, qorder = 4, spantext = "¿Cuál es tu número de teléfono?", spanid = 104 },
            new() { qid = 5, qtext = "What is your address?", qdisplay = 1, qorder = 5, spantext = "¿Cuál es tu dirección?", spanid = 105 },
            new() { qid = 6, qtext = "What is your city?", qdisplay = 1, qorder = 6, spantext = "¿En qué ciudad vives?", spanid = 106 },
            new() { qid = 7, qtext = "What is your country?", qdisplay = 1, qorder = 7, spantext = "¿En qué país vives?", spanid = 107 },
            new() { qid = 8, qtext = "What is your occupation?", qdisplay = 1, qorder = 8, spantext = "¿Cuál es tu ocupación?", spanid = 108 }
        ];

        public static IReadOnlyList<tblMahaweb7response> GetResponses() =>
        [
            // Question 1
            new() { Responseid = 1, ResponseText = "Excellent", qid = 1 },
            new() { Responseid = 2, ResponseText = "Very Good", qid = 1 },
            new() { Responseid = 3, ResponseText = "Good", qid = 1 },
            new() { Responseid = 4, ResponseText = "Average", qid = 1 },
            new() { Responseid = 101, ResponseText = "Excelente", qid = 1 },
            new() { Responseid = 102, ResponseText = "Muy bueno", qid = 1 },
            new() { Responseid = 103, ResponseText = "Bueno", qid = 1 },
            new() { Responseid = 104, ResponseText = "Regular", qid = 1 },

            // Question 2
            new() { Responseid = 5, ResponseText = "Under 18", qid = 2 },
            new() { Responseid = 6, ResponseText = "18-25", qid = 2 },
            new() { Responseid = 7, ResponseText = "26-40", qid = 2 },
            new() { Responseid = 8, ResponseText = "Above 40", qid = 2 },
            new() { Responseid = 105, ResponseText = "Menos de 18", qid = 2 },
            new() { Responseid = 106, ResponseText = "18-25", qid = 2 },
            new() { Responseid = 107, ResponseText = "26-40", qid = 2 },
            new() { Responseid = 108, ResponseText = "Más de 40", qid = 2 },

            // Question 3
            new() { Responseid = 9, ResponseText = "Gmail", qid = 3 },
            new() { Responseid = 10, ResponseText = "Outlook", qid = 3 },
            new() { Responseid = 11, ResponseText = "Yahoo", qid = 3 },
            new() { Responseid = 12, ResponseText = "Other", qid = 3 },
            new() { Responseid = 109, ResponseText = "Gmail", qid = 3 },
            new() { Responseid = 110, ResponseText = "Outlook", qid = 3 },
            new() { Responseid = 111, ResponseText = "Yahoo", qid = 3 },
            new() { Responseid = 112, ResponseText = "Otro", qid = 3 },

            // Question 4
            new() { Responseid = 13, ResponseText = "Mobile", qid = 4 },
            new() { Responseid = 14, ResponseText = "Landline", qid = 4 },
            new() { Responseid = 15, ResponseText = "Both", qid = 4 },
            new() { Responseid = 16, ResponseText = "Other", qid = 4 },
            new() { Responseid = 113, ResponseText = "Teléfono móvil", qid = 4 },
            new() { Responseid = 114, ResponseText = "Teléfono fijo", qid = 4 },
            new() { Responseid = 115, ResponseText = "Ambos", qid = 4 },
            new() { Responseid = 116, ResponseText = "Otro", qid = 4 },

            // Question 5
            new() { Responseid = 17, ResponseText = "Home Address", qid = 5 },
            new() { Responseid = 18, ResponseText = "Office Address", qid = 5 },
            new() { Responseid = 19, ResponseText = "Temporary Address", qid = 5 },
            new() { Responseid = 20, ResponseText = "Other", qid = 5 },
            new() { Responseid = 117, ResponseText = "Dirección particular", qid = 5 },
            new() { Responseid = 118, ResponseText = "Dirección de oficina", qid = 5 },
            new() { Responseid = 119, ResponseText = "Dirección temporal", qid = 5 },
            new() { Responseid = 120, ResponseText = "Otro", qid = 5 },

            // Question 6
            new() { Responseid = 21, ResponseText = "Chennai", qid = 6 },
            new() { Responseid = 22, ResponseText = "Coimbatore", qid = 6 },
            new() { Responseid = 23, ResponseText = "Bangalore", qid = 6 },
            new() { Responseid = 24, ResponseText = "Other", qid = 6 },
            new() { Responseid = 121, ResponseText = "Chennai", qid = 6 },
            new() { Responseid = 122, ResponseText = "Coimbatore", qid = 6 },
            new() { Responseid = 123, ResponseText = "Bangalore", qid = 6 },
            new() { Responseid = 124, ResponseText = "Otra opción", qid = 6 },

            // Question 7
            new() { Responseid = 25, ResponseText = "India", qid = 7 },
            new() { Responseid = 26, ResponseText = "United States", qid = 7 },
            new() { Responseid = 27, ResponseText = "United Kingdom", qid = 7 },
            new() { Responseid = 28, ResponseText = "Other", qid = 7 },
            new() { Responseid = 125, ResponseText = "India", qid = 7 },
            new() { Responseid = 126, ResponseText = "Estados Unidos", qid = 7 },
            new() { Responseid = 127, ResponseText = "Reino Unido", qid = 7 },
            new() { Responseid = 128, ResponseText = "Otro", qid = 7 },

            // Question 8
            new() { Responseid = 29, ResponseText = "Software Developer", qid = 8 },
            new() { Responseid = 30, ResponseText = "Teacher", qid = 8 },
            new() { Responseid = 31, ResponseText = "Business Owner", qid = 8 },
            new() { Responseid = 32, ResponseText = "Other", qid = 8 },
            new() { Responseid = 129, ResponseText = "Desarrollador de software", qid = 8 },
            new() { Responseid = 130, ResponseText = "Profesor", qid = 8 },
            new() { Responseid = 131, ResponseText = "Propietario de negocio", qid = 8 },
            new() { Responseid = 132, ResponseText = "Otro", qid = 8 }
        ];
    }
}
