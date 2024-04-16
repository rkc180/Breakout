namespace Breakout.LevelLoading.LevelParser;

interface ILevelLegendParser
{
    Dictionary<char,string> ParseLegend(IEnumerable<string> data);
}