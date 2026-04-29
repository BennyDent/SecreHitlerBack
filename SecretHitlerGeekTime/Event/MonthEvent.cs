
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Microsoft.Identity.Client;
using SecretHitlerGeekTime.Enums;
using SecretHitlerGeekTime.Models;
using System.Data.Entity;
namespace SecretHitlerGeekTime.Event
{
    public class MonthEvent: BackgroundService
    {
  

      




        private readonly IServiceScopeFactory _scopeFactory;





        public MonthEvent( IServiceScopeFactory scopeFactory)
        {
           _scopeFactory = scopeFactory;
          
        }




        


        public void TimerCallback()
        {

            using (var scope = _scopeFactory.CreateScope())
            {
                var _main_context = scope.ServiceProvider.GetRequiredService<SecretHitlerContext>();
                DateTime date = DateTime.Now.AddMonths(-1);


                for (var i = 0; i < Enum.GetNames(typeof(PlayerRole)).Length; i++)
                {

                    var role_enum = (PlayerRole)i;
                    var result = _main_context.players.OrderByDescending(a => a.player_statistic.Where(a => a.role == role_enum).First().role_winrate)

         .ThenByDescending(a => a.player_statistic.Where(a => a.role == role_enum).First().role_won_games).ThenBy(a => a.player_statistic.Where(a => a.role == role_enum).First()).Include(a=>a.best_player_count).Take(3).ToList();

                    Console.WriteLine(result.Count);
                    for (var b = 0; b < result.Count; b++)
                    {
 
                        var player = result[b].best_player_count;

                        Console.WriteLine(result[b].Name);

                        Console.WriteLine(result[b]);
                        if (role_enum == PlayerRole.LIBERAL)
                        {

                            switch (b)
                            {

                                case 0:
                                    player.first_place_liberal_count += 1;
                                    break;
                                case 1:
                                    player.second_place_liberal_count += 1;
                                    break;
                                case 2:
                                    player.third_place_liberal_count += 1;
                                    break;

                            }


                        }
                        else if (role_enum == PlayerRole.FASCIST)
                        {
                            switch (b)
                            {

                                case 0:
                                    player.first_place_fascist_count += 1;
                                    break;
                                case 1:
                                    player.second_place_fascist_count += 1;
                                    break;
                                case 2:
                                    player.third_place_fascist_count += 1;
                                    break;

                            }

                        }
                        else
                        {
                            switch (b)
                            {

                                case 0:
                                    player.first_place_hitler_count += 1;
                                    break;
                                case 1:
                                    player.second_place_hitler_count += 1;
                                    break;
                                case 2:
                                    player.third_place_hitler_count += 1;
                                    break;

                            }

                        }


                    }

                }
                Console.WriteLine("lepeshechka");
                foreach(var a in _main_context.best_player_count)
                {
                    Console.WriteLine(a.Id);
                    Console.WriteLine(a.playerName);
                  
                }

                try
                {
  _main_context.SaveChanges();
                }catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
              

                var players = _main_context.players.ToList();
                    foreach (var player in players)
                    {

                        var archive = new PlayerMonth(date.Year, date.Month, player);

                    Console.WriteLine("lapka");
                        for (var i = 0; i < Enum.GetNames(typeof(PlayerRole)).Length; i++)
                        {
                       
                        var role_enum = (PlayerRole)i;
                        Console.WriteLine(role_enum);
                        var player_statistic = player.player_statistic.Where(a=>a.role==role_enum).First();
                        
                        var add = new PlayerMonthStatistic(archive, role_enum);
                        add.role_winrate = player_statistic.role_winrate;
                        add.role_played_games = player_statistic.role_played_games;
                        add.role_won_games = player_statistic.role_won_games;
                        player_statistic.role_winrate = 0;
                        player_statistic.role_played_games = 0;
                        player_statistic.role_won_games = 0;


  _main_context.player_month_statistics.Add(add);
                        }
                  


                    }


                try
                {
                    _main_context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            
                
                
                Console.WriteLine("hui");
                }



           
        }



        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            var month = 0;

            using (var scope = _scopeFactory.CreateScope())
            {
                var _main_context = scope.ServiceProvider.GetRequiredService<SecretHitlerContext>();


                if (_main_context.archive.Any())
                {
month = _main_context.archive.OrderByDescending(a=>a.year).ThenByDescending(a=>a.month).First().month;
                }
                
            }

            

                while (!stoppingToken.IsCancellationRequested)
            {

                if( DateTime.Now.Month != month)
                {
                    Console.WriteLine("lelka");
                    TimerCallback();
                    month = DateTime.Now.Month;
                }


            }
        }


    }
}
