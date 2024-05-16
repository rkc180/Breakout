namespace Breakout;

using Breakout.Balls;
using Breakout.Blocks;
using Breakout.LevelLoading;
using Breakout.PowerUps;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;
using DIKUArcade.Timers;

public class GameLogic : IGameLogic {
    public bool IsGameOver {
        get; private set;
    }

    public void Update(ref Player player, ref EntityContainer<Ball> balls, ILevel level) {
        player.Move();
        IterateBalls(player, balls, level);
        PowerUpCollision(level.PowerUpEntities, player, level);
        if (balls.CountEntities() == 0 && player.Health > 0) {
            Ball ball = new(new Image("Assets/Images/ball.png"));
            balls.AddEntity(ball);
            EventBus.GetBus().Subscribe(GameEventType.TimedEvent, ball);
            player.DecrementHealth();
        }
        if (level.IsTimeOver() || player.Health == 0) {
            GameOver();
            return;
        }
        if (level.IsLevelDone()) {
            ResetLevel(ref player, ref balls);
            level.NextLevel();
        }
    }

    private static void ResetLevel(ref Player player, ref EntityContainer<Ball> balls) {
        balls = new EntityContainer<Ball>();
        Ball ball = new(new Image("Assets/Images/ball.png"));
        balls.AddEntity(ball);
        EventBus.GetBus().Subscribe(GameEventType.TimedEvent, ball);
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, player);
    }

    private void GameOver() {
        EventBus.GetBus().RegisterEvent(new GameEvent {
            EventType = GameEventType.GameStateEvent,
            Message = "CHANGE_STATE",
            StringArg1 = "GAME_LOST"
        });
        IsGameOver = true;
    }

    private static void IterateBalls(Player player, EntityContainer<Ball> balls, ILevel level) {
        balls.Iterate(ball => {
            ball.Move();
            PlayerCollision(ball, player);
            BlockCollisions(ball, level);
        });
    }

    private static void BlockCollisions(Ball ball, ILevel level) {
        level.MapEntities.Iterate(block => {
            CollisionData collision = CollisionDetection.Aabb(ball.Shape.AsDynamicShape(), block.Shape);
            if (collision.Collision) {
                Block curBlock = (Block) block;
                curBlock.IsHit();
                if (curBlock is PowerUpBlock block1 && curBlock.Health == 0) {
                    level.PowerUpEntities.AddEntity(block1.SpawnPowerUp());
                }

                switch (collision.CollisionDir) {
                    case CollisionDirection.CollisionDirDown:
                    case CollisionDirection.CollisionDirUp:
                        ball.CollideY();
                        break;
                    case CollisionDirection.CollisionDirLeft:
                    case CollisionDirection.CollisionDirRight:
                        ball.CollideX();
                        break;
                }
            }
        });
    }

    private static void PlayerCollision(Ball ball, Player player) {
        DynamicShape ballShape = ball.Shape.AsDynamicShape();
        if (CollisionDetection.Aabb(ballShape, player.Shape).Collision) {
            float ballMiddle = ballShape.Position.X + ballShape.Extent.X / 2.0f;
            float playerMiddle = player.Shape.Position.X + player.Shape.Extent.X / 2.0f;

            float distFromMiddle = ballMiddle - playerMiddle;
            ball.CollideY(distFromMiddle);
        }
    }

    private static void PowerUpCollision(EntityContainer<PowerUp> powerUps, Player player, ILevel level) {
        powerUps.Iterate(powerUp => {
            DynamicShape powerUpShape = powerUp.Shape.AsDynamicShape();
            powerUpShape.Move();

            if (CollisionDetection.Aabb(powerUpShape, player.Shape).Collision) {
                if (powerUp.powerUpType is PowerUpType.ClockUp) {
                    level.AddTime();
                } else if (powerUp.powerUpType is PowerUpType.DoubleSpeedPowerUp) {
                    EventBus.GetBus().RegisterEvent(new GameEvent {
                        EventType = GameEventType.TimedEvent,
                        Id = 0,
                        Message = "DOUBLE_BALL_SPEED"
                    });
                    EventBus.GetBus().RegisterTimedEvent(new GameEvent {
                        EventType = GameEventType.TimedEvent,
                        Id = 1,
                        Message = "HALF_BALL_SPEED"
                    }, TimePeriod.NewSeconds(2f));
                } else if (powerUp.powerUpType is PowerUpType.LifePickUp) {
                    player.IncrementHealth();
                } else if (powerUp.powerUpType is PowerUpType.SpeedPickUp) {
                    Console.WriteLine("SpeedPickUp");
                } else if (powerUp.powerUpType is PowerUpType.SplitPowerUp) {
                    Console.WriteLine("SplitPowerUp");
                }
                powerUp.DeleteEntity();
            }
        });
    }
}