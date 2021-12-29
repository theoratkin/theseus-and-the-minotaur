// Player controller.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    public Minotaur minotaur;

    void Update()
    {
        Vector2Int oldPos = position;
        if (Input.GetKeyDown(KeyCode.UpArrow))
            Move(0, 1);
        if (Input.GetKeyDown(KeyCode.DownArrow))
            Move(0, -1);
        if (Input.GetKeyDown(KeyCode.RightArrow))
            Move(1, 0);
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Move(-1, 0);

        // Wait turn.
        if (Input.GetKeyDown(KeyCode.W))
            minotaur.TakeTurn();

        // Minotaur moves if player moves.
        if (oldPos != position)
            minotaur.TakeTurn();

        // Restart level.
        if (Input.GetKeyDown(KeyCode.R))
            level.Restart();
        // Next level.
        if (Input.GetKeyDown(KeyCode.N))
            level.NextLevel();
        // Previous level.
        if (Input.GetKeyDown(KeyCode.P))
            level.PreviousLevel();

        // Game over.
        if (minotaur.position == position)
		{

		}

        // Victory.
        if (level.GetTile(position.x, position.y).Exit)
            level.NextLevel();
    }
}
