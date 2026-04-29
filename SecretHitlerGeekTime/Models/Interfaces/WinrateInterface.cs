using SecretHitlerGeekTime.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.Interfaces
{
    public  abstract class WinrateInterface
    {

        public  string Name { get; }

       public IList<StatisticAbstractClass> player_statistic { set; get; }


    }


    public abstract class StatisticAbstractClass
    {
        public PlayerRole role { get; set; }

      

        public int role_winrate { get; set; }

        public int role_played_games { get; set; }

        public int role_won_games { get; set; }
    }


}
