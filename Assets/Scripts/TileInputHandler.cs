using UnityEngine;
using UnityEngine.InputSystem;

public class TileInputHandler : MonoBehaviour
{
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
{
    if (!GameManager.Instance.isGameStarted)
        return;

    // MULTI TOUCH (safe)
    if (Touchscreen.current != null)
    {
        foreach (var touch in Touchscreen.current.touches)
        {
            if (!touch.press.isPressed) continue;

            Vector2 pos = touch.position.ReadValue();
            HandleTap(pos);
        }
    }

    // MOUSE (editor testing)
    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
    {
        HandleTap(Mouse.current.position.ReadValue());
    }
}


    void HandleTap(Vector2 screenPos)
    {
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        Vector2 world2D = new Vector2(worldPos.x, worldPos.y);

        RaycastHit2D hit = Physics2D.Raycast(world2D, Vector2.zero);

        if (hit.collider != null)
        {
            Tile tile = hit.collider.GetComponent<Tile>();
            if (tile != null)
            {
                tile.Hit();
            }
        }
    }
}
