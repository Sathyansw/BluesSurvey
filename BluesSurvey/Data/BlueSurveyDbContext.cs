using BlueSurveyLib.Models;
using Microsoft.EntityFrameworkCore;

namespace BluesSurvey.Data
{
    public class BlueSurveyDbContext : DbContext
    {
        public BlueSurveyDbContext(DbContextOptions<BlueSurveyDbContext> options)
            : base(options)
        {
        }

        public DbSet<tblData> tblData => Set<tblData>();
        public DbSet<tblMahaweb7Questions> tblMahaweb7Questions => Set<tblMahaweb7Questions>();
        public DbSet<tblMahaweb7response> tblMahaweb7response => Set<tblMahaweb7response>();
        public DbSet<TblUsers> tblusers => Set<TblUsers>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder
                .UseSeeding((context, _) => SeedData.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => SeedData.SeedAsync(context, cancellationToken));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<tblMahaweb7response>()
                .HasOne(r => r.Question)
                .WithMany(q => q.Responses)
                .HasForeignKey(r => r.qid)
                .HasConstraintName("FK_tblResponse_tblResponse");

            modelBuilder.Entity<tblMahaweb7Questions>().HasData(SeedData.GetQuestions());
            modelBuilder.Entity<tblMahaweb7response>().HasData(SeedData.GetResponses());

            modelBuilder.Entity<TblUsers>()
                .ToTable("tblusers", t => t.ExcludeFromMigrations())
                .HasNoKey();
        }
    }
}
