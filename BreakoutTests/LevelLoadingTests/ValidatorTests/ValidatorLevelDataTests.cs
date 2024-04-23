namespace BreakoutTests.LevelLoadingTests.ValidatorTests;

using Breakout.LevelLoading.LevelValidator;
using Breakout.LevelLoading;

public class ValidatorLevelDataTests {
    private ValidatorLevelData validatorLevelData;
    private LevelData validData;
    private LevelData invalidData;
    private LevelData emptyData;

    //if (data.MapData.Count() == 0 || data.MetaData.Count() == 0 || data.LegendData.Count() == 0)
    //if (!data.LegendData.ContainsKey(c.ToString()))
                
    //if (c == '-') - For at få C1 = 100%

    [SetUp]
    public void Setup() {
        this.validatorLevelData = new ValidatorLevelData();
        List<string> mapData = new List<string> { "-kc" };
        Dictionary<string, string> metaData = new Dictionary<string,string> { { "LEVEL", "1" } };
        Dictionary<string, string> legendData = new Dictionary<string,string> { {"k", "test.png"}, {"c", "test.png"} };
        Dictionary<string, string> invalidLegendData = new Dictionary<string,string> { {"k", "test.png"} };
        
        this.validData = new LevelData(mapData, metaData, legendData);
        this.invalidData = new LevelData(mapData, metaData, invalidLegendData);
        
        this.emptyData = new LevelData(new List<string>(), new Dictionary<string,string>(), new Dictionary<string,string>());
    }

    [Test]
    public void TestValidLevelData() {
        Assert.That(validatorLevelData.Validate(validData), Is.True);
    }

    [Test]
    public void TestEmptyLevelData() {
        Assert.That(validatorLevelData.Validate(emptyData), Is.False);
    }

    [Test]
    public void TestNoImageForBlock() {
        Assert.That(validatorLevelData.Validate(invalidData), Is.False);
    }
}