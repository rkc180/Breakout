namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoading;
using Breakout.LevelLoading.LevelCreator;
using Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Math;
using DIKUArcade.GUI;

public class LevelCreatorTests {
    private LevelCreator levelCreator;
    private LevelData validLevelData;
    private List<string> mapData;
    private Dictionary<string, string> metaData;
    private Dictionary<string, string> legendData;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        this.levelCreator = new LevelCreator();
        mapData = new List<string> { "-uhn" };
        metaData = new Dictionary<string, string> { { "Hardened", "h" }, { "Unbreakable", "u" }, { "Normal", "n" }, {"PowerUp", "h"} };
        legendData = new Dictionary<string, string> { {"u", "unbreakable.png"}, {"h", "hard.png"}, {"n", "normal.png"} };
        this.validLevelData = new LevelData(mapData, metaData, legendData);
    }

    [Test]
    public void TestInvalidLevelData() {
        Assert.That(levelCreator.CreateLevel(new LevelData(new List<string>(), metaData, legendData)), Is.EqualTo(new EntityContainer<Entity>()));
    }

    [Test]
    public void TestValidLevelData() {
        EntityContainer<Entity> entities = levelCreator.CreateLevel(validLevelData);
        IEnumerator<Block> entitiesEnumerator = (IEnumerator<Block>)entities.GetEnumerator();
        Assert.That(entities.CountEntities(), Is.EqualTo(3));
        
        entitiesEnumerator.Reset();
        entitiesEnumerator.MoveNext();
        Assert.That(entitiesEnumerator.Current, Is.InstanceOf<UnbreakableBlock>());
        Assert.That(entitiesEnumerator.Current.Shape.Position, Is.EqualTo(new Vec2F(0.25f, 1.0f)));
        
        entitiesEnumerator.MoveNext();
        Assert.That(entitiesEnumerator.Current, Is.InstanceOf<HardenedBlock>());
        Assert.That(entitiesEnumerator.Current.Shape.Position, Is.EqualTo(new Vec2F(0.50f, 1.0f)));
        Assert.That(entitiesEnumerator.Current.PowerUp, Is.True);
        
        entitiesEnumerator.MoveNext();
        Assert.That(entitiesEnumerator.Current, Is.InstanceOf<Block>());
        Assert.That(entitiesEnumerator.Current.Shape.Position, Is.EqualTo(new Vec2F(0.75f, 1.0f)));
    }
}