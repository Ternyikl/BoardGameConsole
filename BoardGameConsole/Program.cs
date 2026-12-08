using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var statisztika = new Statisztika();

            var boardgames = statisztika.ImportData();

            Console.WriteLine($"Társasjátékok száma: {statisztika.BoardGamesCount(boardgames)}");
            Console.WriteLine($"A legtöbb játékossal játszható társasjáték: {statisztika.BoardGamesWithMostPlayer(boardgames).ToString()}");
            Console.WriteLine($"Legalább 4 játékossal játszható társajátékok: {statisztika.BoardGamesWith4playerUp(boardgames)}");

            var boardgamesSelectedCategory = statisztika.SelectedCategory(boardgames);

            if (boardgamesSelectedCategory.Count != 0) 
            { 
                foreach ( var boardgame in boardgamesSelectedCategory ) 
                { 
                    Console.WriteLine(boardgame.ToString()); 
                }
            }
        }
    }
}
