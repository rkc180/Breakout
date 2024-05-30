namespace BreakoutTests.StateTests;

public class StateTransformerTests {
    [Test]
    public void TestTransformToMainMenu() {
        Assert.That(StateTransformer.TransformStringToState("MAIN_MENU"), Is.EqualTo(GameStateType.MainMenu));
    }

    [Test]
    public void TestTransformToGameRunning() {
        Assert.That(StateTransformer.TransformStringToState("GAME_RUNNING"), Is.EqualTo(GameStateType.GameRunning));
    }

    [Test]
    public void TestTransformToGamePaused() {
        Assert.That(StateTransformer.TransformStringToState("GAME_PAUSED"), Is.EqualTo(GameStateType.GamePaused));
    }

    [Test]
    public void TestTransformToGameLost() {
        Assert.That(StateTransformer.TransformStringToState("GAME_LOST"), Is.EqualTo(GameStateType.GameLost));
    }

    [Test]
    public void TestTransformToGameWon() {
        Assert.That(StateTransformer.TransformStringToState("GAME_WON"), Is.EqualTo(GameStateType.GameWon));
    }

    [Test]
    public void TestTransformToInvalidState() {
        Assert.Throws<ArgumentException>(() => StateTransformer.TransformStringToState("INVALID_STATE"));
    }

    [Test]
    public void TestTransformFromMainMenu() {
        Assert.That(StateTransformer.TransformStateToString(GameStateType.MainMenu), Is.EqualTo("MAIN_MENU"));
    }

    [Test]
    public void TestTransformFromGameRunning() {
        Assert.That(StateTransformer.TransformStateToString(GameStateType.GameRunning), Is.EqualTo("GAME_RUNNING"));
    }

    [Test]
    public void TestTransformFromGamePaused() {
        Assert.That(StateTransformer.TransformStateToString(GameStateType.GamePaused), Is.EqualTo("GAME_PAUSED"));
    }

    [Test]
    public void TestTransformFromGameWon() {
        Assert.That(StateTransformer.TransformStateToString(GameStateType.GameWon), Is.EqualTo("GAME_WON"));
    }

    [Test]
    public void TestTransformFromGameLost() {
        Assert.That(StateTransformer.TransformStateToString(GameStateType.GameLost), Is.EqualTo("GAME_LOST"));
    }

    [Test]
    public void TestTransformFromInvalidState() {
        Assert.Throws<ArgumentException>(() => StateTransformer.TransformStateToString((GameStateType) (-1)));
    }
}