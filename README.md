# Cozy Forest Forager

A 3D collecting game made in Unity (C#) using private fields, protected properties, and a custom C# data class.

How to Play
- Move: Use WASD or Arrow Keys to move the player.
- Obstacles: Touching an obstacle takes away 25 energy.
- Berries:Collecting a berry gives back 25 energy and disappears.
- Game Over: If energy hits 0, the player stops moving.

Scripts
- PlayerController.cs – Moves the player and keeps Energy between 0 and 100 using a property guard and an IsExhausted check.
- HazardObstacle.cs – Lowers the player's energy when touched.
- BerryPickup.cs – Creates a ForageItem with new and restores the player's energy when collected.
- ForageItem.cs – A normal C# class (not a MonoBehaviour) that holds the berry's name and energy value using private fields, properties, and a constructor.
