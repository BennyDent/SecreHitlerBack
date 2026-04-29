using Microsoft.EntityFrameworkCore;
using SecretHitlerGeekTime.Models;
using SecretHitlerGeekTime.Models.WinLoss;
using SecretHitlerGeekTime.Models.JoinTables;
namespace SecretHitlerGeekTime
{
    
    public class SecretHitlerContext: DbContext
    {

        public DbSet<BestPlayerCount> best_player_count {  get; set; }
        public DbSet<PlayerMonth> archive {  get; set; }
        public DbSet<AliancePlayer> aliances {  get; set; }

        public DbSet<PlayerGame> playerGames { get; set; }

        public DbSet<PlayerMonthStatistic> player_month_statistics { get; set; }

    


        public DbSet<PlayerStatistic> playerStatistic { get; set; }
        public DbSet<Player> players { get; set; }

        public DbSet<Game> games { get; set; }


        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {

            }
        }

        public SecretHitlerContext(DbContextOptions<SecretHitlerContext> options) :base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<PlayerMonthStatistic>().HasOne(a => a.player_month).WithMany(a => a.player_statistic).HasForeignKey(a=>a.player_monthId);
            modelBuilder.Entity<BestPlayerCount>().HasOne(a => a.player).WithOne(a=>a.best_player_count).HasForeignKey<BestPlayerCount>(a=>a.playerName);
            modelBuilder.Entity<PlayerStatistic>().HasOne(a => a.player).WithMany(a => a.player_statistic).HasForeignKey(a=>a.playerName);
            modelBuilder.Entity<PlayerGame>().HasOne(a => a.Player).WithMany(a => a.games).HasForeignKey(a=>a.PlayerName);
            modelBuilder.Entity<PlayerGame>().HasOne(a => a.Game).WithMany(a => a.players).HasForeignKey(a => a.GameId);
            modelBuilder.Entity<PlayerGame>().HasOne(a => a.aliance).WithOne(a => a.first_player).HasForeignKey<PlayerGame>(a => a.aliance_id);
            modelBuilder.Entity<AliancePlayer>().HasOne(a => a.second_player).WithMany(a => a.aliances).HasForeignKey(a => a.second_player_name).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Game>().Navigation(a => a.players).AutoInclude();
            modelBuilder.Entity<Player>().Navigation(a=> a.games).AutoInclude();
            modelBuilder.Entity<Player>().Navigation(a=>a.player_statistic).AutoInclude();
            modelBuilder.Entity<Player>().Navigation(a => a.aliances).AutoInclude();
            modelBuilder.Entity<PlayerGame>().Navigation(a => a.aliance).AutoInclude();
            modelBuilder.Entity<Player>().Navigation(a => a.best_player_count).AutoInclude();
        }
     
    }
}
