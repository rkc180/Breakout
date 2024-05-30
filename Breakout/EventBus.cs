namespace Breakout;

using DIKUArcade.Events;

/// <summary>
/// A class for ensuring only one instance of the event bus is created.
/// </summary>
public static class EventBus {
    private static GameEventBus? eventBus;

    /// <summary>
    /// Static method for getting the event bus. Uses the singleton pattern.
    /// </summary>
    public static GameEventBus GetBus() {
        return EventBus.eventBus ??= new GameEventBus();
    }
}