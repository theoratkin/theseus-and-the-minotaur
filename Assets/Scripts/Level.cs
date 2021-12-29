// Script that manages level data

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [System.Serializable]
    public struct LevelInfo
	{
        public string LevelData;
        public Vector2Int PlayerPosition;
        public Vector2Int MinotaurPosition;
	}

    const float TileSize = 1f;
    const int FieldSize = 16;

    public GameObject TilePrefab;

    public Color TileColor;
    public Color TileOffsetColor;

    public Character player;
    public Character minotaur;

    public string LevelData;

    public LevelInfo[] Levels;

    List<Tile> tiles = new List<Tile>();

    void Start()
    {
        SpawnTiles(FieldSize, FieldSize);
        LoadLevel(Levels[1]);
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

    // Get tile by its indices.
    public Tile GetTile(int x, int y)
	{
        return tiles[y * FieldSize + x];
	}


    // Load level data and characters position.
    public void LoadLevel(LevelInfo info)
	{
        LoadFromLevelData(info.LevelData);
        player.SetPosition(info.PlayerPosition);
        minotaur.SetPosition(info.MinotaurPosition);
	}

    // Writes current level data to the LevelData field.
    public void UpdateLevelData()
	{
        LevelData = "";
        foreach (Tile tile in tiles)
		{
            if (tile.wall == Tile.Wall.None)
                continue; // Ignore empty tiles
            LevelData += string.Format("{0},{1};", tile.name, (int)tile.wall);
		}
	}

    // Loads level data from a string.
    void LoadFromLevelData(string levelData)
	{
        foreach (string tile in levelData.Split(';'))
		{
            if (tile.Length == 0)
                continue;
            string[] fields = tile.Split(',');
            string name = fields[0];
            string wall = fields[1];
            Tile script = transform.Find(name).GetComponent<Tile>();
            script.wall = (Tile.Wall)System.Convert.ToInt32(wall);
		}
	}
}
