using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SecretHitlerGeekTime.Enums;
namespace SecretHitlerGeekTime.Models.JoinTables
{
    public class AliancePlayer
    {
        [Key]
        public Guid Id { get; set; }
      
        public PlayerGame first_player {  get; set; }
  

        public Player second_player {get; set;}
        public string second_player_name {get; set;}

        public PlayerRole role { get; set; }
        public bool is_won { get; set; }


        public AliancePlayer() { }

        public AliancePlayer(PlayerGame first_player, Player second_player)
        {
            Id = Guid.NewGuid();
            this.first_player=first_player;
          
            this.second_player = second_player;
            this.second_player_name = second_player.Name;
            role = first_player.role;
            is_won = first_player.is_won;
        }


    }
}
