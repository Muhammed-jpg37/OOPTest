# OOPTest

A small 2D Unity game (Unity 6000.6.12f1). Walk along the level and touch the objects.

| Object | Color | What it does |
|---|---|---|
| First aid kit | Green circle | Heals 25. Stays in the level if your health is full. |
| Damage trap | Red circle | Deals 20 damage. |
| Enemy | Purple circle | Attacks with 30. Your Starter Sword (10) blocks part of it, so you take 20. |

**Controls:** A / D to walk. Health starts at 100. Messages appear in the Console.

## OOP Map

All scripts are in `Assets/Scripts/`, prefabs are in `Assets/Prefabs/`.

| # | Checklist item | File → class | Concept from class |
|---|---|---|---|
| 1 | All fields are private, protected or `[SerializeField] private` | `PlayerController.cs` → `PlayerController`, `Weapon.cs` → `Weapon`, `Interactable.cs` → `Interactable` (`protected int amount`) | Encapsulation, access modifiers |
| 1 | Property with a guarded setter #1 | `PlayerController.cs` → `PlayerController.Health` (clamped between minimum and maximum) | Properties, data validation |
| 1 | Property with a guarded setter #2 | `Interactable.cs` → `Interactable.Amount` (never negative) | Properties, data validation |
| 2 | Normal C# class with a parameterized constructor, used in the game | `Weapon.cs` → `Weapon`, created in `PlayerController.Start()`, its damage is used by `Enemy` | Classes, objects, constructors |
| 3 | 1 base class and 3 child classes | Base: `Interactable`. Children: `HealthPickup`, `DamageHazard`, `Enemy` | Inheritance |
| 4 | virtual / override called through an array of the base type | `Level.cs` → `Level.Start()` calls `Describe()` on an `Interactable[]`; `Interactable.Describe()` is `virtual`, all 3 children `override` it and use `base.Describe()` | Polymorphism, `virtual`, `override`, `base` |
| 5 | Abstract base class with an abstract method | `Interactable.cs` → `Interactable.Apply()`, implemented in all 3 children | Abstraction |
| 5 | Interface used in at least 2 classes | `IDescribable.cs` → `IDescribable`, implemented by `Interactable` and `Weapon` | Interfaces |
| 6 | At least 6 own classes, none does everything | `PlayerController` (movement, health), `Weapon` (weapon data), `Interactable` (touch logic), `HealthPickup` (heal), `DamageHazard` (damage), `Enemy` (attack), `Level` (lists the level objects) | Single responsibility |

`protected` is also used for `CanApply()` and `Apply()`, so only the base class and its children can reach them.
