using UnityEngine;

public class EnvironmentGenerator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int stoneCount = 10;
    [SerializeField] private Vector2 mapSize = new Vector2(16f, 9f); // 16:9 Aspect Ratio area
    [SerializeField] private Color wallColor = new Color(0.2f, 0.2f, 0.2f);
    [SerializeField] private Color stoneColor = new Color(0.5f, 0.5f, 0.5f);

    private void Start()
    {
        // Generate the map on Start.
        // Since this runs on every client (and server) independently, 
        // we use a fixed seed to ensure everyone gets the exact same map.
        Random.InitState(42);

        CreateWalls();
        CreateDivider();
        // CreateStones(); // Disabled for Runner Mode
    }

    private void CreateDivider()
    {
        // Create a horizontal line in the middle
        SpawnWall(Vector3.zero, new Vector2(mapSize.x, 0.2f));
    }

    private void CreateWalls()
    {
        float width = mapSize.x;
        float height = mapSize.y;
        float thickness = 1f;

        // Top
        SpawnWall(new Vector3(0, height / 2 + thickness / 2, 0), new Vector2(width + thickness * 2, thickness));
        // Bottom
        SpawnWall(new Vector3(0, -height / 2 - thickness / 2, 0), new Vector2(width + thickness * 2, thickness));
        // Left
        SpawnWall(new Vector3(-width / 2 - thickness / 2, 0, 0), new Vector2(thickness, height));
        // Right
        SpawnWall(new Vector3(width / 2 + thickness / 2, 0, 0), new Vector2(thickness, height));
    }

    private void SpawnWall(Vector3 pos, Vector2 size)
    {
        GameObject wall = new GameObject("Wall");
        wall.transform.position = pos;
        wall.transform.parent = transform;

        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = GetWhiteSprite();
        sr.color = wallColor;
        sr.transform.localScale = size;

        BoxCollider2D box = wall.AddComponent<BoxCollider2D>();
        box.size = new Vector2(1, 1); // Sprite is 1x1, scaled by transform
    }

    private void CreateStones()
    {
        for (int i = 0; i < stoneCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-mapSize.x / 2 + 1, mapSize.x / 2 - 1),
                Random.Range(-mapSize.y / 2 + 1, mapSize.y / 2 - 1),
                0
            );

            GameObject stone = new GameObject($"Stone_{i}");
            stone.transform.position = pos;
            stone.transform.parent = transform;

            // Random size
            float scale = Random.Range(0.5f, 1.5f);
            stone.transform.localScale = new Vector3(scale, scale, 1);

            SpriteRenderer sr = stone.AddComponent<SpriteRenderer>();
            sr.sprite = GetWhiteSprite();
            sr.color = stoneColor;

            BoxCollider2D box = stone.AddComponent<BoxCollider2D>();
        }
    }

    // Helper to create a simple 1x1 white sprite
    private static Sprite _whiteSprite;
    private Sprite GetWhiteSprite()
    {
        if (_whiteSprite == null)
        {
            Texture2D tex = new Texture2D(2, 2);
            Color[] colors = new Color[4];
            for (int i = 0; i < 4; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2);
        }
        return _whiteSprite;
    }
}
