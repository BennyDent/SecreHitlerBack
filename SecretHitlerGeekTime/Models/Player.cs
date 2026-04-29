using System.ComponentModel.DataAnnotations;
using SecretHitlerGeekTime.Models.JoinTables;
using SecretHitlerGeekTime.Models.WinLoss;
using SecretHitlerGeekTime.Models;
using SecretHitlerGeekTime.Models.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.RateLimiting;
namespace SecretHitlerGeekTime.Models
{
    public class Player:WinrateInterface
    {

        public List<AliancePlayer> aliances { get; set; }
        


         public BestPlayerCount best_player_count { get; set; }

        public ICollection<PlayerStatistic> player_statistic { get; set; }

        public List<PlayerMonth> archive {  get; set; }



     
        //public Guid Id { get; set; }
        [Key]
        public string Name { get; set; }
        public ICollection<PlayerGame> games { get; set; }
     
        
        public DateTime registration_date { get; set; }
        public Player() {
           games = new List<PlayerGame>();
            archive = new List<PlayerMonth>();
            player_statistic = new List<PlayerStatistic>();
            
        }
        public Player(string name) {
        Name = name;
            games = new List<PlayerGame>();
         registration_date = DateTime.Now;
            aliances = new List<AliancePlayer>();
                
            archive = new List<PlayerMonth>();
            player_statistic = new List<PlayerStatistic>();

        }
    }
}
