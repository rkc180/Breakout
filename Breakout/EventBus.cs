namespace Breakout;

using System;
using System.Collections.Generic;
using System.IO;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.Physics;
using DIKUArcade.Timers;

public static class EventBus {
    private static GameEventBus? eventBus;

    public static GameEventBus GetBus() {
        return EventBus.eventBus ?? (EventBus.eventBus = new GameEventBus());
    }
}