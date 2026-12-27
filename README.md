# 2D Action Platformer

A 2D action platformer made in Unity for my 2D game engine module at Nanyang Polytechnic (Jul – Aug 2026). You fight through two levels of enemies and then a boss, using combo attacks, motion inputs and items.

<!-- Add a screenshot or GIF of gameplay here, e.g. ![Gameplay](Docs/gameplay.gif) -->

## Features

- **Pluggable state machine for AI.** Enemy behaviour is built from reusable ScriptableObject parts: states, actions (patrol, chase, fly to point, ranged attack), decisions (player in range, health check, wall or edge ahead) and transitions. New enemies are made by combining parts in the editor, without new code.
- **A\* pathfinding.** Flying and chasing enemies find their way to the player with the A* Pathfinding Project.
- **Boss fight.** The boss has its own state machine with melee strikes, bomb throws, teleports and a sing attack.
- **Combat system.** Attacks are data assets with hitbox timing driven by animation events. They support combo chains, cancels, buffered inputs and fighting-game-style motion inputs (for example ↓ → + Attack), read from a short input history.
- **Projectiles and bombs**, with explosions and fire effects.
- **Inventory and hotbar.** Items you pick up go into an inventory. Consumables heal, raise max HP, or boost speed or jump height.
- **Player movement**: ground and air control, jumping, dashing and air dashing, and hit stun.
- **Health and UI**: health bars, a combo meter, a death screen and a win screen. Health carries over between levels.

## Controls

| Action | Keyboard and mouse |
| --- | --- |
| Move | WASD or arrow keys |
| Jump | Space |
| Attack | Left mouse button or Enter |
| Dash | Left Shift |
| Interact | E |
| Open inventory | I |
| Use hotbar items | 1, 2, 3 |

Gamepads are also supported through Unity's Input System.

## Running the project

1. Install **Unity 6000.3.13f1** (Unity 6) through Unity Hub.
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/Level1.unity` and press Play.

The build order is Level1 → Level2 → WinScreen.

## Project structure

| Folder | Contents |
| --- | --- |
| `Assets/Scripts` | Player, combat, health, projectiles and scene persistence |
| `Assets/Scripts/FSM` | State machine framework and its actions and decisions |
| `Assets/Scripts/FSM/Boss` | Boss controller |
| `Assets/Scripts/FSM/Inventory` | Inventory, hotbar and item effects |
| `Assets/Scenes` | Game levels and the win screen |

## Built with

- Unity 6, Universal Render Pipeline (2D), Input System, Cinemachine and 2D Tilemap
- C#
- Aseprite (sprites and animations)

## Third-party assets

- [A* Pathfinding Project](https://arongranberg.com/astar/) by Aron Granberg
- Pixel Tiles pack, Woods Tileset and Background (karsiori) and Elemental Potions, from the Unity Asset Store

These assets belong to their creators and are used under their licences.
