using Unity.Netcode;
using UnityEngine;

public class MovingObstacle : NetworkBehaviour
{
    [SerializeField] private float speed = 5f;

    private void Update()
    {
        // Server moves the object, NetworkTransform syncs it to clients
        if (IsServer)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);

            // Destroy if out of bounds (Left side of screen)
            if (transform.position.x < -12f)
            {
                GetComponent<NetworkObject>().Despawn();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        if (other.TryGetComponent<PlayerNetwork>(out var player))
        {
            // Hit a player!
            Debug.Log($"Player {player.OwnerClientId} hit an obstacle!");
            player.TakeHit();

            // Despawn the obstacle
            GetComponent<NetworkObject>().Despawn();
        }
    }

    public override void OnNetworkSpawn()
    {
        // Ensure it renders in front of the background
        transform.position = new Vector3(transform.position.x, transform.position.y, -5f);
        transform.localScale = Vector3.one; // Force scale to 1

        // Force Z position on SpriteRenderer sorting order just in case
        if (!TryGetComponent<SpriteRenderer>(out var sr))
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
            // Create a default white texture if none exists
            Texture2D tex = new Texture2D(2, 2);
            tex.SetPixels(new Color[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            // Set PixelsPerUnit to 1 so the 2x2 pixel texture becomes 2x2 Units in world space
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 1f);
        }

        sr.sortingOrder = 10; // Force it to be on top of everything
        sr.color = Color.magenta; // Make it BRIGHT MAGENTA to be visible

        // Ensure it's big enough to see
        transform.localScale = new Vector3(1f, 1f, 1f);

        if (IsClient)
        {
            Debug.Log($"Obstacle Spawned on Client: {transform.position}");
        }
    }
}
