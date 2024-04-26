namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelParser;
using Breakout.LevelLoading.LevelValidator;

public class MapperTests {
    private ValidatorLegend legendValidator;
    private ValidatorMetaData metaDataValidator;
    private IMapper mapper;

    private List<string> validLegendData = new List<string> { "#) 1.png", "l) 2.png" };

    [SetUp]
    public void Setup() {
        this.legendValidator = new ValidatorLegend();
        this.metaDataValidator = new ValidatorMetaData();
        this.mapper = new Mapper();
    }

    [Test]
    public void TestInvalidValidator() {
        Assert.That(mapper.MapDataToDict(validLegendData, new ValidatorMap()), Is.Empty);
    }

    [Test]
    public void TestEmptyLegendData() {
        Assert.That(mapper.MapDataToDict(new List<string>(), legendValidator), Is.Empty);
    }

    [Test]
    public void TestEmptyMetaData() {
        Assert.That(mapper.MapDataToDict(new List<string>(), metaDataValidator), Is.Empty);
    }

    [Test]
    public void TestValidLegendData() {
        Assert.That(mapper.MapDataToDict(validLegendData, legendValidator), Is.EqualTo(new Dictionary<string, string> { { "#", "1.png" }, { "l", "2.png" } }));
    }
}
