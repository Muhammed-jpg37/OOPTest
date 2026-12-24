# OOPTest

A small 2D platformer (Unity 6000.6.12f1). Jump over the traps and the gap, dash to move faster, fight the enemies with your sword, and reach the finish.

| Object | Look | What it does |
|---|---|---|
| First aid kit | Green circle | Heals 25. Stays in the level if your health is full. |
| Damage trap | Red circle | Deals 20 damage. |
| Enemy | Purple circle | Has 20 health: 2 hits with the Starter Sword, 1 hit with the Iron Sword. If it touches you it attacks with 30 and your weapon blocks part of it: you take 20 with the Starter Sword, 10 with the Iron Sword. |
| Iron Sword | Yellow square | Replaces your weapon (damage 20 instead of 10). |
| Finish | Light blue gate | You win. |

**Controls:** A / D to walk, Space to jump, J or left click to attack, K or Shift to dash.

**Rules:** You start with 100 health. You lose if your health reaches 0 or you fall into the gap. The level restarts 2 seconds after you win or lose. Your health and active weapon are shown on the screen.

## OOP Map

All scripts are in `Assets/Scripts/`, prefabs are in `Assets/Prefabs/`.

| # | Checklist item | File → class | Concept from class |
|---|---|---|---|
| 1 | All fields are private, protected or `[SerializeField] private` | All scripts, for example `PlayerController.cs` → `PlayerController`, `Weapon.cs` → `Weapon`, `Interactable.cs` → `Interactable` (`protected int amount`) | Encapsulation, access modifiers |
| 1 | Properties with a guard in the setter | `PlayerController.cs` → `PlayerController.Health` (stays between minimum and maximum), `PlayerController.EquippedWeapon` (ignores `null`); `Interactable.cs` → `Interactable.Amount` and `Enemy.cs` → `Enemy.Health` (never negative) | Properties, data validation |
| 2 | Normal C# class with a constructor with parameters, used in the game | `Weapon.cs` → `Weapon`, created with `new Weapon(name, damage)` in `PlayerController` and `WeaponPickup`; `PlayerAttack` and `Enemy` use its damage | Classes, objects, constructors |
| 3 | 1 base class and at least 3 child classes | Base: `Interactable.cs` → `Interactable`. Children: `HealthPickup`, `DamageHazard`, `Enemy`, `WeaponPickup`, `Finish` | Inheritance |
| 4 | virtual / override method called through an array of the base type | `Level.cs` → `Level.Start()` calls `Describe()` on every item of an `Interactable[]`; `Describe()` is `virtual` in `Interactable` and all 5 children `override` it | Polymorphism, `virtual`, `override`, `base` |
| 5 | Abstract base class with an abstract method | `Interactable.cs` → `Interactable.Apply()`, written differently in all 5 children | Abstraction |
| 5 | Interface used in at least 2 classes | `IDamageable.cs` → `IDamageable`, implemented by `PlayerController` and `Enemy`; `PlayerAttack` damages everything it hits through it. `IDescribable.cs` → `IDescribable`, implemented by `Interactable` and `Weapon` | Interfaces |
| 6 | At least 6 own classes, none does everything | `PlayerController` (movement, dash, health), `PlayerAttack` (sword attack), `Weapon` (weapon data), `Interactable` (touch logic), `HealthPickup` (heal), `DamageHazard` (damage), `Enemy` (enemy health and attack), `WeaponPickup` (new weapon), `Finish` (win), `Level` (win, lose, restart), `Hud` (screen texts) | Single responsibility |

`protected` is also used for `CanApply()` and `Apply()`, so only the base class and its children can reach them.
