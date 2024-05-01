namespace BreakoutTests.StateTests;

using Breakout.States;
using DIKUArcade.Events;
using DIKUArcade.GUI;
using DIKUArcade.State;

public class StateMachineTest {
    StateMachine stateMachine = null!;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        stateMachine = new StateMachine();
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