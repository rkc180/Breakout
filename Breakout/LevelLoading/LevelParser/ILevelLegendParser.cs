namespace Breakout.LevelLoading.LevelParser;

interface ILevelLegendParser
{
    public Dictionary<char,string> ParseLegend(IEnumerable<string> data);
}