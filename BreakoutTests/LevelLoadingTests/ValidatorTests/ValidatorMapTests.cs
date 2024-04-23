namespace BreakoutTests.LevelLoadingTests.ValidatorTests;

using Breakout.LevelLoading.LevelValidator;

public class ValidatorMapTests {
    private ValidatorMap validatorMap;

    [SetUp]
    public void Setup() {
        this.validatorMap = new ValidatorMap();
    }

    // Skal være højere og bredere end 0
    // Må ikke indeholde et space
    // bredden skal være det samme for alle linjer

    [Test]
    public void TestValidMap() {
        Assert.That(validatorMap.Validate(new List<string> { "---", "---" }), Is.True);
    }

    [Test]
    public void TestEmptyMap() {
        Assert.That(validatorMap.Validate(new List<string>()), Is.False);
    }

    [Test]
    public void TestContainsSpace() {
        Assert.That(validatorMap.Validate(new List<string> { " - " }), Is.False);
    }

    [Test]
    public void TestNotSameWidth() {
        Assert.That(validatorMap.Validate(new List<string> { "---", "--" }), Is.False);
    }

    [Test]
    public void TestWidthLessThanOne() {
        Assert.That(validatorMap.Validate(new List<string> { "" }), Is.False);
    }
}