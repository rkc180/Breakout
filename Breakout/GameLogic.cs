namespace Breakout;

using Breakout.Balls;
using Breakout.Blocks;
using Breakout.LevelLoading;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;


public class GameLogic : IGameLogic {
    public bool IsGameOver {
        get; private set;
    }
    public void Update(ref Player player, ref EntityContainer<Ball> balls, ILevel level) {
        player.Move();
        IterateBalls(player, balls, level);
        if (balls.CountEntities() == 0 && player.Health > 0) {
            balls.AddEntity(new Ball(new Image("Assets/Images/ball.png")));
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
        balls.AddEntity(new Ball(new Image("Assets/Images/ball.png")));
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, player);
    }

    private void GameOver() {
        EventBus.GetBus().RegisterEvent(new GameEvent {
            EventType = GameEventType.GameStateEvent,
            Message = "CHANGE_STATE",
            StringArg1 = "MAIN_MENU"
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
                ((Block) block).IsHit();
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
}