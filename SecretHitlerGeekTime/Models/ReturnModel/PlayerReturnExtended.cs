using SecretHitlerGeekTime.Enums;
using SecretHitlerGeekTime.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading.RateLimiting;

namespace SecretHitlerGeekTime.Models.ReturnModel
{
    internal class PlayerReturnExtended:MainInterface
    {
        public string Name { get; set; }
        public int winrate { get; set; }
        public int wins { get; set; }
        public int games_played { get; set; }

 //bool isPlayer
        public PlayerReturnExtended(WinrateInterface winrate_interface, PlayerRole role)
        {
            Player player = (Player)winrate_interface;

       /*     if (isPlayer)
            {


            }
       */


            Name = player.Name;
            Console.WriteLine("role");
            Console.WriteLine(role);
            Console.WriteLine(player.Name);




            var player_statistic = player.player_statistic.Where(a => a.role == role).First();

            winrate = player_statistic.role_winrate;
            wins = player_statistic.role_won_games;
            games_played = player_statistic.role_played_games;

 


        



        }

       

     

    }



   


    }
