// Script that manages level data

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    const float TileSize = 1f;

    public GameObject TilePrefab;

    public Color TileColor;
    public Color TileOffsetColor;

    List<Tile> tiles = new List<Tile>();

    void Start()
    {
        SpawnTiles(16, 16);
    }

    // Initial placement of level tiles.
    void SpawnTiles(int w, int h)
	{
        for (int y = 0; y < h; ++y)
		{
            for (int x = 0; x < w; ++x)
			{
                // Spawning a tile.
                GameObject tile = Instantiate(TilePrefab);
                tile.transform.position = new Vector2(x * TileSize, y * TileSize);
                tile.transform.parent = transform;
                tile.name = string.Format("{0}:{1}", x, y);
                tiles.Add(tile.GetComponent<Tile>());

                // Setting different color to offset tiles so the grid is visible.
                SpriteRenderer renderer = tile.GetComponent<SpriteRenderer>();
                bool isOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                renderer.color = TileColor;
                if (isOffset)
                    renderer.color = TileOffsetColor;
			}
		}
	}
}
