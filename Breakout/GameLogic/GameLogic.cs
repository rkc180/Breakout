namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Utilities;

public class GameLogic : IGameLogic {
    public bool IsGameOver {
        get; private set;
    }
    private readonly CollisionHandler collisionHandler = new();

    public void Update(ref Player player, ref EntityContainer<Ball> balls, ILevel level) {
        UpdateEntities(player, balls, level);
        if (balls.CountEntities() == 0 && player.Health > 0) {
            Ball ball = new(new Image(FileIO.GetProjectPath() + "/Assets/Images/ball.png"));
            balls.AddEntity(ball);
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
        Ball ball = new(new Image(FileIO.GetProjectPath() + "/Assets/Images/ball.png"));
        balls.AddEntity(ball);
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

    private void UpdateEntities(Player player, EntityContainer<Ball> balls, ILevel level) {
        player.Move();
        collisionHandler.SpecialEffectCollision(level.SpecialEffectEntities, player, level, balls);
        balls.Iterate(ball => {
            ball.Move();
            collisionHandler.PlayerCollision(ball, player);
            collisionHandler.BlockCollisions(ball, level);
        });
    }
}