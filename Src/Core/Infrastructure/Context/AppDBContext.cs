
namespace _4EPlatForm.Infrastructure.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        #region Medals 
        public virtual DbSet<Medal> Medals { get; set; }
        public virtual DbSet<Org> Orgs { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<SubMedal> SubMedals { get; set; }
        public virtual DbSet<Category> Categories { get; set; }


        #endregion

        #region  lookup

        public virtual DbSet<LK_Giving_time> LK_Giving_time { get; set; }
        public virtual DbSet<LK_MedalType> LK_MedalType { get; set; }

        #endregion





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }
        public bool AllMigrationsApplied()
        {
            var applied = this.GetService<IHistoryRepository>()
                .GetAppliedMigrations()
                .Select(m => m.MigrationId);

            var total = this.GetService<IMigrationsAssembly>()
                .Migrations
                .Select(m => m.Key);

            return !total.Except(applied).Any();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
        public void Migrate()
        {
            this.Database.Migrate();
        }
    }
}
