using System;
using System.Collections.Generic;
using SecretHitlerGeekTime.Models.Interfaces;
using System.Text;
using SecretHitlerGeekTime.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace SecretHitlerGeekTime.Models
{
   public class PlayerMonth:WinrateInterface
    {

        public Player player {  get; set; }

        public string Name { get; set; }



        [Key]
        public Guid Id { get; set; }


       public List<PlayerMonthStatistic> player_statistic { get; set; }

        public int year { get; set; }
        public int month { get; set; }

        public PlayerMonth() { }



 public PlayerMonth(int year, int month, Player player)
        {
            this.Id = Guid.NewGuid();
            this.player = player;
            this.Name = player.Name;
            this.month = month;
            this.year = year;

        }
    }

  


}
