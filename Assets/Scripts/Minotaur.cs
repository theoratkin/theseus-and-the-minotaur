// Minotaur AI.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minotaur : Character
{
    public Player player;

    // Called after player moves or waits.
    public void TakeTurn()
	{
        Step();
        Step();
	}

    private void Step()
	{
        float right = GetPlayerDistance(1, 0);
        float left = GetPlayerDistance(-1, 0);

        if (right < left)
            if (Move(1, 0))
                return;
        if (left < right)
            if (Move(-1, 0))
                return;

        float up = GetPlayerDistance(0, 1);
        float down = GetPlayerDistance(0, -1);

        if (up < down)
            if (Move(0, 1))
                return;
        if (down < up)
            if (Move(0, -1))
                return;
	}

    public float GetPlayerDistance(int xdir, int ydir)
	{
        return Vector2Int.Distance(player.position, position + new Vector2Int(xdir, ydir));
	}
}
