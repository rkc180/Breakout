namespace Breakout;

using DIKUArcade.Events;

public static class EventBus {
    private static GameEventBus? eventBus;

    public static GameEventBus GetBus() {
        return EventBus.eventBus ??= new GameEventBus();
    }
}