namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;

public class EffectHandler {

    public void HandleHazards(Hazard hazard, Player player, ILevel level) {
        switch (hazard.hazardType) {
            case HazardType.ClockDown:
                level.RemoveTime();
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

    public void HandlePowerUps(PowerUp powerUp, Player player, EntityContainer<Ball> balls, ILevel level) {
        switch (powerUp.powerUpType) {
            case PowerUpType.ClockUp:
                level.AddTime();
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