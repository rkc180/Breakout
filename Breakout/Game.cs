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

public class Game : DIKUGame {
    

    public Game(WindowArgs windowArgs) : base(windowArgs) {
        this.window.SetKeyEventHandler(KeyHandler);
    }

    public override void Render() {
        
    }

    public override void Update() {
        
    }

    private void KeyHandler(KeyboardAction action, KeyboardKey key) {
        switch (key) {
            
        }
    }
}