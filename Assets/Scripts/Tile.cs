using UnityEngine;

public class Tile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float destroyY = -10f;

    [Header("Points")]
    public int pointValue = 100;

    private bool isHit = false;

    private void Update()
    {
        if (!GameManager.Instance.isGameStarted)
            return;

        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    // Called from input handler (new unity input system)
    public void Hit()
    {
        if (isHit) return;

        isHit = true;

        GameManager.Instance.AddScore(pointValue);

        // Notify combo system
        ComboScoreSystem.Instance.RegisterTileHit();

        Destroy(gameObject);
    }
}
