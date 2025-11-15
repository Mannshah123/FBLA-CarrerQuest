using UnityEngine;
using UnityEngine.Tilemaps;
public class MouseController : MonoBehaviour
{
     public Grid grid;
    public Tilemap collisionTilemap; // Optional
    
    private Vector3Int currentCell;
    
    void Start()
    {
        Cursor.visible = false;
        if (grid != null)
        {
            // Snap to grid on start
            currentCell = grid.WorldToCell(transform.position);
            transform.position = grid.GetCellCenterWorld(currentCell);
        }
    }
    
    void Update()
    {
        HandleMouseMovement();
    }
    
    void HandleMouseMovement()
    {
        // Get mouse position in world space
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;
        
        // Convert mouse position to grid cell
        Vector3Int mouseCell = grid.WorldToCell(mouseWorldPos);
        
        // If mouse moved to a different cell, instantly snap to it
        if (mouseCell != currentCell)
        {
            // Optional: Check for walls
            if (collisionTilemap == null || !collisionTilemap.HasTile(mouseCell))
            {
                currentCell = mouseCell;
                transform.position = grid.GetCellCenterWorld(currentCell);
            }
        }
    }  
}
