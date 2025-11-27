using Unity.Netcode;
using UnityEngine;
using Unity.Collections; // Added missing namespace

public class GameTimer : NetworkBehaviour
{
    public static GameTimer Instance;

    [Header("Settings")]
    [SerializeField] private float matchDuration = 60f;

    public NetworkVariable<float> TimeRemaining = new NetworkVariable<float>(60f);
    public NetworkVariable<bool> IsGameOver = new NetworkVariable<bool>(false);
    public NetworkVariable<FixedString32Bytes> WinnerName = new NetworkVariable<FixedString32Bytes>("");

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            TimeRemaining.Value = matchDuration;
            IsGameOver.Value = false;
        }
    }

    private void Update()
    {
        if (IsServer && !IsGameOver.Value)
        {
            TimeRemaining.Value -= Time.deltaTime;
            if (TimeRemaining.Value <= 0)
            {
                TimeRemaining.Value = 0;
                EndGame();
            }
        }
    }

    private void EndGame()
    {
        IsGameOver.Value = true;

        // Find winner
        PlayerNetwork[] players = FindObjectsByType<PlayerNetwork>(FindObjectsSortMode.None);
        PlayerNetwork winner = null;
        int highestScore = int.MinValue;
        bool draw = false;

        foreach (var p in players)
        {
            if (p.Score.Value > highestScore)
            {
                highestScore = p.Score.Value;
                winner = p;
                draw = false;
            }
            else if (p.Score.Value == highestScore)
            {
                draw = true;
            }
        }

        if (draw)
        {
            WinnerName.Value = "Draw!";
        }
        else if (winner != null)
        {
            WinnerName.Value = winner.NetworkName.Value;
        }
    }

    private void OnGUI()
    {
        if (!IsSpawned) return;

        // Timer UI (Top Center)
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        style.normal.textColor = Color.yellow;
        style.alignment = TextAnchor.UpperCenter;
        style.fontStyle = FontStyle.Bold;

        string timeText = Mathf.CeilToInt(TimeRemaining.Value).ToString();
        GUI.Label(new Rect(Screen.width / 2 - 50, 10, 100, 60), timeText, style);

        // Game Over UI (Center Screen)
        if (IsGameOver.Value)
        {
            // Background Box
            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");

            GUIStyle winStyle = new GUIStyle();
            winStyle.fontSize = 60;
            winStyle.normal.textColor = Color.green;
            winStyle.alignment = TextAnchor.MiddleCenter;
            winStyle.fontStyle = FontStyle.Bold;

            string result = WinnerName.Value == "Draw!" ? "It's a Draw!" : $"{WinnerName.Value} Wins!";
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), result, winStyle);
        }
    }
}
