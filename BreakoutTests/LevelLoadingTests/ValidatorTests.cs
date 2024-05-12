namespace BreakoutTests.LevelLoadingTests;

public class ValidatorTests {
    private IValidator validator = null!;

    [SetUp]
    public void Setup() {
        validator = new Validator();
    }
    #region TestMapDataValidation
    [Test]
    public void TestValidMapData() {
        Assert.That(validator.ValidateMapData(new List<string> { "---", "---" }), Is.True);
    }

    private static readonly object[] invalidMaps =
        {
        new object[] {new List<string>()}, // Empty map
        new object[] {new List<string> { " - " }}, // Contains space 
        new object[] {new List<string>() {  "---", "--" }}, // Width does not match
        new object[] {new List<string>() { "" }}, // Width is less than 1
    };

    [TestCaseSource(nameof(invalidMaps))]
    public void TestInvalidMapData(IEnumerable<string> data) {
        Assert.That(validator.ValidateMapData(data), Is.False);
    }
    #endregion

    #region TestMetaDataValidation
    [TestCase("Name: columns")] // Normal input
    [TestCase("L: c")] // short valid input
    [TestCase("Klfd8e3bb: c888573kfjfh3")] // long valid input
    public void TestValidMetaData(string data) {
        Assert.That(validator.ValidateMetaData(data), Is.True);
    }

    [TestCase(": columns")] // Missing key
    [TestCase("Hardened: ")] // Missing value
    [TestCase(": ")] // Missing key and value
    [TestCase("hardened: y")] // First letter not uppercase
    public void TestInvalidMetaData(string data) {
        Assert.That(validator.ValidateMetaData(data), Is.False);
    }
    #endregion

    #region TestLegendDataValidation
    [TestCase("#) test.png")]
    [TestCase("#) test2747464.png")]
    [TestCase("#) t.png")]
    public void TestValidLegendData(string data) {
        Assert.That(validator.ValidateLegendData(data), Is.True);
    }

    [TestCase("#) .png")] // For kort
    [TestCase("#: test.png")] // Forkert key
    [TestCase("#)test.png")] // No space
    [TestCase("#) test.jpeg")] // Wrong file format
    public void TestInvalidLegendData(string data) {
        Assert.That(validator.ValidateLegendData(data), Is.False);
    }
    #endregion

    #region TestLevelDataValidation
    [Test]
    public void TestValidLevelData() {
        LevelData validData = new LevelData(new List<string> { "-kc" }, new Dictionary<string, string> { { "LEVEL", "1" } },
        new Dictionary<string, string> { { "k", "test.png" }, { "c", "test.png" } });
        Assert.That(validator.ValidateLevelData(validData), Is.True);
    }

    [Test]
    public void TestEmptyLevelData() {
        Assert.That(validator.ValidateLevelData(new LevelData()), Is.False);
    }

    [Test]
    public void TestNoImageForBlock() {
        LevelData invalidData = new LevelData(new List<string> { "-kc" }, new Dictionary<string, string> { { "LEVEL", "1" } },
        new Dictionary<string, string> { { "k", "test.png" } });
        Assert.That(validator.ValidateLevelData(invalidData), Is.False);
    }

    private static readonly object[] invalidTimeTestInputs =
    {
        new object[] {new Dictionary<string, string>() { { "Time", "-1" } }}, // Invalid negative
        new object[] {new Dictionary<string, string>() { { "Time", "a" } }} // Invalid non-numeric
    };

    [TestCaseSource(nameof(invalidTimeTestInputs))]
    public void TestInvalidTime(Dictionary<string, string> metaData) {
        LevelData data = new(new List<string>() { "-k-" }, metaData, new Dictionary<string, string>() { { "k", "test.png" } });
        Assert.That(validator.ValidateLevelData(data), Is.False);
    }


    [Test]
    public void TestValidTime() {
        LevelData data = new(new List<string>() { "-k-" }, new Dictionary<string, string>() { { "Time", "30" } }, new Dictionary<string, string>() { { "k", "test.png" } });
        Assert.That(validator.ValidateLevelData(data), Is.True);
    }


    #endregion
}