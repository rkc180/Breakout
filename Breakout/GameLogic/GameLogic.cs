namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level.Level;
using Breakout.Level.LevelManager;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Utilities;

/// <summary>
/// The game logic for the Breakout game.
/// </summary>
public class GameLogic : IGameLogic {
    /// <summary> A boolean indicating whether the game is over. </summary>
    public bool IsGameOver {
        get; private set;
    }
    private readonly CollisionHandler collisionHandler = new();

    /// <summary>
    /// Updates game and checks for win and lose conditions. It also delegates loading 
    /// the next level once the current level is complete.
    /// </summary>
    /// <param name="player">The player entity.</param>
    /// <param name="balls">The ball container.</param>
    /// <param name="levelManager">The level manager.</param>
    public void Update(ref Player player, ref EntityContainer<Ball> balls, ILevelManager levelManager) {
        UpdateEntities(player, balls, levelManager.ActiveLevel);
        if (balls.CountEntities() == 0 && player.Health > 0) {
            Ball ball = new(new Image(FileIO.GetProjectPath() + "/Assets/Images/ball.png"));
            balls.AddEntity(ball);
            player.DecrementHealth();
        }
        if (levelManager.ActiveLevel.IsTimeOver() || player.Health == 0) {
            GameOver();
            return;
        }
        if (levelManager.ActiveLevel.IsLevelDone()) {
            ResetLevel(ref balls);
            levelManager.NextLevel();
        }
    }

    /// <summary>
    /// Resets the level.
    /// </summary>
    /// <param name="balls">The container of balls to clear and add a new ball to.</param>
    private static void ResetLevel(ref EntityContainer<Ball> balls) {
        balls = new EntityContainer<Ball>();
        Ball ball = new(new Image(FileIO.GetProjectPath() + "/Assets/Images/ball.png"));
        balls.AddEntity(ball);
    }

    /// <summary>
    /// Method for switching to a game lost state when the game is lost.
    /// </summary>
    private void GameOver() {
        EventBus.GetBus().RegisterEvent(new GameEvent {
            EventType = GameEventType.GameStateEvent,
            Message = "CHANGE_STATE",
            StringArg1 = "GAME_LOST"
        });
        IsGameOver = true;
    }

    /// <summary>
    /// Updates all entities by moves them and delegates collision handling to other methods.
    /// </summary>
    /// <param name="player">The player</param>
    /// <param name="balls">The container that contains the balls</param>
    /// <param name="level">The current level</param>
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