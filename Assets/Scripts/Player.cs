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
		{
            minotaur.TakeTurn();
            base.OnStop();
		}

        // Game over.
        if (minotaur.position == position)
            level.GameOver(true);
    }

	protected override void OnStop()
	{
        // Victory.
        if (AtExit)
		{
            level.NextLevel();
            return;
		}

		minotaur.TakeTurn();

        // Game over.
        if (minotaur.position == position)
            level.GameOver(true);

		base.OnStop();
	}
}
