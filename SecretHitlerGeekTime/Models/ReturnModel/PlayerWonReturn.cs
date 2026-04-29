using Microsoft.AspNetCore.Identity;
using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Text;
using SecretHitlerGeekTime.Enums;
using SecretHitlerGeekTime.Models.JoinTables;
namespace SecretHitlerGeekTime.Models.ReturnModel
{
    internal class PlayerWonReturn
    {
        public string PlayerName { get; set; }
        public Guid GameId { get; set; }
        public bool is_won {  get; set; }
        public int role {  get; set; }

        public string? second_player { get; set; }


        public PlayerWonReturn(PlayerGame player_game) { 
        
        GameId = player_game.GameId;
            
            role = (int)player_game.role;
            is_won = player_game.is_won;
            PlayerName = player_game.PlayerName;
            Console.WriteLine(player_game.aliance);
            if (player_game.aliance != null)
            {
                var game = player_game.aliance;
                second_player = game.second_player_name;
                Console.WriteLine(second_player);
            }
        
        }
    }
}
