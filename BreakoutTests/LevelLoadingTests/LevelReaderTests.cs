namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading.LevelReader;
using DIKUArcade.Utilities;

public class LevelReaderTests {
    private ILevelReader levelReader;
    private List<string> validData;

    // Empty or invalid files are handled without crashing the program.
    
    // The data read from the file is stored as expected in data structures. 
    // For example, create the data structure as you would expect it to be and prove that it is as such when read from the file.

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