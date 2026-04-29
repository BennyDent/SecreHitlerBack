using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.Utils
{
    public class BestPlayersCoursor
    {

        public int winrrate_coursor {  get; set; }
        public int played_games_coursor { get; set; }

        public int won_games_coursor { get; set; }

        public int auto_index_coursor { get; set; }
        



        public BestPlayersCoursor(int winrate_coursor, int played_games_coursor, int won_game_coursor, int auto_index_coursor)
        {

            this.winrrate_coursor = winrate_coursor;
            this.played_games_coursor = played_games_coursor;
            this.won_games_coursor= won_game_coursor;
            this.auto_index_coursor = auto_index_coursor;


        }

    }




}
