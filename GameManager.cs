using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieCommander : MonoBehaviour
{
    public LayerMask groundAndBarricadeLayer;
    public LayerMask zombieLayer;
    private List<NavMeshAgent> selectedZombies = new List<NavMeshAgent>();
    private Vector2 dragStartPos;
    private bool isDragging = false;

    void Update()
    {
        // Start drag selection
        if (Input.GetMouseButtonDown(0))
        {
            dragStartPos = Input.mousePosition;
            isDragging = true;
        }

        // Finish drag selection
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            SelectZombiesInBox(dragStartPos, Input.mousePosition);
        }

        // Right-click to send selected zombies to a position or barricade
        if (Input.GetMouseButtonDown(1) && selectedZombies.Count > 0)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundAndBarricadeLayer))
            {
                Barricade targetBarricade = hit.collider.GetComponentInParent<Barricade>();

                foreach (NavMeshAgent zombie in selectedZombies)
                {
                    if (zombie == null) continue;
                    // Spread out slightly so they don't stack on a single point
                    Vector3 offset = new Vector3(Random.Range(-1.5f, 1.5f), 0, Random.Range(-1.5f, 1.5f));
                    zombie.SetDestination(hit.point + offset);

                    // Tell your ZombieUnit script which barricade to attack if clicked
                    zombie.SendMessage("SetTargetBarricade", targetBarricade, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }

    void SelectZombiesInBox(Vector2 start, Vector2 end)
    {
        selectedZombies.Clear();
        Rect selectionRect = new Rect(
            Mathf.Min(start.x, end.x),
            Mathf.Min(start.y, end.y),
            Mathf.Abs(start.x - end.x),
            Mathf.Abs(start.y - end.y)
        );

        // If it was just a quick click without dragging, make a small click box
        if (selectionRect.width < 10f && selectionRect.height < 10f)
        {
            selectionRect = new Rect(start.x - 15f, start.y - 15f, 30f, 30f);
        }

        NavMeshAgent[] allAgents = FindObjectsByType<NavMeshAgent>(FindObjectsSortMode.None);
        foreach (NavMeshAgent agent in allAgents)
        {
            if (((1 << agent.gameObject.layer) & zombieLayer) == 0) continue;

            Vector3 screenPos = Camera.main.WorldToScreenPoint(agent.transform.position);
            if (screenPos.z > 0 && selectionRect.Contains(screenPos))
            {
                selectedZombies.Add(agent);
            }
        }
    }

    // Draws a simple selection box on screen while dragging
    void OnGUI()
    {
        if (isDragging)
        {
            Rect rect = new Rect(
                Mathf.Min(dragStartPos.x, Input.mousePosition.x),
                Screen.height - Mathf.Max(dragStartPos.y, Input.mousePosition.y),
                Mathf.Abs(dragStartPos.x - Input.mousePosition.x),
                Mathf.Abs(dragStartPos.y - Input.mousePosition.y)
            );
            GUI.Box(rect, "");
        }
    }
}
