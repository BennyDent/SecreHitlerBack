using System;
using System.Collections.Generic;
using System.Text;
using SecretHitlerGeekTime.Models;
using SecretHitlerGeekTime.Models.Interfaces;
using System.ComponentModel.DataAnnotations;
using SecretHitlerGeekTime.Enums;
namespace SecretHitlerGeekTime.Models
{



    public class PlayerStatistic: StatisticAbstractClass
    {
        [Key]
        public Guid Id { get; set; }


        public Player player { get; set; }


        public string playerName { get; set; }
        
     
        public PlayerStatistic()
        {

        }

        public PlayerStatistic(Player player, PlayerRole role):base()
        {

            playerName = player.Name;
            this.player = player;
            this.role = role;

        }

    }

   

    } 
 public class PlayerMonthStatistic: StatisticAbstractClass
    {
        [Key]
        public Guid Id { get; set; }
        public PlayerMonth player_month { get; set; }
        public Guid player_monthId { get; set; }


        public PlayerMonthStatistic() { }


        public PlayerMonthStatistic(PlayerMonth playerMonth, PlayerRole role): base()
        {
        this.role = role;
            player_month = playerMonth;
            player_monthId = playerMonth.Id;
        }


}
