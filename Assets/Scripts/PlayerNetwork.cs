using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 10f;

    // Sync a random color so we can tell players apart
    private readonly NetworkVariable<Color> _netColor = new NetworkVariable<Color>();

    // Sync the player name
    // FixedString32Bytes is optimized for network bandwidth
    public readonly NetworkVariable<FixedString32Bytes> NetworkName = new NetworkVariable<FixedString32Bytes>();

    public override void OnNetworkSpawn()
    {
        Debug.Log($"Player Spawned! Owner ID: {OwnerClientId}");

        // Server assigns a random color to this player
        if (IsServer)
        {
            _netColor.Value = new Color(Random.value, Random.value, Random.value);
        }

        // If this is MY player, I need to tell the server my name
        if (IsOwner)
        {
            SetPlayerNameServerRpc(PlayerNameStorage.Username);
        }

        // Listen for changes to update the visual
        _netColor.OnValueChanged += (Color oldVal, Color newVal) => ApplyColor(newVal);
        ApplyColor(_netColor.Value);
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

    void Update()
    {
        // 1. Check Authority: Is this MY character?
        // If we are not the owner (the player who spawned this), we don't want to control it.
        if (!IsOwner) return;

        // 2. Input Logic (2D Movement: X and Y)
        Vector3 moveDir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) moveDir.y = +1f; // Up
        if (Input.GetKey(KeyCode.S)) moveDir.y = -1f; // Down
        if (Input.GetKey(KeyCode.A)) moveDir.x = -1f; // Left
        if (Input.GetKey(KeyCode.D)) moveDir.x = +1f; // Right

        // 3. Move
        if (moveDir.magnitude > 0)
        {
            moveDir.Normalize();

            // Move
            transform.position += moveDir * moveSpeed * Time.deltaTime;

            // Optional: Simple 2D Rotation (Face direction)
            // float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
            // transform.rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward);
        }
    }
}