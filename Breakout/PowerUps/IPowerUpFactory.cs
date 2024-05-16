namespace Breakout.PowerUps;
public interface IPowerUpFactory {
    PowerUpType CreatePowerUp(bool hasTimeInLevel);

    string CreatePowerUpImage(PowerUpType powerUpType);
}