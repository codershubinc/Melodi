using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 10f;

    [Header("Visual Settings")]
    [SerializeField] private bool useRandomColor = false;
    [SerializeField] private List<Sprite> characterSprites = new List<Sprite>(); // Drag multiple images here!

    // Sync a random color so we can tell players apart
    private readonly NetworkVariable<Color> _netColor = new NetworkVariable<Color>();

    // Sync the chosen sprite index
    private readonly NetworkVariable<int> _netSpriteIndex = new NetworkVariable<int>();

    // Sync the player name
    // FixedString32Bytes is optimized for network bandwidth
    public readonly NetworkVariable<FixedString32Bytes> NetworkName = new NetworkVariable<FixedString32Bytes>();

    public override void OnNetworkSpawn()
    {
        Debug.Log($"Player Spawned! Owner ID: {OwnerClientId}");

        // Server setup
        if (IsServer)
        {
            // 2. Pick Random Color (if enabled)
            if (useRandomColor)
            {
                _netColor.Value = new Color(Random.value, Random.value, Random.value);
            }
            else
            {
                _netColor.Value = Color.white;
            }
        }

        // If this is MY player, I need to tell the server my name and character choice
        if (IsOwner)
        {
            LocalPlayerInstance = this;
            SetPlayerNameServerRpc(PlayerNameStorage.Username);
            SetCharacterSpriteServerRpc(PlayerNameStorage.CharacterIndex);
        }

        // Listen for changes
        _netColor.OnValueChanged += (Color oldVal, Color newVal) => ApplyColor(newVal);
        _netSpriteIndex.OnValueChanged += (int oldVal, int newVal) => ApplySprite(newVal);

        // Apply initial values
        ApplyColor(_netColor.Value);
        ApplySprite(_netSpriteIndex.Value);
    }

    private void ApplySprite(int index)
    {
        if (characterSprites.Count > 0 && index >= 0 && index < characterSprites.Count)
        {
            if (TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.sprite = characterSprites[index];
            }
        }
    }

    [ServerRpc]
    private void SetCharacterSpriteServerRpc(int index)
    {
        _netSpriteIndex.Value = index;
    }

    [ServerRpc]
    private void SetPlayerNameServerRpc(string name)
    {
        NetworkName.Value = name;
    }

    private void ApplyColor(Color c)
    {
        // Support both 2D (SpriteRenderer) and 3D (Renderer)
        if (TryGetComponent<SpriteRenderer>(out var sr)) sr.color = c;
        else if (TryGetComponent<Renderer>(out var r)) r.material.color = c;
    }

    private void OnGUI()
    {
        // Simple way to display name above head without Canvas
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 0.8f);
        if (screenPos.z > 0) // Only draw if in front of camera
        {
            // Flip Y because OnGUI uses top-left origin, Screen uses bottom-left
            screenPos.y = Screen.height - screenPos.y;

            GUIStyle style = new GUIStyle();
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = Color.white;
            style.fontSize = 20;

            GUI.Label(new Rect(screenPos.x - 50, screenPos.y - 50, 100, 50), NetworkName.Value.ToString(), style);
        }
    }

    // Server-side input state
    private Vector2 _serverInput;
    // Client-side optimization to avoid spamming RPCs
    private Vector2 _lastSentInput;

    // Static reference to the local player so UI can find it easily
    public static PlayerNetwork LocalPlayerInstance;

    // Input from on-screen buttons
    public Vector2 MobileInput { get; set; }

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. Server Movement Logic
        if (IsServer)
        {
            if (_rb != null)
            {
                // Physics-based movement (handles collisions)
                _rb.linearVelocity = _serverInput * moveSpeed;
            }
            else
            {
                // Fallback: Transform-based movement (no collision physics)
                if (_serverInput.sqrMagnitude > 0)
                {
                    transform.position += (Vector3)_serverInput * moveSpeed * Time.deltaTime;
                }
            }
        }

        // 2. Client Input Logic
        if (IsOwner)
        {
            Vector2 moveDir = Vector2.zero;

            // Keyboard Input
            if (Input.GetKey(KeyCode.W)) moveDir.y = +1f;
            if (Input.GetKey(KeyCode.S)) moveDir.y = -1f;
            if (Input.GetKey(KeyCode.A)) moveDir.x = -1f;
            if (Input.GetKey(KeyCode.D)) moveDir.x = +1f;

            // Combine with Mobile Input
            moveDir += MobileInput;

            // Clamp magnitude so diagonal isn't faster
            if (moveDir.magnitude > 1f) moveDir.Normalize();
            else if (moveDir.magnitude > 0) moveDir.Normalize(); // Normalize if moving at all

            // Only send RPC if input has changed to save bandwidth
            if (moveDir != _lastSentInput)
            {
                UpdateInputServerRpc(moveDir);
                _lastSentInput = moveDir;
            }
        }
    }

    [ServerRpc]
    private void UpdateInputServerRpc(Vector2 input)
    {
        _serverInput = input;
    }
}