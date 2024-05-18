namespace BreakoutTests.GameLogicTests;

public class PowerUpFactoryTests {
    private PowerUpFactory powerUpFactory = null!;

    [SetUp]
    public void Setup() {
        this.powerUpFactory = new PowerUpFactory();
    }

    [Test]
    public void TestCreateSpecialEffect() {
        Assert.That(this.powerUpFactory.CreateSpecialEffect(true), Is.InstanceOf<PowerUpType>());
        Assert.That(this.powerUpFactory.CreateSpecialEffect(false), Is.InstanceOf<PowerUpType>());
    }

    [Test]
    public void TestCreateSpecialEffectImage() {
        Assert.That(this.powerUpFactory.CreateSpecialEffectImage(PowerUpType.ClockUp), Is.EqualTo("clock-up"));
        Assert.That(this.powerUpFactory.CreateSpecialEffectImage(PowerUpType.Wide), Is.EqualTo("WidePowerUp"));
        Assert.That(this.powerUpFactory.CreateSpecialEffectImage(PowerUpType.LifePickUp), Is.EqualTo("LifePickUp"));
        Assert.That(this.powerUpFactory.CreateSpecialEffectImage(PowerUpType.SpeedPickUp), Is.EqualTo("SpeedPickUp"));
        Assert.That(this.powerUpFactory.CreateSpecialEffectImage(PowerUpType.SplitPowerUp), Is.EqualTo("SplitPowerUp"));
        Assert.That(() => this.powerUpFactory.CreateSpecialEffectImage((PowerUpType) (-1)), Throws.TypeOf<ArgumentException>());
    }
}