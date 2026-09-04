### C# - Unity - Architectures

This repository is part of my programming portfolio and is intended to demonstrate my understanding of C# and object-oriented programming in a game development context.

Rather than focusing on creating a complete game, the project focuses on the design and implementation of a small, reusable, and extensible system.

The magical weapon system provides a simple context for demonstrating how different OOP principles can be applied to a practical Unity project.

## Project Overview

The main purpose of this repository is to showcase my understanding and practical application of Object-Oriented Programming in C# within a Unity environment.

The project uses magical weapons as a simple but flexible example. The current implementation includes two types of magical weapons:

    - Wand
    - Ring

Both weapons share common characteristics through inheritance while also having their own specific properties and behavior.

The project is intentionally kept small and focused on programming architecture rather than gameplay, visual presentation, or complex mechanics.

## Two Different Implementations

One of the main purposes of this project is to compare two approaches to handling game data.

# 1.- Pure C# Data Classes

The first implementation uses standard C# classes that do not inherit from any Unity class.

These objects are completely independent from Unity's framework and can be instantiated directly through C# constructors.

A simplified example looks like:

MagicalWeapon wand = new MagicWand(...);
MagicalWeapon ring = new MagicRing(...);

Advantages
    - Independent from Unity.
    - Easy to instantiate through code.
    - Easy to test independently from the Unity engine.
    - Clear separation between game data and Unity-specific systems.
    - Useful when data needs to exist only at runtime.

This approach demonstrates that the underlying object-oriented design does not need to depend on MonoBehaviour or other Unity classes.

# 2.- ScriptableObject Implementation

The second implementation uses Unity's ScriptableObject system.

Instead of creating every weapon exclusively through constructors at runtime, weapon data can be stored as assets inside the Unity project.

This allows different weapons to be created and configured directly through the Unity Inspector.

Conceptually:

MagicWeaponSO
|__ MagicWandSO
|__ MagicRingSO

Each ScriptableObject asset represents a specific weapon configuration.

Advantages
    - Data can be edited directly in the Unity Inspector.
    - Weapon configurations can be reused by different GameObjects.
    - Data is stored as project assets rather than being recreated every time.
    - Designers can modify weapon properties without changing the code.
    - Useful for configuration-heavy game systems.

The ScriptableObject implementation therefore demonstrates how the same object-oriented concepts can be adapted to Unity's data-oriented workflow.

## Which one is better?

The goal is not to determine that one implementation is universally better than the other.
Instead, the project demonstrates that the appropriate solution depends on the requirements of the system.

Using both implementations also demonstrates my understanding of the distinction between game data and Unity-specific data assets.