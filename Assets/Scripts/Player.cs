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

        if (Input.GetKeyDown(KeyCode.W))
            minotaur.TakeTurn();
        if (oldPos != position)
            minotaur.TakeTurn();
    }
}
