namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelParser;

public class FilterTests {
    private IFilter filter;
    private List<string> emptyData;
    private List<string> validData;
    private List<string> invalidData;

    // Tom liste hvis invalid key eller ikke starter med ":" OG ikke slutter med "/"
    // Stort eller lille bogstav er ligegyldigt.

    [SetUp]
    public void Setup() {
        filter = new Filter();
        this.emptyData = new List<string>();
        this.validData = new List<string> { "map:", "k-k", "map/" };
        this.invalidData = new List<string> { "map:", "kbk", "fof", "map" };
    }

    [Test]
    public void TestEmptyFile() {
        Assert.That(filter.GetDataByKey(emptyData, "map"), Is.Empty);
    }

    [Test]
    public void TestValidData() {
        Assert.That(filter.GetDataByKey(validData, "map"), Is.EqualTo(new List<string> { "k-k" }));
    }

    [Test]
    public void TestInvalidData() {
        Assert.That(filter.GetDataByKey(invalidData, "map"), Is.Empty);
    }
}