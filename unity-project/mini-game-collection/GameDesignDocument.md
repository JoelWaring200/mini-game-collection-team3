# Builders Labyrinth

## Overview

Builders Labyrinth is a competitive two player arcade game where both players race to gather and deposit construction blocks throughout a maze. Players begin in separate starting rooms and must navigate the maze to locate scoring stations.

The goal is to earn more points than the opposing player before the round timer expires.

This document outlines our current design vision and planned implementation for the project.

---

# Objective Statement

The primary goal of Builders Labyrinth is to create a fast-paced competitive experience focused on navigation, resource management, and route planning.

Our intention is for players to experience:

- Competitive pressure from the opposing player
- Satisfaction when successfully delivering blocks
- Urgency due to the time limit
- Reward for discovering efficient maze routes

The game is designed as a short arcade experience that can be completed within like 30–60 seconds.

---

# Design Rationale

Our design focuses on creating meaningful competition through simple mechanics. Arcade games should be easy to understand while still being engaging enough to encourage replayability.

Separating players into different starting rooms prevents immediate confrontation and encourages exploration before direct competition develops.

The block delivery mechanic creates a clear gameplay loop while rewarding navigation skills and quick decision-making.

This design supports our project goals because it:

- Uses simple controls
- Functions entirely in 2D
- Supports two simultaneous players
- Fits within the required playtime
- Encourages player interaction and competition

---

# Core Gameplay Loop

1. Players spawn in separate starting rooms.
2. Players navigate through the maze.
3. Players collect blocks.
4. Players locate scoring stations.
5. Players deposit collected blocks.
6. Points are awarded.
7. The match timer expires.
8. The player with the highest score wins.

---

# Controls

## Disclaimer

The controls listed below are placeholders intended for prototyping and testing purposes only. Final controls may change during development based on playtesting results and implementation requirements.

## Player 1

| Action | Input |
|----------|----------|
| Move | WASD |
| Place Block | E |
| Secondary Action | Left Shift |

## Player 2

| Action | Input |
|----------|----------|
| Move | Arrow Keys |
| Place Block | Right Control |
| Secondary Action | Right Shift |

---

# My Contributions

As the team's Secondary Programmer and Documentation Lead, my responsibilities include:

- Creating and maintaining project documentation
- Recording design decisions
- Documenting gameplay systems
- Supporting implementation planning
- Assisting with technical testing and debugging
- Maintaining development logs

---

# Game Rules

- Each deposited block awards 1 point.
- A block may only be scored once.
- Players cannot score blocks already claimed by another player.
- The player with the highest score at the end of the timer wins.
- Equal scores result in a draw.

---

# Scoring System

| Event | Points |
|---------|---------|
| Deposit Block | +1 |
| Highest Score | Victory |
| Equal Scores | Draw |

---

# Technical Design Notes

## Maze System

The maze will be constructed using static walls and collision detection.

### Requirements

- Prevent movement through walls
- Provide multiple navigation routes
- Support separate spawn locations

## Block System

Blocks will function as collectible gameplay objects.

### Features

- Pickup detection
- Carry state
- Deposit functionality
- Point assignment

## Score Manager

Tracks:

- Player 1 score
- Player 2 score
- Match timer
- Winner determination

---

# Playtesting Goals

Throughout development, our team will evaluate:

1. Whether players understand the objective immediately.
2. Whether maze layouts are easy to navigate.
3. Whether block collection feels rewarding.
4. Whether match duration feels appropriate.
5. Whether gameplay remains competitive and engaging.

---

# Risks and Mitigation

| Risk | Solution |
|----------|----------|
| Maze is difficult to understand | Simplify layout |
| Players cannot locate scoring stations | Improve visibility |
| Frequent ties occur | Increase scoring opportunities |
| One route becomes dominant | Add alternate paths |

---

# Art Direction

Our visual direction prioritizes gameplay readability over graphical complexity.

### Goals

- Clear player visibility
- Easily recognizable blocks
- Distinct scoring locations
- High contrast level design

The focus is on creating a prototype that communicates gameplay clearly and effectively.

---

# Future Improvements

Potential future additions include:

- Moving obstacles
- Temporary power-ups
- Expanded maze variations
- Bonus scoring zones
- Additional game modes

These features could increase replayability while preserving the core gameplay loop.

---

# Resources

## Development Tools

- Unity Engine
- Visual Studio
- GitHub

## Reference Material

- Unity Documentation
- GitHub Documentation
- C# Documentation

## Project Assets

- Mini-Game Collection Repository
- Unity built-in components and features