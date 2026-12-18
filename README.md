# Fruit Rush

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1

Fruit Rush is a small top-down 3D collecting game made only with basic shapes. You move a little farmer with W A S D, but the farmer's energy goes down every second and the rocks take a big part of it. Collect apples, oranges and grapes to get energy and points – when the energy is 0, the game is over.

## Roles

- **main character** = `PlayerController` – the farmer that the player moves with W A S D
- **protected value** = `Energy` – a property with a guard (never below 0, never above the max energy) + `HasEnergy` (calculated, get only)
- **decreases it** = `Obstacle` (the rocks) and time (energy goes down every second)
- **increases it** = `FruitPickup` (apples, oranges and grapes)
- **data class** = `Collectible(name, points)` – a normal C# class, every fruit creates one with `new` in `FruitPickup.Start()`

## Step 2 – Inheritance

- **base class** = `FieldItem : MonoBehaviour` – everything the farmer can touch. The touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written only here, one time.
- **virtual method** = `protected virtual void Apply(PlayerController player)` – writes a log; the child classes override it
- **child class 1** = `FruitPickup : FieldItem` – overrides `Apply`: more energy + points
- **child class 2** = `Obstacle : FieldItem` – overrides `Apply`: less energy
- **protected** = `energyAmount` in `FieldItem`, because both child classes use it
- **base.Apply()** = both child classes call it first, then add their own effect

## How to play

Open `Assets/Scenes/Game.unity` and press **Play**. Move with **W A S D**.
