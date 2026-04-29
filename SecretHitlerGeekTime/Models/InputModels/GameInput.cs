using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.InputModels
{
    public class GameInput
    {
        public List<AlianceInput> aliances  {get; set;}
        public string Name {  get; set; }
        public bool is_liberal { get; set; }
        public DateTime date { get; set; }
        public int game_index { get; set; }
        public IList<PlayerWinInput> players{ get; set; }


    }
}
