using SecretHitlerGeekTime.Models.JoinTables;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.InputModels
{
  public class PlayerWinInput
    {
        public string name { get; set; }
        public int role { get; set; }
       
        public bool is_won {  get; set; }


        public PlayerWinInput() { }
        public PlayerWinInput(string playerName, int Role, bool Is_won) { 
        
        
        name = playerName;
        role = Role;
        is_won = Is_won;
        
        }


        public PlayerWinInput(PlayerGame player_game)
        {   
            name = player_game.PlayerName;
            role = (int)player_game.role;
          



        }

    }
}
