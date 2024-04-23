namespace BreakoutTests.LevelLoadingTests.ValidatorTests;

using Breakout.LevelLoading.LevelValidator;

public class ValidatorMetaDataTests {
    private ValidatorMetaData validatorMetaData;
    [SetUp]
    public void Setup() {
        this.validatorMetaData = new ValidatorMetaData();
    }

    [Test]
    public void TestValidMetaData() {
        List<string> data = new List<string> {
            "Name: columns"
        };
        Assert.That(validatorMetaData.Validate(data), Is.True);
    }
    
    [Test]
    public void TestNoKey() {
        List<string> data = new List<string> {
            "Name columns"
        };
        Assert.That(validatorMetaData.Validate(data), Is.False);
    }

    [Test]
    public void TestStartWithKey() {
        List<string> data = new List<string> {
            ": columns"
        };
        Assert.That(validatorMetaData.Validate(data), Is.False);
    }

    [Test]
    public void TestEndsWithKey() {
        List<string> data = new List<string> {
            ": "
        };
        Assert.That(validatorMetaData.Validate(data), Is.False);
    }

    [Test]
    public void TestNotUpperCase() {
        List<string> data = new List<string> {
            "hardened: y"
        };
        Assert.That(validatorMetaData.Validate(data), Is.False);
    }
}