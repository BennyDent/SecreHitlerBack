
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.Identity.Client;
using Newtonsoft.Json.Schema;
using SecretHitlerGeekTime.Enums;
using SecretHitlerGeekTime.Models;
using SecretHitlerGeekTime.Models.InputModels;
using SecretHitlerGeekTime.Models.Interfaces;
using SecretHitlerGeekTime.Models.JoinTables;
using SecretHitlerGeekTime.Models.ReturnModel;
using SecretHitlerGeekTime.Models.WinLoss;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Numerics;
using System.Reflection;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using System.Globalization;
namespace SecretHitlerGeekTime.Controllers
{




    [Route("")]
    [ApiController]
   public class MainController : Controller
    {

        private readonly SecretHitlerContext _main_context;


        public MainController(SecretHitlerContext input)
        {
            _main_context = input;
        }
        
        [Route("/create/player")]
        [HttpPost]
        public async Task<ActionResult> CreatePlayer(InputModel input)
        {
            if (await _main_context.players.FindAsync(input.Name)!=null)
            {
                return Conflict();
            }
            Console.WriteLine("zdec");
            var player = new Player(input.Name);

          
                var player_count = new BestPlayerCount(player);

                _main_context.best_player_count.Add(player_count);
            
                player.best_player_count = player_count;



            for(var i =0; i< Enum.GetNames(typeof(PlayerRole)).Length; i++)
            {
                Console.WriteLine("lohushka");
                Console.WriteLine(i);
                var player_role_statistic = new PlayerStatistic(player, (PlayerRole)i);

                player.player_statistic.Add(player_role_statistic);
               _main_context.playerStatistic.Add(player_role_statistic);

           
            }

            _main_context.players.Add(player);


            Console.WriteLine("pizdec");
            try
            {
             var result =   await _main_context.SaveChangesAsync();

                Console.WriteLine("gegege");
                Console.WriteLine(result);
            }
            catch (Exception ex)
            {

                return BadRequest();
            }




            return Ok();

        }


        [Route("/get/game/date/{date_string}/{game_index_coursor}/{take}")]
        [HttpGet]
       async public Task<ActionResult> GamesOnDataReturn(string date_string, int game_index_coursor, int take)
        {

            var hasMore = true;


            DateTime date;

           var is_success=  DateTime.TryParseExact(date_string, "d.MM.yyyy", null, DateTimeStyles.AdjustToUniversal,   out date);

            if (!is_success) {

                return BadRequest();
            }
            Console.WriteLine(date.ToString());

            var result = _main_context.games.Where(a => a.date.Date == date.Date && a.game_index > game_index_coursor).OrderBy(a => a.game_index).Take(take).ToList();

            if (result.Count() != 0)
            {
  Console.WriteLine(result.Last().game_index);
            }
          

           
         
 if (result.Count() < take&& _main_context.games.Where(a=>a.date.Date == date.Date && a.game_index > game_index_coursor).Any())
                {
                    hasMore = false;
                }


            var for_return = new List<GameReturn>();
                foreach (var game in result)
                {
                Console.WriteLine(game.Id);
                for_return.Add(new GameReturn(game));
                }

           
            if (result.Count() == 0) {

                return Ok();
            }

            Console.WriteLine("lalalal");
            Console.WriteLine(JsonSerializer.Serialize(for_return));

            return Ok(new {page=for_return, coursors=new string[1] { result.Last().game_index.ToString()}, hasMore=hasMore });
        }




        public void PlayerWinrate(Player player, int role )
        {

            Console.WriteLine(player.games.Count());



            var player_statistic = player.player_statistic.Where(a=> a.role==(PlayerRole)role).First();

                player_statistic.role_winrate = WinrateReturn(player, (PlayerRole)role);
                player_statistic.role_played_games = ReturnGames(player, (PlayerRole)role);
                player_statistic.role_won_games = ReturnWonGames(player, (PlayerRole)role);

           

            

        }


