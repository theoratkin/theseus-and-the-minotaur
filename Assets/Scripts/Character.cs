// Generic class for both player and minotaur.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public delegate void VoidNoArg();
    public event VoidNoArg OnStopEvent;

    public float Speed = 6f;

    public Vector2Int position { get; protected set; }

    protected Level level;

    bool moving = false;
    List<Vector2Int> moveQueue = new List<Vector2Int>();

    void Start()
    {
        level = GameObject.Find("level").GetComponent<Level>();
    }

    protected virtual void Update()
	{
        if (moving)
		{
			transform.position = Vector2.MoveTowards(transform.position, moveQueue[0], Time.deltaTime * Speed);
            if (Vector3.Distance(transform.position, new Vector3(moveQueue[0].x, moveQueue[0].y)) < 0.01)
			{
                transform.position = new Vector2(moveQueue[0].x, moveQueue[0].y);
                moveQueue.RemoveAt(0);
                if (moveQueue.Count == 0)
				{
					moving = false;
                    OnStop();
				}
			}
		}
	}

    protected virtual void OnStop()
	{
        OnStopEvent?.Invoke();
	}

    // Set character's position on the grid.
    public void SetPosition(Vector2Int pos)
	{
        position = pos;
        transform.position = new Vector2(pos.x, pos.y);
	}

    // Move the character, if possible.
	public bool Move(Vector2Int dir)
	{
        bool canMove = CanMove(dir);
        if (canMove)
		{
            moving = true;
			position = position + dir;
            moveQueue.Add(position);
		}
        return canMove;
	}

	public bool Move(int xdir, int ydir)
	{
        return Move(new Vector2Int(xdir, ydir));
	}

    // Checks whether the character can move to a given position.
    public bool CanMove(Vector2Int dir)
	{
        Vector2Int target = position + dir;
        //Debug.Log(target);
        if (dir.x > 0 && IsHorizontalWall(target)) // Right
            return false;
        if (dir.x < 0 && IsHorizontalWall(position)) // Left
            return false;
        if (dir.y > 0 && IsVerticalWall(position)) // Up
            return false;
        if (dir.y < 0 && IsVerticalWall(target)) // Down
            return false;
        return true;
	}

    // To avoid repetition in CanMove()
    private bool IsHorizontalWall(Vector2Int pos)
	{
        Tile tile = level.GetTile(pos.x, pos.y);
        return tile.wall == Tile.Wall.V || tile.wall == Tile.Wall.Corner;
	}

    // To avoid repetition in CanMove()
    private bool IsVerticalWall(Vector2Int pos)
	{
        Tile tile = level.GetTile(pos.x, pos.y);
        return tile.wall == Tile.Wall.H || tile.wall == Tile.Wall.Corner;
	}
}
