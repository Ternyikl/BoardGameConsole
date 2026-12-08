using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BoardGameConsole
{
    internal class Statisztika
    {
        private readonly string connectionString;

        public Statisztika()
        {
            this.connectionString = "Server=localhost;Database=boardgamedb;User Id=root;Pwd='';";
        }

        public List<BoardGame> ImportData()
        {
            var boardgames = new List<BoardGame>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM boardgames";
                    using(MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using(MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BoardGame boardGame = new BoardGame(
                                    reader.GetInt32("id"),
                                    reader.GetString("name"),
                                    reader.GetString("category"),
                                    reader.GetInt32("players")
                                    );
                                boardgames.Add(boardGame);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Hiba az adatbázis betöltése során: " + ex.Message);
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nem az adatbázis köthető hiba történt: " + ex.Message);
                Environment.Exit(1);
            }
            return boardgames;
        }

        public int BoardGamesCount(List<BoardGame> boardgames)
        {
            return boardgames.Count;
        }

        public BoardGame BoardGamesWithMostPlayer(List<BoardGame> boardgames)
        {
            return boardgames.OrderByDescending(x => x.PlayerCount).First();
        }

        public int BoardGamesWith4playerUp(List<BoardGame> boardgames)
        {
            return boardgames.Where(X => X.PlayerCount >= 4).ToList().Count;
        }

        public List<BoardGame> SelectedCategory(List<BoardGame> boardgames)
        {
            Console.Write("adja meg a kereset kategoriát: ");
            string searchedCategory = Console.ReadLine();

            List<BoardGame> boardgamesSelectedCategory = new List<BoardGame>();

            if (boardgames.Select(x => x.Category).Contains(searchedCategory))
            {
                boardgamesSelectedCategory = boardgames.Where( x => x.Category == searchedCategory ).ToList();
            }
            else
            {
                Console.WriteLine("A kereset kategotia nem szerepel a listában!");
            }

            return boardgamesSelectedCategory;
        }
    }
}
