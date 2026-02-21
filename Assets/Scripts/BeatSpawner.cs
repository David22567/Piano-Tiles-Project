using UnityEngine;

public class BeatSpawner : MonoBehaviour
{
    [Header("Tile Settings")]
    public GameObject tilePrefab;

    [Header("Lane Settings")]
    public float[] laneX = { -1.5f, -0.5f, 0.5f, 1.5f };
    public float spawnY = 6f;

    [Header("Beat Detection Settings")]
    public float sensitivity = 0.12f;        // how strong a beat must be
    public float cooldown = 0.12f;           // time gap so beats don't spam
    public float loudnessMultiplier = 12f;   // boost audio input for phonk

    private float[] samples = new float[1024];
    private float timer = 0f;
    private int previousLane = -1;

    private AudioSource music;

    void Start()
    {
        music = GameObject.FindObjectOfType<AudioSource>();
        if (music == null)
            Debug.LogError("NO AUDIO SOURCE FOUND — Add one!");
    }

    void Update()
    {
        if (!GameManager.Instance.isGameStarted)
            return;

        if (music == null || !music.isPlaying)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f && IsBeat())
        {
            SpawnTile();
            timer = cooldown;
        }
    }

    bool IsBeat()
    {
        music.GetOutputData(samples, 0);

        float sum = 0f;
        for (int i = 0; i < samples.Length; i++)
            sum += samples[i] * samples[i];

        float rms = Mathf.Sqrt(sum / samples.Length);
        float loudness = rms * loudnessMultiplier;

        return loudness > sensitivity;
    }

    void SpawnTile()
    {
        int lane;

        do
        {
            lane = Random.Range(0, laneX.Length);
        }
        while (lane == previousLane);

        previousLane = lane;

        Vector3 pos = new Vector3(laneX[lane], spawnY, 0f);
        Instantiate(tilePrefab, pos, Quaternion.identity);
    }
}
