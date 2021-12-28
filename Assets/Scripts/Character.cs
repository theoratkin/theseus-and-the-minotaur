// Generic class for both player and minotaur.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public Vector2Int position { get; protected set; }

    void Start()
    {
        
    }

    // Set character's position on the grid.
    public void SetPosition(Vector2Int pos)
	{
        position = pos;
        transform.position = new Vector2(pos.x, pos.y);
	}

    // Move the character, if possible.
	public void Move(Vector2Int pos)
	{
        if (CanMove(position + pos))
			SetPosition(position + pos);
	}

	public void Move(int x, int y)
	{
        Move(new Vector2Int(x, y));
	}

    // Checks whether the character can move in a given direction.
    public bool CanMove(Vector2Int pos)
	{
        return true;
	}
}
