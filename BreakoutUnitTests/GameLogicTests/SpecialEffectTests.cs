namespace Breakout.GameLogicTests;

using BreakoutTests;

public class SpecialEffectTest {

    PowerUp powerUp = null!;
    Hazard hazard = null!;

    [SetUp]
    public void Setup() {
        powerUp = new PowerUp(new Vec2F(0.5f, 0.15f), PowerUpType.LifePickUp);
        hazard = new Hazard(new Vec2F(0.5f, 0.15f), HazardType.LoseLife);
    }

    [Test]
    public void HazardMovesAtConstantVerticalSpeedTest() {
        float oldSpeed = Helper.HandleSpeedHelper(hazard.Shape.AsDynamicShape());
        hazard.Move();
        float newSpeed = Helper.HandleSpeedHelper(hazard.Shape.AsDynamicShape());
        Assert.That(hazard.Shape.AsDynamicShape().Direction.Y, Is.LessThan(0.0f));
        Assert.That(oldSpeed, Is.EqualTo(newSpeed));
    }

    [Test]
    public void HazardGetsDeletedWhenOutOfScreen() {
        for (int i = 0; i < 100; i++) {
            hazard.Move();
        }
        Assert.That(hazard.IsDeleted(), Is.True);
    }

    [Test]
    public void PowerUpMovesAtConstantVerticalSpeedTest() {
        float oldSpeed = Helper.HandleSpeedHelper(powerUp.Shape.AsDynamicShape());
        powerUp.Move();
        float newSpeed = Helper.HandleSpeedHelper(powerUp.Shape.AsDynamicShape());
        Assert.That(powerUp.Shape.AsDynamicShape().Direction.Y, Is.LessThan(0.0f));
        Assert.That(oldSpeed, Is.EqualTo(newSpeed));
    }

    [Test]
    public void PowerUpGetsDeletedWhenOutOfScreen() {
        for (int i = 0; i < 100; i++) {
            powerUp.Move();
        }
        Assert.That(powerUp.IsDeleted(), Is.True);
    }
}