using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] float fallLimitY = -10f;

    int score;
    int totalCoins;
    Transform player;
    GUIStyle style;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
#if UNITY_7000_0_OR_NEWER
        totalCoins = FindObjectsByType<Collectible>().Length;
#else
        totalCoins = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
#endif
        var pc = FindAnyObjectByType<PlayerController2D>();
        if (pc != null) player = pc.transform;
    }

    void Update()
    {
        // Restart the level if the player falls off the world.
        if (player != null && player.position.y < fallLimitY)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddScore(int amount) => score += amount;

    void OnGUI()
    {
        style ??= new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        string text = score >= totalCoins && totalCoins > 0
            ? $"All {totalCoins} coins collected!"
            : $"Coins: {score} / {totalCoins}";
        GUI.Label(new Rect(16, 12, 600, 40), text, style);
        GUI.Label(new Rect(16, 44, 600, 30), "A/D or arrows to move, Space to jump");
    }
}
