namespace BreakoutTests.StateTests;

public class StateMachineTest {
    StateMachine stateMachine = null!;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        stateMachine = new StateMachine();
        stateMachine.AddState(GameStateType.MainMenu, MainMenu.GetInstance());
        stateMachine.AddState(GameStateType.GameRunning, GameRunning.GetInstance());
        stateMachine.AddState(GameStateType.GamePaused, GamePaused.GetInstance());
        stateMachine.AddState(GameStateType.GameLost, GameLost.GetInstance());
        stateMachine.AddState(GameStateType.GameWon, GameWon.GetInstance());
    }

    private static void SwitchState(StateMachine stateMachine, string state) {
        stateMachine.ProcessEvent(new GameEvent {
            EventType = GameEventType.GameStateEvent,
            StringArg1 = state
        });
    }

    [Test]
    public void TestIsIGameState() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<IGameState>());
    }

    [Test]
    public void TestStartsMainMenu() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }

    [Test]
    public void TestSwitchToGameRunning() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    public void TestSwitchToGameWon() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
        SwitchState(stateMachine, "GAME_WON");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameWon>());
    }

    [Test]
    public void TestSwitchToGameLost() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
        SwitchState(stateMachine, "GAME_LOST");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameLost>());
    }

    [Test]
    public void TestSwitchToGamePaused() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        SwitchState(stateMachine, "GAME_PAUSED");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());
    }

    [Test]
    public void TestSwitchPausedToRunning() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        SwitchState(stateMachine, "GAME_PAUSED");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    public void TestSwitchToMainMenuFromRunningGame() {
        SwitchState(stateMachine, "GAME_RUNNING");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        SwitchState(stateMachine, "GAME_PAUSED");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        SwitchState(stateMachine, "MAIN_MENU");
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }
}