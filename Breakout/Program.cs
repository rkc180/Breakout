namespace Breakout;
using System;
using DIKUArcade.GUI;
using Breakout.LevelLoading.LevelReader;
using Breakout.LevelLoading.LevelParser;
using Breakout.LevelLoading;


class Program {
    static void Main(string[] args) {
        var windowArgs = new WindowArgs() { Title = "Breakout v0.1" };
        var game = new Game(windowArgs);
        game.Run();

        
        // LevelReader reader = new LevelReader();
        // LevelParser parser = new LevelParser();
        // IEnumerable<string> data = reader.ReadLevel("level1.txt");
        // LevelData levelData = parser.ParseLevel(data);

        // foreach (var lines in levelData.MapData){
        //     Console.WriteLine(lines);
        // }
        // Console.WriteLine(" ");
        // foreach (var lines in levelData.MetaData){
        //     Console.WriteLine(lines);
        // }
        // Console.WriteLine(" ");
        // foreach (var lines in levelData.LegendData){
            
    }
}