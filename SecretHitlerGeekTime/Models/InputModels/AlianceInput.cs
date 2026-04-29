using SecretHitlerGeekTime.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecretHitlerGeekTime.Models.InputModels
{
    public class AlianceInput
    {
        public string first_player { get; set; }
        public string second_player { get; set; }

        public int role { get; set; }

        public bool is_won  {get; set;}
    }
}
