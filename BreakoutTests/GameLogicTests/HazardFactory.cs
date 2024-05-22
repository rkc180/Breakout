namespace BreakoutTests.GameLogicTests;

public class HazardFactoryTests {
    private HazardFactory hazardFactory = null!;

    [SetUp]
    public void Setup() {
        this.hazardFactory = new HazardFactory();
    }

    [Test]
    public void TestCreateSpecialEffect() {
        Assert.That(this.hazardFactory.CreateSpecialEffect(true), Is.InstanceOf<HazardType>());
        Assert.That(this.hazardFactory.CreateSpecialEffect(false), Is.InstanceOf<HazardType>());
    }

    [Test]
    public void TestCreateSpecialEffectImage() {
        Assert.That(this.hazardFactory.CreateSpecialEffectImage(HazardType.ClockDown), Is.EqualTo("clock-down"));
        Assert.That(this.hazardFactory.CreateSpecialEffectImage(HazardType.LoseLife), Is.EqualTo("LoseLife"));
        Assert.That(this.hazardFactory.CreateSpecialEffectImage(HazardType.Slowness), Is.EqualTo("Slowness"));
        Assert.That(() => this.hazardFactory.CreateSpecialEffectImage((HazardType) (-1)), Throws.TypeOf<ArgumentException>());
    }
}