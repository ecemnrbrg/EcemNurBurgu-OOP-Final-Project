# Fruit Rush

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1

## The game

Fruit Rush is a small top-down 3D farm game. The farm is made with basic shapes and the farmer is a 3D model made in Blender (`Assets/Models/Ciftci.fbx`). You move the farmer with **W A S D**. Pick apples and oranges from the trees and grapes from the vines. The basket holds 6 fruits, so carry them to the market stall (the pink mat): there you get points and energy for every fruit. The market always has an order (for example 3 oranges). The bar on the order card fills when you pick the right fruit; bring the fruits to the market to finish the order and get bonus points and energy. Picked fruits grow back after a few seconds.

The game has **3 levels**: finish 2 orders in level 1, 3 orders in level 2 and 4 orders in level 3. After level 1 and level 2 you choose **one upgrade**: faster boots, a bigger basket or more energy. After level 3 you see the **Coming soon** screen, because the next levels are not ready yet.

The energy goes down every second, faster and faster; rocks take energy and mushrooms take half of it. Press **SPACE** to use the magnet: it works on everything near you – the fruits, but also the rocks and the mushrooms! When the energy is 0, the game is over.

## How to play

Open `Assets/Scenes/Game.unity` and press **Play**. Click **Start**, move with **W A S D**, use the magnet with **SPACE**, open the menu with **ESC** or the pause button. When a level is done, click one of the three upgrade cards.

## OOP map

| # | Checklist item | File / class | Concept from class |
|---|---|---|---|
| 1 | All fields private, protected or `[SerializeField] private` | every script in `Assets/Scripts` | encapsulation |
| 1 | Protected field | `FieldItem.cs` → `energyAmount` (the child classes use it) | protected |
| 1 | Property with a guard (1) | `PlayerController.cs` → `Energy`: never below 0, never above `maxEnergy` | property, guard in the setter |
| 1 | Property with a guard (2) | `PlayerController.cs` → `Score`: never below 0 | property, guard in the setter |
| 1 | Calculated property | `PlayerController.cs` → `HasEnergy`, `LevelManager.cs` → `IsLevelDone` (get only) | calculated / read-only property |
| 1 | Property with a guard (3) | `Order.cs` → `Delivered`: never below 0, never above `amount` | property, guard in the setter |
| 2 | Normal C# class with a constructor with parameters | `Collectible.cs` → `Collectible(string name, int points)`, created with `new` in `FruitPickup.Start()`; `FruitBasket.cs` → `FruitBasket(int capacity)`, created with `new` in `PlayerController.Start()`; `Order.cs` → `Order(string fruitName, int amount)`, created with `new` in `DeliveryPoint.CreateOrder()` | class, object, constructor, `this` |
| 3 | Base class | `FieldItem.cs` → `FieldItem`: the touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here | inheritance, base class |
| 3 | 4 child classes | `FruitPickup.cs` → `FruitPickup`, `Obstacle.cs` → `Obstacle`, `Mushroom.cs` → `Mushroom`, `DeliveryPoint.cs` → `DeliveryPoint` | inheritance, child class |
| 4 | Virtual / override method | `FieldItem.Apply()` is `virtual`; every child `override`s it and calls `base.Apply()` | polymorphism, virtual, override, base |
| 4 | Called through an array of the base type | `Magnet.cs` → `FieldItem[] items`; `foreach` calls `item.Apply(player)` on every item near the farmer | polymorphism through an array |
| 5 | Abstract base class with an abstract method | `FieldItem` is `abstract`; `public abstract string GetDescription()` must be written in every child | abstract class, abstract method |
| 5 | Interface used in at least 2 classes | `IDescribable.cs` → used by `Collectible`, `FruitBasket`, `Order`, `LevelManager` and `FieldItem` (so also by its children) | interface |
| 6 | At least 6 classes, no class does everything | 15 classes + 1 interface: `PlayerController` (movement, energy, score, upgrades), `WalkAnimation` (legs and arms), `FruitBasket` (the carried fruits), `LevelManager` (which level it is and how many orders it needs), `GameUI` (energy bar, score, order card, basket bubble), `GameMenu` (opens and closes the screens), `PulseEffect` (small UI animation), `Order` (what the market wants), `Magnet` (the magnet), `FieldItem`, `FruitPickup`, `Obstacle`, `Mushroom`, `DeliveryPoint`, `Collectible` | one job for each class |

## AI usage

I used two AI tools in this project: **Claude** (by Anthropic) and **ChatGPT** (by OpenAI).

- **Farmer model:** the 3D farmer (`Assets/Models/Ciftci.fbx`) was made with ChatGPT.
- **Other visuals and assets:** all the other visuals and assets of the game were made by Claude (the font is listed in Credits).
- **Code:** the code was written together with Claude; I got help from it while making the scripts.

## Credits

- Font: Fredoka (SIL Open Font License, see `Assets/UI/Fredoka_OFL.txt`)
