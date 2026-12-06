using UnityEngine;
using UnityEngine.InputSystem; // Uses Unity 6's default Input System

public class ZombieHordeController : MonoBehaviour
{
    [Header("Horde Waypoints")]
    public Transform leftTarget;
    public Transform centerTarget;
    public Transform rightTarget;

    [Header("Spread Settings")]
    public float groupSpreadRadius = 2.0f; // Prevents zombies from stacking on one exact pixel

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            SendHordeLeft();
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            SendHordeCenter();
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            SendHordeRight();
        }
    }

    // Can be called by keyboard OR wired directly to UI Buttons (On Click)
    public void SendHordeLeft()
    {
        CommandAllZombies(leftTarget);
    }

    public void SendHordeCenter()
    {
        CommandAllZombies(centerTarget);
    }

    public void SendHordeRight()
    {
        CommandAllZombies(rightTarget);
    }

    private void CommandAllZombies(Transform targetPoint)
    {
        if (targetPoint == null) return;

        ZombieUnit[] allZombies = FindObjectsByType<ZombieUnit>(FindObjectsSortMode.None);

        foreach (ZombieUnit zombie in allZombies)
        {
            // Add a small random offset so the horde fans out naturally across the doorway/window
            Vector2 randomCircle = Random.insideUnitCircle * groupSpreadRadius;
            Vector3 destination = targetPoint.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

            zombie.CommandMoveTo(destination);
        }
    }
}
