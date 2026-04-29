using Microsoft.Identity.Client;
using SecretHitlerGeekTime.Models.InputModels;
using SecretHitlerGeekTime.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.ReturnModel
{
    internal class GameReturn:MainInterface
    {
        public  string Name {  get; set; }
        public List<PlayerWonReturn> player_win {  get; set; }
        public DateTime date { get; set; }

        public Guid id { get; set; }


        public GameReturn(Game game) {

            Name = game.Name;
            id = game.Id;
            player_win = new List<PlayerWonReturn>();
            date = game.date;
            foreach(var player in game.players)
            {
                Console.WriteLine(player.PlayerName);
                player_win.Add(new PlayerWonReturn(player));
            }

        
        }
    }
}
