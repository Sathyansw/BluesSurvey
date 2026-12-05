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

        public DbSet<tblMahawebdata> tblMahawebdata => Set<tblMahawebdata>();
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

            modelBuilder.Entity<tblMahawebdata>().HasNoKey();
            modelBuilder.Entity<tblMahaweb7Questions>().HasNoKey();
            modelBuilder.Entity<tblMahaweb7response>().HasNoKey();
            modelBuilder.Entity<TblUsers>().HasNoKey();
        }
    }
}