        [Route("/create/game")]
        [HttpPost]
        public async Task<ActionResult> CreateGame(GameInput input)
        {

            if (input.Name == "")
            {
                input.Name = "Игра " + " №" + input.game_index.ToString();

            }


          

            Console.WriteLine(JsonSerializer.Serialize(input));
            Game game = new Game(input.date, input.is_liberal, input.game_index, input.Name);
            foreach (var player_win in input.players)
            {
                Player player = await _main_context.players.FindAsync(player_win.name);
                var new_game_players = new PlayerGame(game, player, player_win.role, player_win.is_won);
                game.players.Add(new_game_players);
                player.games.Add(new_game_players);



                await PlayerStatisticUpdate(player, (PlayerRole)player_win.role, player_win.is_won);

                    _main_context.playerGames.Add(new_game_players);

                }
                foreach (var aliance in input.aliances)
                {


                    var first_player = await _main_context.players.FindAsync(aliance.first_player);
                    var new_games_players = new PlayerGame(game, first_player, aliance.role, aliance.is_won);
                    var second_player = await _main_context.players.FindAsync(aliance.second_player);
                    var new_aliance = new AliancePlayer(new_games_players, second_player);
                    new_games_players.aliance = new_aliance;
                    new_games_players.aliance_id = new_aliance.Id;
                    game.players.Add(new_games_players);
                second_player.aliances.Add(new_aliance);

                await PlayerStatisticUpdate(first_player, (PlayerRole)aliance.role, aliance.is_won);
                await PlayerStatisticUpdate(second_player, (PlayerRole)aliance.role, aliance.is_won);
          
                    _main_context.aliances.Add(new_aliance);
                    _main_context.playerGames.Add(new_games_players);
                }

               
             _main_context.games.Add(game);
                await _main_context.SaveChangesAsync();
                return Ok();
        }

        [Route("/get/player/{Name}") ]
        [HttpGet]
        public async Task<ActionResult> ReturnPlayer(string Name)
        {
            try
            {
                Player player = await _main_context.players.FindAsync(Name);
                return Ok(new PlayerReturn(player) );
            }
            catch (Exception ex)
            {

                return BadRequest();
            }




        }

        [Route("/get/last/games/{date_string}/{take}/")]
        [Route("/get/last/games/player/{player_name}/{date_string}/{take}")]
        
        [HttpGet]
       
        public async Task<ActionResult> LastGames(string date_string, int take, string? player_name)
        {

            DateTime date;
            if (date_string == "undefined")
            {
                date = DateTime.MinValue;
            }
            else
            {
                date=  DateTime.Parse(date_string);
            }
               

            var games_result = _main_context.games.Where(a => (a.date.CompareTo(date) > 0||date_string=="undefined")&&(player_name==null||a.players.Where(a=>a.PlayerName==player_name).Any())).Include(a => a.players).OrderBy(a => a.date).Include(a=>a.players).ThenInclude(a=>a.aliance).Take(take).ToList();

            var game_return = new List<GameReturn>();
            foreach (var game in games_result)
            {
                Console.WriteLine(game.Id);
                game_return.Add(new GameReturn(game));
            }

            if (games_result.Count() > 0) { 
                return Ok(new {page=game_return,  hasMore=(games_result.Count<take ? false:true),  coursors= new List<string> { games_result.Last().date.ToString("dd.MM.yyyy") } } );
            }


            return Ok();

        }

        [Route("/get/game/{id}")]
        [HttpGet]
        public async Task<ActionResult> FindGame(Guid id)
        {
            var game = await _main_context.games.FindAsync(id);


            return Ok(new GameReturn( game));
        }

