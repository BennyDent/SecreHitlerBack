using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using SecretHitlerGeekTime.Enums;
namespace SecretHitlerGeekTime.Models
{
    public class BestPlayerCount
    {
        [Key]
        public Guid Id { get; set; }
        public string playerName { get; set; }
        public Player player { get; set; }
        public PlayerRole player_role { get; set; }

        public int first_place_fascist_count { get; set; }
        public int second_place_fascist_count { get; set; }

        public int third_place_fascist_count { get; set; }
        public int first_place_hitler_count { get; set; }
        public int second_place_hitler_count { get; set; }

        public int third_place_hitler_count { get; set; }
        public int  first_place_liberal_count { get; set; }
        public int second_place_liberal_count { get; set; }

        public int third_place_liberal_count { get; set; }
    public BestPlayerCount() { }
    
    public BestPlayerCount(Player player)
        {
            this.player = player;
            Id = Guid.NewGuid();
            playerName = player.Name;
         
            first_place_fascist_count = 0;
            second_place_fascist_count = 0;

            third_place_fascist_count = 0;
            first_place_hitler_count = 0;
            second_place_hitler_count = 0;

            third_place_hitler_count = 0;
            first_place_liberal_count = 0;
            second_place_liberal_count = 0;

            third_place_liberal_count = 0;
    }
    }
}
