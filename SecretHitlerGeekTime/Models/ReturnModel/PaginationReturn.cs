using System;
using System.Collections.Generic;
using System.Text;
using SecretHitlerGeekTime.Models.Interfaces;
namespace SecretHitlerGeekTime.Models.ReturnModel
{
    //{hasMore=(games_result.Count()<take ? false: true),  page=game_return, coursors= new List<string> { games_result.Last().date.ToString("dd.MM.yyyy") } })
    public class PaginationReturn
    {
        public Boolean hasMore {  get; set; }
        public List<MainInterface> page { get; set; }
        public List<string> coursors { get; set; }


        public PaginationReturn(List<MainInterface> Page, int take, List<string> Coursors ) { 
            page = Page;
            this.hasMore = Page.Count() < take ? false : true;

            coursors = Coursors;



        
        }

    }
}
