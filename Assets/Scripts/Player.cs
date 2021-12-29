// Player controller.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    public Minotaur minotaur;

    public bool AtExit
	{
        get { return level.GetTile(position.x, position.y).Exit; }
	}

    protected override void Update()
    {
        base.Update();

        // Restart level.
        if (Input.GetKeyDown(KeyCode.R))
            level.Restart();
        // Next level.
        if (Input.GetKeyDown(KeyCode.N))
            level.NextLevel();
        // Previous level.
        if (Input.GetKeyDown(KeyCode.P))
            level.PreviousLevel();

        if (level.IsGameOver)
            return;

        Vector2Int oldPos = position;
        if (Input.GetKeyDown(KeyCode.UpArrow))
            Move(0, 1);
        if (Input.GetKeyDown(KeyCode.DownArrow))
            Move(0, -1);
        if (Input.GetKeyDown(KeyCode.RightArrow))
            Move(1, 0);
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Move(-1, 0);

        // Victory (but not loading next level yet).
        if (AtExit)
            return;

        // Wait turn.
        if (Input.GetKeyDown(KeyCode.W))
            minotaur.TakeTurn();

        // Minotaur moves if player moves.
        if (oldPos != position)
            minotaur.TakeTurn();

        // Game over.
        if (minotaur.position == position)
            level.GameOver();
    }

	protected override void OnStop()
	{
		base.OnStop();

        // Victory.
        if (AtExit)
		{
            level.NextLevel();
            return;
		}
	}
}
