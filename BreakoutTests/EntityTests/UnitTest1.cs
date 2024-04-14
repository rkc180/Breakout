namespace BreakoutTests;

public class Tests {

    [SetUp]
    public void Setup() {
    }

    [Test]
    public void Test1() {
        int value = 1;
        Assert.That(value, Is.EqualTo(1));
    }
}