        [Route("get/player/create/search/{Name}/{take}")]
        [HttpGet]
        public async Task<ActionResult> PlayerCreateSearcher(string Name, int string_coursor, int increment_coursor, int take)
        {

          



           int SortFunction(Player a)
            {
                if (Name == "famous")
                {
                    return a.games.Count(); 
                }
                return StringIntersection(Name, a.Name);

            }
//.Where(a=>((string_coursor==StringIntersection(a.Name, Name)&&increment_coursor>increment_coursor)||(StringIntersection(a.Name,Name)<string_coursor))||(Name=="famous"))
            var players = _main_context.players.OrderByDescending(SortFunction).Take(take);

//

            var result = new List<string>();
           
            foreach(var player in players)
            {
                Console.WriteLine(player);
                result.Add(player.Name);

            }

            if (players.Count() > 0)
            {
                return Ok(result);
            }


            return Ok();
        }



public int StringIntersection(string first_string, string second_string)
            {
                if (first_string == "Lol")
                {
                    Console.WriteLine(first_string.Intersect(second_string).Count());
                }

                return first_string.Intersect(second_string).Count();
            }

        [Route("/get/player/find/{Name}/{games}/{auto_increment}/{take}")]
        [HttpGet]
        public async Task<ActionResult> PlayerSearcher(string Name, int games, int auto_increment, int take)
        {


            var list_result = new List<Player>();

            if (Name == "famous")
            {
                list_result = _main_context.players.OrderByDescending(a => a.games.Count()).Take(take).ToList();
            }
            else
            {
                string command = "SELECT TOP ({0}) [p].[Name], [p].[auto_increment_index], [p].[fascist_played_games], [p].[fascist_winrate], [p].[fascist_won_games], [p].[hitler_played_games], [p].[hitler_winrate], [p].[hitler_won_games]," +
                    " [p].[liberal_played_games], [p].[liberal_winrate], [p].[liberal_won_games], [p].[registration_date]\r\n       " +
                    "   FROM [players] AS [p]\r\n          WHERE [p].[Name] LIKE  {1} AND [p].auto_increment_index>{2} AND [p].[fascist_played_games] +[p].hitler_played_games+[p].liberal_played_games>= {3}\r\n        " +
                    "  ORDER BY [p].[fascist_played_games] + [p].[hitler_played_games] + [p].[liberal_played_games] DESC, [p].[auto_increment_index]";
                list_result = _main_context.players.FromSqlRaw(command, take,'%'+Name+'%',games, auto_increment).ToList();
            }

            Console.WriteLine('%'+Name+'%');
        
            var list_return = new List<PlayerReturn>();
            var list_return_string = new List<string>();
            foreach(var result in list_result)
            {
                Console.WriteLine(result.Name);
               
  list_return.Add(new PlayerReturn(result));
                
              
                
            }

            Console.WriteLine(list_result.Count());
            if (list_result.Count()> 0)
            {

              
                return Ok(new {page=list_return, page_string=list_return_string, coursors= new List<string>() { list_result.Last().Name.Intersect(Name).Count().ToString() }
             
                });
            }

            return Ok();
        }


        [NonAction]
        async public Task PlayerStatisticUpdate(Player player, PlayerRole role, bool isWon)
        {

           


          
           
            var player_statistic = player.player_statistic.Where(a=>a.role==role).First();

            if (isWon)
            {

                player_statistic.role_won_games += 1;

            }

            player_statistic.role_played_games += 1;

            player_statistic.role_winrate = await WinrateUpdate(player_statistic.role_played_games, player_statistic.role_won_games);

           
        }



