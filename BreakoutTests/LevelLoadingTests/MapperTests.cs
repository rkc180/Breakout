namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelParser;

public class MapperTests {
    private IValidator validator = null!;
    private IMapper mapper = null!;

    private readonly List<string> validLegendData = new() { "#) 1.png", "l) 2.png" };

    [SetUp]
    public void Setup() {
        this.validator = new Validator();
        this.mapper = new Mapper();
    }

    [Test]
    public void TestEmptyLegendData() {
        Assert.That(mapper.MapDataToDict(new List<string>(), ") ", data => validator.ValidateLegendData(data)), Is.Empty);
    }

    [Test]
    public void TestEmptyMetaData() {
        Assert.That(mapper.MapDataToDict(new List<string>(), ": ", data => validator.ValidateMetaData(data)), Is.Empty);
    }

    [Test]
    public void TestValidLegendData() {
        Assert.That(mapper.MapDataToDict(validLegendData, ") ", data => validator.ValidateLegendData(data)), Is.EqualTo(new Dictionary<string, string> { { "#", "1.png" }, { "l", "2.png" } }));
    }
}
