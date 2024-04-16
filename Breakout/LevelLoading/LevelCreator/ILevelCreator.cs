namespace Breakout.LevelLoading.LevelCreator;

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

interface ILevelCreator {
    EntityContainer<Entity> CreateLevel(LevelData obj);
}