        [NonAction]
        public int PlayerWinrateReturn(Player player, PlayerRole role)
        {
            return player.player_statistic.Where(a => a.role == (PlayerRole)role).First().role_winrate;

        }
int ReturnWonGames(Player a, PlayerRole role_enum)
            {
                return a.games.Where(b => b.role == role_enum && b.is_won).Count() + a.aliances.Where(b => b.role == role_enum && b.is_won).Count();
            }
int ReturnGames(Player a, PlayerRole role_enum) {

                return a.games.Where(b => b.role == role_enum).Count() + a.aliances.Where(b => b.role == role_enum).Count(); 
            
            }
/*

        [NonAction]
        public int ReturnProperty(Player a, PlayerRole role)
        {
            if (role==PlayerRole.LIBERAL)
            {
                return a.liberal_winrate;
            }else if (role==PlayerRole.FASCIST)
            {
                return a.fascist_winrate;
            }
            else
            {
                return a.hitler_winrate;
            }




        }

        */
      






public IQueryable<WinrateInterface> ReturnQuery<T>  ( IQueryable<T> players ,  PlayerRole role_enum,int winrate, int won_games, int played_games,string name ) where T: WinrateInterface
            {

           

           


                var result = players.OrderByDescending(a => a.player_statistic.Where(a => a.role == role_enum).First().role_winrate)

              .ThenByDescending(a => a.player_statistic.Where(a => a.role == role_enum).First().role_won_games).ThenBy(a => a.player_statistic.Where(a => a.role == role_enum).First())
              .Where(a => (a.player_statistic.Where(a => a.role == role_enum).First().role_winrate == winrate) || (a.player_statistic.Where(a => a.role == role_enum).First().role_won_games < won_games)
              || ((a.player_statistic.Where(a => a.role == role_enum).First().role_won_games == won_games && a.player_statistic.Where(a => a.role == role_enum).First().role_played_games > played_games)) || (
              a.player_statistic.Where(a => a.role == role_enum).First().role_played_games > played_games && a.Name != name

              )
              );

            return result.Cast<WinrateInterface>();
        }


        //a => WinrateReturn(a, role)


        [Route("get/best/players/{year}/{month}/{role}/{winrate}/{played_games}/{won_games}/{fourth_coursor}/{take}")]
        [HttpGet]
        public async Task<ActionResult> MonthBestPlayers(int year, int role, int month, int winrate, int played_games, int won_games, string name, int take)
        {
            var role_enum = (PlayerRole)role;
            var month_archive = _main_context.archive.Where(a=>a.month==month&&a.year==year);


            var result = ReturnQuery(month_archive, role_enum, winrate, won_games, played_games, name).Take(take).Cast<PlayerMonth>().ToList();

            var hasMore = true;


            var for_return = new List<PlayerReturnExtended>();
            foreach (var player in result)
            {

                for_return.Add(new PlayerReturnExtended((WinrateInterface)player, role_enum));

            }



            if(result.Count()<take||!ReturnQuery(month_archive,role_enum, for_return.Last().winrate, for_return.Last().wins, for_return.Last().games_played, for_return.Last().Name).Any())
            {
                hasMore = false;
            }



            return Ok();
        }




        [Route("get/best/players/last_month/{role}/{winrate}/{played_games}/{won_games}/{name}/{take}")]
        [HttpGet]

