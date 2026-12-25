# Fruit Rush

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1

## The game

Fruit Rush is a small top-down 3D farm game made only with basic shapes. You move a little farmer with **W A S D**. Pick apples and oranges from the trees and grapes from the vines. The basket holds 6 fruits, so carry them to the market stall (the pink mat): there you get points and energy for every fruit. The energy goes down every second, rocks take energy and mushrooms take half of it. Press **SPACE** to use the magnet: it works on everything near you – the fruits, but also the rocks and the mushrooms! Deliver all 12 fruits before the energy is 0 to win.

## How to play

Open `Assets/Scenes/Game.unity` and press **Play**. Move with **W A S D**, use the magnet with **SPACE**.

## OOP map

| # | Checklist item | File / class | Concept from class |
|---|---|---|---|
| 1 | All fields private, protected or `[SerializeField] private` | every script in `Assets/Scripts` | encapsulation |
| 1 | Protected field | `FieldItem.cs` → `energyAmount` (the child classes use it) | protected |
| 1 | Property with a guard (1) | `PlayerController.cs` → `Energy`: never below 0, never above `maxEnergy` | property, guard in the setter |
| 1 | Property with a guard (2) | `PlayerController.cs` → `Score`: never below 0 | property, guard in the setter |
| 1 | Calculated property | `PlayerController.cs` → `HasEnergy` (get only) | calculated / read-only property |
| 2 | Normal C# class with a constructor with parameters | `Collectible.cs` → `Collectible(string name, int points)`, created with `new` in `FruitPickup.Start()`; `FruitBasket.cs` → `FruitBasket(int capacity)`, created with `new` in `PlayerController.Start()` | class, object, constructor, `this` |
| 3 | Base class | `FieldItem.cs` → `FieldItem`: the touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here | inheritance, base class |
| 3 | 4 child classes | `FruitPickup.cs` → `FruitPickup`, `Obstacle.cs` → `Obstacle`, `Mushroom.cs` → `Mushroom`, `DeliveryPoint.cs` → `DeliveryPoint` | inheritance, child class |
| 4 | Virtual / override method | `FieldItem.Apply()` is `virtual`; every child `override`s it and calls `base.Apply()` | polymorphism, virtual, override, base |
| 4 | Called through an array of the base type | `Magnet.cs` → `FieldItem[] items`; `foreach` calls `item.Apply(player)` on every item near the farmer | polymorphism through an array |
| 5 | Abstract base class with an abstract method | `FieldItem` is `abstract`; `public abstract string GetDescription()` must be written in every child | abstract class, abstract method |
| 5 | Interface used in at least 2 classes | `IDescribable.cs` → used by `Collectible`, `FruitBasket` and `FieldItem` (so also by its children) | interface |
| 6 | At least 6 classes, no class does everything | 11 classes + 1 interface: `PlayerController` (movement, energy, score), `WalkAnimation` (legs and arms), `FruitBasket` (the carried fruits), `GameUI` (text on the screen), `Magnet` (the magnet), `FieldItem`, `FruitPickup`, `Obstacle`, `Mushroom`, `DeliveryPoint`, `Collectible` | one job for each class |
