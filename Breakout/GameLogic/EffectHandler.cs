namespace Breakout.GameLogic;

using System.Reflection.Metadata;
using Breakout.Balls;
using Breakout.Level.Level;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;


/// <summary>
/// Handles the effects of hazards and powerups in the game.
/// </summary>
public class EffectHandler : IEffectHandler {
    /// <summary>
    /// Handles the special effects in the game.
    /// </summary>
    /// <param name="effect">The effect to handle.</param>
    /// <param name="player">The player affected by the hazard.</param>
    /// <param name="balls">The container of balls.</param>
    /// <param name="level">The level.</param>
    public void HandleSpecialEffects(Entity effect, Player player, EntityContainer<Ball> balls, ILevel level) {
        if (effect is Hazard hazard) {
            HandleHazards(hazard, player, level);
        } else if (effect is PowerUp powerUp) {
            HandlePowerUps(powerUp, player, balls, level);
        }
    }

    /// <summary>
    /// Handles the effects of hazards in the game.
    /// </summary>
    /// <param name="hazard">The hazard to handle.</param>
    /// <param name="player">The player affected by the hazard.</param>
    /// <param name="level">The level.</param>
    public void HandleHazards(Hazard hazard, Player player, ILevel level) {
        switch (hazard.hazardType) {
            case HazardType.ClockDown:
                level.DecrementTime();
                break;
            case HazardType.Slowness:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "HALF_PLAYER_SPEED"
                });
                EventBus.GetBus().RegisterTimedEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "RESET_PLAYER_SPEED"
                }, TimePeriod.NewSeconds(10f));
                break;
            case HazardType.LoseLife:
                player.DecrementHealth();
                break;
        }
    }

    /// <summary>
    /// Handles the effects of powerups in the game.
    /// </summary>
    /// <param name="powerUp">The powerup to handle.</param>
    /// <param name="player">The player affected by the powerup.</param>
    /// <param name="balls">The ball container.</param>
    /// <param name="level">The lcurrent evel.</param>
    public void HandlePowerUps(PowerUp powerUp, Player player, EntityContainer<Ball> balls, ILevel level) {
        switch (powerUp.powerUpType) {
            case PowerUpType.ClockUp:
                level.IncrementTime();
                break;
            case PowerUpType.Wide:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "START_WIDE_PLAYER"
                });
                EventBus.GetBus().RegisterTimedEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "STOP_WIDE_PLAYER"
                }, TimePeriod.NewSeconds(10f));
                break;
            case PowerUpType.LifePickUp:
                player.IncrementHealth();
                break;
            case PowerUpType.SpeedPickUp:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "DOUBLE_PLAYER_SPEED"
                });
                EventBus.GetBus().RegisterTimedEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "RESET_PLAYER_SPEED"
                }, TimePeriod.NewSeconds(10f));
                break;
            case PowerUpType.SplitPowerUp:
                if (balls.CountEntities() == 1) {
                    balls.Iterate(ball => {
                        balls.AddEntity(new Ball(new Image("Assets/Images/ball.png"), ball.Shape.Position, new Vec2F(0.001f, 1f)));
                        balls.AddEntity(new Ball(new Image("Assets/Images/ball.png"), ball.Shape.Position, new Vec2F(1f, 0.5f)));
                        balls.AddEntity(new Ball(new Image("Assets/Images/ball.png"), ball.Shape.Position, new Vec2F(-1f, 0.5f)));
                        ball.DeleteEntity();
                    });
                }
                break;
        }
    }
}