        public async Task<ActionResult> BestPlayers(int winrate,  int played_games, int won_games, string name, int take, int role)
        {
            var role_enum = (PlayerRole)role;

            /* 
            .OrderByDescending(a => (role_enum == PlayerRole.LIBERAL ? a.liberal_winrate : (role_enum == PlayerRole.FASCIST ? a.fascist_winrate : a.hitler_winrate)))
                                .ThenByDescending(a => (role_enum == PlayerRole.LIBERAL ? a.liberal_won_games : (role_enum == PlayerRole.FASCIST ? a.fascist_won_games : a.hitler_won_games)))
                                .ThenBy(a => (role_enum == PlayerRole.LIBERAL ? a.liberal_played_games : (role_enum == PlayerRole.FASCIST ? a.fascist_played_games : a.hitler_played_games)))
                                .Where(a => (role_enum == PlayerRole.LIBERAL ? a.liberal_winrate < winrate_coursor : (role_enum == PlayerRole.FASCIST ? a.fascist_winrate < winrate_coursor :
                                a.hitler_winrate < winrate_coursor)
                                
                                
                                
            ) || ((role_enum == PlayerRole.LIBERAL ? a.liberal_winrate == winrate_coursor
                                : (role_enum == PlayerRole.FASCIST ? a.fascist_winrate == winrate_coursor :
                                a.hitler_winrate == winrate_coursor) ||( (role_enum == PlayerRole.LIBERAL ? a.liberal_won_games < wins_coursor : (role_enum == PlayerRole.FASCIST ?
                                a.fascist_won_games < wins_coursor : a.hitler_won_games < wins_coursor
                          )) || (role_enum == PlayerRole.LIBERAL ? a.liberal_won_games == wins_coursor : (role_enum == PlayerRole.FASCIST ?
                                a.fascist_won_games == wins_coursor : a.hitler_won_games == wins_coursor
                          )) && ( (role_enum == PlayerRole.LIBERAL ? a.liberal_played_games > played_coursor : (role_enum ==PlayerRole.FASCIST ? a.fascist_played_games>played_coursor
                                : a.hitler_played_games>played_coursor))||
                              (  (role_enum == PlayerRole.LIBERAL ? a.liberal_played_games > played_coursor : (role_enum == PlayerRole.FASCIST ? a.fascist_played_games > played_coursor
                                : a.hitler_played_games > played_coursor)) && (a.Name !=name_coursor)
                                )
                                ) ) 
                               
                                )));
             */

         


           var result =  ReturnQuery(_main_context.players, role_enum,winrate, won_games,played_games, name).Take(10).Cast<Player>().ToList();



            var hasMore = true;
            Console.WriteLine("joyce");
            Console.WriteLine(_main_context.players.Where(a => a.games.Where(a => a.role == role_enum).Count() > 0 || a.aliances.Where(a => a.role == role_enum).Count() > 0).Count());

        


            var last_games = result.Last();

            // _main_context.players.Where(a=>).Any()

          

            var for_return = new List<PlayerReturnExtended>();
            
            
            foreach (var player in result){

                for_return.Add(new PlayerReturnExtended((WinrateInterface)player,  (PlayerRole)role));
              
            }
            if (result.Count < take || ReturnQuery(_main_context.players, role_enum, for_return.Last().winrate, for_return.Last().wins, for_return.Last().games_played, for_return.Last().Name).Take(10).Cast<Player>().ToList().Any()){
                hasMore = false;
            }

            if (result.Count > 0)
            {
                return Ok(new
                {
                    page = for_return,
                    coursors = new List<string> {
for_return.Last().winrate.ToString(), for_return.Last().wins.ToString(), for_return.Last().games_played.ToString(), for_return.Last().Name
    },
                    hasMore = hasMore
                });
            }
            return Ok();
        }






//new PaginationReturn(for_return, take, new List<string> {WinrateReturn(result.Last(), role).ToString(), result.Last().auto_increment_index.ToString()})
        [Route("get/player/winrate/{Name}")]
        [HttpGet]
        public async Task<ActionResult> PlayerWinrate(string Name) {

            var player = await _main_context.players.FindAsync(Name);
              return Ok(new { liberal_winrate = PlayerWinrateReturn(player, PlayerRole.LIBERAL), fascist_winrate = PlayerWinrateReturn(player,PlayerRole.FASCIST ), hitler_winrate = PlayerWinrateReturn( player,PlayerRole.HITLER) });
        }


        [NonAction]
        async public Task<int> WinrateUpdate(int played_games, int won_games)
        {
            
            return (int)(((float)won_games/(float)played_games) * 100.00);

        }

        
        [NonAction] 
        public  int WinrateReturn(Player player, PlayerRole role )
        {
            var played_games = (float)(player.games.Where(a=> a.role==role).Count()+player.aliances.Where(a=>a.role==role).Count());
            Console.WriteLine("name-lox");
         
            Console.WriteLine(played_games);
           
            Console.WriteLine(player.games.Where(a => a.role == role && a.is_won).Count() + (float)player.aliances.Where(a => a.role == role && a.is_won).Count());

            var games_won = (float)player.games.Where(a => a.role == role && a.is_won).Count() + (float)player.aliances.Where(a => a.role == role && a.is_won).Count();
 Console.WriteLine(games_won/ played_games);
            var winrate =( games_won/ played_games) * 100.00;

            Console.WriteLine(winrate);

            if (winrate == double.NaN)
            {
                return PlayerWinrateReturn(player, role);
            }
            return (int)winrate;

        }
       
        
    }
}
