namespace Breakout.LevelLoading.LevelParser;

interface ILevelMapParser
{
    IEnumerable<string> ParseMap(IEnumerable<string> data);
}