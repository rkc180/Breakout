namespace BreakoutTests.LevelLoadingTests.ValidatorTests;

using Breakout.LevelLoading.LevelValidator;

public class ValidatorLegendTests {
    private ValidatorLegend validatorLegend;
    [SetUp]
    public void Setup() {
        validatorLegend = new ValidatorLegend();
    }

    [Test]
    public void TestValidData() {
        List<string> data = new List<string> {
            "#) test.png"
        };
        Assert.That(validatorLegend.Validate(data), Is.True);
    }

    [Test]
    public void TestInvalidLength() {
        List<string> data = new List<string> {
            "#) .png"
        };
        Assert.That(validatorLegend.Validate(data), Is.False);
    }

    [Test]
    public void TestInvalidKey() {
        List<string> data = new List<string> {
            "#: test.png"
        };
        Assert.That(validatorLegend.Validate(data), Is.False);
    }

    [Test]
    public void TestValidKeyNoSpace() {
        List<string> data = new List<string> {
            "#)test.png"
        };
        Assert.That(validatorLegend.Validate(data), Is.False);
    }

    [Test]
    public void TestInvalidFileFormat() {
        List<string> data = new List<string> {
            "#) test.jpeg"
        };
        Assert.That(validatorLegend.Validate(data), Is.False);
    }
}