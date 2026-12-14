# CSharp-Unity-Architectures

This repository contains modular architectural patterns for managing game item data and configurations using C#. The systems are split into two symmetric design philosophies to demonstrate the differences between editor-driven composition and memory-efficient pure C# memory allocation.

## Repository Structure

### 1. Assets-ScriptableObjects (Editor & Interaction Architecture)
* **Core Contract:** `IActivatable` (Interface). Forces any interactive item to declare an administrative `AbilityType` Enum signature and implement a universal `Activate(GameObject user)` method.
* **Base Concept:** `MagicalWeapon` (Inherits from `ScriptableObject` and implements `IActivatable`). Features a built-in `CooldownRoutine()` that delegates coroutine clock cycles to the user's MonoBehaviour context.
* **Weapon Archetypes (Child Scripts):** `Wand`, `Staff`, and `Ring`. Each class overrides the activation pathway to dictate distinct spatial behavior patterns (e.g., Wands calculate forward positions, Staffs target ground points).
* **Strategy Pattern Link:** Weapons decouple magic elements by holding a reference to an `ElementalEffect` asset. This allows a designer to swap payloads (e.g., `FireEffect`, `HealEffect`) directly via the Unity inspector without modifying scripts.

### 2. Assets-PureData (Procedural & RAM-Only Architecture)
* **Base Concept:** `WeaponStats` (Pure C# abstract class). Completely independent from Unity libraries, optimized for high-performance instantiation via native parameters constructors.
* **Weapon Archetypes (Child Scripts):** `WandStats`, `StaffStats`, and `RingStats`. These classes extend the father data layout using the `: base()` constructor chain syntax to inject flat immutable attributes (such as critical chances, durability costs, or area radius parameters) into memory.
* **Decoupled Modifier Link:** Uses `ElementalModifier` (an independent pure C# structure) to carry element tags and flat bonuses in memory, ready to be mathematically merged into raw item values during procedural generation loops.

## Architectural Concepts Demonstrated
* **Symmetric Data Design:** Solving identical gameplay design requirements (Weapons + Magic Effects) using two distinct software methodologies based on project scale and tools needs.
* **Polymorphism via Interfaces:** Utilizing contract-driven execution layers (`IActivatable`) so the character systems can activate items uniformly without tracking specific underlying type registries.
* **Code Redundancy Prevention:** Consolidating shared behavioral structures (like the cooldown clock algorithm) at the abstract parent level to eliminate duplicated routines across child systems.
