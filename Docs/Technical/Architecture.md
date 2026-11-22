# OMNIA — Technical Architecture

## 1. Overview

OMNIA is being developed using Unreal Engine 5 and C++.

The architecture must support a large, persistent multiplayer simulation with interconnected gameplay systems.

The project should be modular, organised and designed to expand as development progresses.

## 2. Technology Stack

- **Unreal Engine 5:** Game engine.
- **C++:** Core gameplay programming.
- **Blueprints:** Visual gameplay scripting and asset configuration.
- **Visual Studio Code:** Code editor.
- **Git:** Version control.

Additional technologies may be introduced when the project requires them.

## 3. Core Architecture

The game will be divided into separate systems.

Each system should have a clear responsibility and communicate with other systems through well-defined interfaces.

### Core System

Responsible for the overall game foundation.

Responsibilities:

- Game initialization.
- Shared game functionality.
- Global configuration.
- System coordination.

### Player System

Responsible for player-related functionality.

Responsibilities:

- Player identity.
- Character control.
- Player state.
- Player interactions.
- Player progression.

### Character System

Responsible for player characters and NPCs.

Responsibilities:

- Character behaviour.
- Character attributes.
- Animations.
- Character customisation.
- NPC functionality.

### World System

Responsible for the game environment.

Responsibilities:

- World management.
- Locations.
- Environment interactions.
- World events.
- World state.

### Ninja System

Responsible for ninja-related gameplay.

Responsibilities:

- Ninja training.
- Ninja ranks.
- Spinjitzu.
- Ninja abilities.
- Special character roles.

### Economy System

Responsible for economic gameplay.

Responsibilities:

- In-game currency.
- Jobs.
- Businesses.
- Transactions.
- Goods and services.

### Multiplayer System

Responsible for multiplayer functionality.

Responsibilities:

- Network communication.
- Player connections.
- Shared gameplay state.
- Server authority.
- Multiplayer synchronisation.

### Persistence System

Responsible for saving and restoring important game information.

Responsibilities:

- Player data.
- World history.
- Character information.
- Progression.
- Persistent world state.

## 4. Unreal Engine Project Structure

The project will use Unreal Engine's standard structure.

```text
OMNIA/
│
├── Config/
├── Content/
├── Source/
│   └── OMNIA/
│       ├── Core/
│       ├── Characters/
│       ├── World/
│       ├── Ninja/
│       ├── Economy/
│       ├── Multiplayer/
│       └── Persistence/
│
├── Plugins/
├── Saved/
├── Intermediate/
└── OMNIA.uproject
```

Some folders are generated automatically by Unreal Engine.

Generated and temporary folders should not be treated as ordinary source files.

## 5. C++ Development

C++ will be used for the main gameplay architecture and important game systems.

The code should:

- Use clear class responsibilities.
- Avoid unnecessary dependencies.
- Follow Unreal Engine conventions.
- Separate headers and implementation files.
- Support testing and debugging.
- Be organised into appropriate modules.

Unreal Engine reflection features such as `UCLASS`, `USTRUCT`, `UPROPERTY` and `UFUNCTION` will be used where appropriate.

## 6. Multiplayer Architecture

Multiplayer functionality must be designed with server authority in mind.

The server should be responsible for validating important gameplay actions and maintaining authoritative shared state.

Clients should receive the information required to display and interact with the world.

The architecture should eventually support multiple independent worlds.

The exact networking and server infrastructure will be decided during development.

## 7. Persistence Architecture

OMNIA aims to preserve important information between sessions.

Potential persistent information includes:

- Player accounts and identities.
- Player progression.
- World history.
- Important NPC information.
- Economic information.
- World events.

Saving and loading must be designed carefully to protect data integrity.

## 8. Performance and Scalability

Performance is an important architectural requirement.

The project should consider:

- Memory usage.
- CPU and GPU performance.
- Network traffic.
- Asset loading.
- World streaming.
- NPC processing.
- Server resource usage.

Systems should be tested on realistic hardware rather than assuming every player has a high-end computer.

## 9. Security and Reliability

Important multiplayer operations must be validated by trusted server-side logic.

The architecture should account for:

- Invalid player actions.
- Network interruptions.
- Data consistency.
- Unauthorised changes.
- Server failures.
- Recovery from interrupted sessions.

## 10. Development Approach

Development will happen incrementally.

The initial focus will be on establishing a working Unreal Engine project and building a small playable environment.

Major systems will be introduced gradually, tested and improved before the project expands.

Architecture decisions may change as technical requirements become clearer.

---

**Our architecture should support the world we want to build, without making the first steps unnecessarily complicated.**
