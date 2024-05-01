namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelReader;
using DIKUArcade.Utilities;

public class LevelReaderTests {
    private ILevelReader levelReader = null!;
    private List<string> validData = null!;

    [SetUp]
    public void Setup() {
        this.levelReader = new LevelReader();
        this.validData = new List<string> { "map:", "-3-", "---", "333", "map/" };
    }

    [Test]
    public void TestReadingValidFile() {
        string filePath = Path.Combine(FileIO.GetProjectPath(), "LevelLoadingTests/valid.txt");
        Assert.That(File.Exists(filePath), Is.True);

        IEnumerable<string> data = levelReader.ReadLevel("../../../BreakoutTests/LevelLoadingTests/valid.txt");
        Assert.That(data, Is.EqualTo(validData));
    }

    [Test]
    public void TestEmptyFile() {
        string filePath = Path.Combine(FileIO.GetProjectPath(), "LevelLoadingTests/empty.txt");
        Assert.That(File.Exists(filePath), Is.True);
        Assert.That(levelReader.ReadLevel("../../../BreakoutTests/LevelLoadingTests/empty.txt"), Is.Empty);
    }

    [Test]
    public void TestFileDoesNotExist() {
        string filePath = Path.Combine(FileIO.GetProjectPath(), "../Breakout/Assets/Levels", "hej.txt");
        Assert.That(File.Exists(filePath), Is.False);
        Assert.That(levelReader.ReadLevel("hej.txt"), Is.Empty);
    }
}