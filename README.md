# Breakout

A brick-breaking arcade game developed in C# using DIKUArcade, featuring timed levels, power-ups, hazards, and an event-driven game architecture.

## Overview

Breakout is a group exam project developed for the Software Development course at the Department of Computer Science, University of Copenhagen (DIKU).

The player controls a paddle to keep the ball in play and destroy all breakable blocks before the level timer expires. The game features four levels with different layouts and block types. Power-ups and hazards introduce additional gameplay mechanics by affecting the paddle, balls, remaining lives, and level timer.

The implementation uses object-oriented programming, a state machine, factory-based object creation, and event-driven communication to separate gameplay logic, entity behavior, and state transitions.

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Usage](#usage)
- [Implementation](#implementation)
- [Testing](#testing)
- [Results & Performance](#results--performance)

## Features

- **Level Progression** – Four timed levels with unique layouts loaded from text-based level definitions.
- **Block Variety** – Standard, hardened, unbreakable, power-up, and hazard blocks.
- **Power-Ups** – Paddle enlargement, increased movement speed, extra lives, additional time, and multiple balls.
- **Hazards** – Reduced paddle speed, loss of lives, and reduced remaining time.
- **Collision Detection** – Ball, paddle, and block interactions with dynamic bounce angles.
- **State Management** – State machine handling menus, gameplay, pausing, and win/loss screens.
- **Event-Driven Architecture** – Event bus facilitating communication between game components.
- **Level Loading** – Dynamic construction of levels using text-file parsing and factory patterns.
- **Automated Testing** – Unit and integration tests using NUnit.
- **Code Coverage** – Automated HTML coverage reporting using Coverlet and ReportGenerator.

## Tech Stack

| Category | Technologies |
| --- | --- |
| Language | C# |
| Framework | .NET 6 |
| Game Framework | DIKUArcade |
| Level Definitions | Plain text files |
| Testing | NUnit, Microsoft.NET.Test.Sdk |
| Code Coverage | Coverlet, ReportGenerator |
| Coverage Format | Cobertura (XML) |
| Automation | Bash (automated coverage reporting) |
| Version Control | Git, Git submodules |

## Architecture

The game is organized around a state machine and an event bus. The `Game` class delegates keyboard input, updates, and rendering to the active state. During gameplay, `GameRunning` coordinates the level manager and logic handler, which manage entity updates, collision detection, pickup effects, and game progression.

The event bus facilitates communication between components and handles game state transitions without requiring direct dependencies between the event producers and consumers.

```mermaid
flowchart TD
    A[DIKUArcade game loop] --> B[Game]
    B --> C[State machine]
    C --> D[GameRunning]
    D --> E[LogicHandler]
    E --> F[CollisionHandler]
    F --> G[EffectHandler]
    D --> H[LevelManager]
    H --> I[LevelLoader]
    J[Level text files] --> I
    E -->|Advance level| H
    E -->|Game over event| K[Event bus]
    H -->|Game won event| K
    K --> C
```

## Project Structure

```text
Breakout/
├── Breakout/                         # Game project
│   ├── Assets/                       # Game resources
│   │   ├── Images/                   # Sprites and backgrounds
│   │   └── Levels/                   # Text-based level definitions
│   ├── Balls/                        # Ball movement and bounce behavior
│   ├── Blocks/                       # Block types and factory
│   ├── GameLogic/                    # Game updates, collisions, and effects
│   ├── Level/                        # Level loading, parsing, and progression
│   ├── SpecialEffects/               # Power-ups, hazards, and their factories
│   ├── StateMachine/                 # Menus, gameplay, and state transitions
│   ├── EventBus.cs                   # Shared game event bus
│   ├── Game.cs                       # Input, update, and render dispatch
│   ├── Player.cs                     # Paddle movement and lives
│   └── Program.cs                    # Application entry point
├── BreakoutTests/                    # Automated tests
│   ├── BreakoutUnitTests/             # Unit tests
│   └── BreakoutIntegrationTests/      # Integration tests
├── DIKUArcade/                       # Game framework submodule
├── DIKUGames.sln                     # .NET solution
├── GenerateCoverage.sh               # HTML coverage report script
├── runsettings.xml                   # Coverlet configuration
└── README.md                         # Project documentation
```

## Getting Started

### Prerequisites

- Git and GitHub SSH access for the DIKUArcade submodule.
- .NET 6 SDK.
- Bash (only required for generating code coverage reports).

### Installation

#### 1. Clone the Repository

Clone the repository together with the DIKUArcade submodule:

```bash
git clone --recurse-submodules git@github.com:rkc180/Breakout.git
cd Breakout
```

If you have already cloned the repository without its submodule, initialize it using:

```bash
git submodule update --init --recursive
```

#### 2. Install Dependencies

Restore the .NET dependencies from the project root:

```bash
dotnet restore DIKUGames.sln
```

#### 3. Install Code Coverage Tools (Optional)

To generate HTML code coverage reports, install ReportGenerator as a global .NET tool:

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
```

Verify that ReportGenerator is installed and available on your `PATH`:

```bash
reportgenerator --help
```

ReportGenerator is only required for generating HTML code coverage reports, not for running the game or executing the tests.

## Usage

### Running the Game

From the project root, run:

```bash
dotnet run --project Breakout
```

Select **New Game** from the main menu to start playing.

### Controls

| Key | Action |
| --- | --- |
| Left / Right arrow keys | Move the paddle |
| Up / Down arrow keys | Navigate menus |
| Enter | Confirm the selected menu option |
| Esc | Pause the game |

Select **Continue** from the pause menu to resume gameplay.

### Gameplay

The player starts with three lives. The objective is to destroy all breakable blocks before the timer expires. A life is lost when the last active ball falls below the playfield. Power-ups and hazards are activated by catching falling pickups with the paddle.

Clearing all breakable blocks advances the player to the next level. The game is won by completing all four levels and lost if the player runs out of lives or time.

## Implementation

### Game State Management

A state machine manages menus, active gameplay, and transitions between game states. The active state handles its own input, update, and rendering behavior. The event bus communicates player actions and game state changes between components.

### Level Loading

Levels are defined in text files containing a map, metadata, and a legend that maps block symbols to image files. The level loader parses these definitions and uses a block factory to instantiate the corresponding block types. The level manager handles progression through consecutively numbered level files.

### Collision and Pickup Handling

The collision handler detects interactions between balls, blocks, and the paddle. The ball's bounce angle depends on the position of its impact on the paddle.

Destroying a power-up or hazard block releases a falling pickup. The effect handler applies the corresponding effect when the pickup is collected by the paddle.

### Level Progression

The logic handler checks the remaining breakable blocks, active balls, lives, and level timer to determine whether gameplay should continue, advance to the next level, or transition to a win or loss state. The level manager coordinates the transition between levels.

## Testing

The project includes NUnit unit and integration test suites to verify individual components and their interactions.

### Running Tests

From the project root, execute:

```bash
dotnet test DIKUGames.sln
```

| Test suite | Scope |
| --- | --- |
| Unit tests | Ball and paddle behavior, block types, level validation, and state transitions |
| Integration tests | Level loading and progression, collisions, and pickup effects |

### Code Coverage

With ReportGenerator available on your `PATH`, run the coverage script from the project root:

```bash
./GenerateCoverage.sh
```

The script replaces previous test results and generates an HTML report at `Report/index.html`. The report includes line and branch coverage for the game code, excluding the external DIKUArcade framework.

## Results & Performance

### Test Coverage

All automated unit and integration tests passed successfully. Code coverage was measured using Coverlet and ReportGenerator.

| Scope | Statement Coverage | Multiple Condition Coverage |
| --- | ---: | ---: |
| Entire game implementation | 74% | 72% |
| Excluding game states and rendering methods | **100%** | **99%** |

Keyboard input handling and rendering were primarily validated through manual playtesting, as these components were not easily testable through automated tests.

### Key Findings

- **Functional Requirements** – All specified game requirements were successfully implemented.
- **Software Quality** – All automated tests passed, supported by black-box testing, white-box testing, bottom-up integration testing, and manual playtesting.
- **Maintainability** – Responsibilities were separated into dedicated classes, with an emphasis on the Single Responsibility Principle.
- **Extensibility** – Interfaces, inheritance, polymorphism, and factory patterns were used to facilitate the introduction of new features without substantial changes to existing code.
- **Loose Coupling** – Event-driven communication and abstraction-based dependencies reduced coupling between game components, although some components remained dependent on the shared event bus.

The result is a fully functional, modular, and extensible implementation of Breakout, with comprehensive testing of its core game logic.
