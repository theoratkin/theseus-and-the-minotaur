// Script for tracking movement history.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class History : MonoBehaviour
{
    public Character Player;
    public Character Minotaur;
	public Level Level;

    struct Snapshot
	{
        public Vector2Int player;
        public Vector2Int minotaur;
	}

    List<Snapshot> history = new List<Snapshot>();

	private void Start()
	{
		Player.OnStopEvent += Record;
	}

	public void Record()
	{
		if (history.Count == 0)
		{
			TakeSnapshot();
		}
		else
		{
			var last = history[history.Count - 1];
			if (Player.position != last.player || Minotaur.position != last.minotaur)
				TakeSnapshot();
		}
	}

	public void Wipe()
	{
		history.Clear();
	}

	public void Undo()
	{
		if (history.Count > 1)
		{
			history.RemoveAt(history.Count - 1);
			var last = history[history.Count - 1];
			Player.SetPosition(last.player);
			Minotaur.SetPosition(last.minotaur);
			Level.GameOver(false);
		}
	}

	private void TakeSnapshot()
	{
		Snapshot snapshot;
		snapshot.player = Player.position;
		snapshot.minotaur = Minotaur.position;
		history.Add(snapshot);
	}
}
