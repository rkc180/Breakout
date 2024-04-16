namespace Breakout.LevelLoading.LevelParser;

interface ILevelMetaDataParser
{
    Dictionary<string,string> ParseMetaData(IEnumerable<string> data);
}