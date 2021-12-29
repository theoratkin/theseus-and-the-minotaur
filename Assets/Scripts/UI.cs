using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
	GameObject gameOver;
	Text levelText;

	public Level Level;
	public History history;

	private void Start()
	{
		gameOver = transform.Find("bottom/gameover").gameObject;
		levelText = transform.Find("top/level_text").GetComponent<Text>();
	}

	public void SetGameoverText(bool state)
	{
		gameOver.SetActive(state);
	}

	public void SetLevelNumber(int number)
	{
        levelText.text = string.Format("Level {0}", number);
	}

	public void OnButtonClick(string name)
	{
		if (name == "wait")
		{
			Level.minotaur.TakeTurn();
			history.Record();
		}
		if (name == "undo")
			history.Undo();
		if (name == "restart")
			Level.Restart();
	}
}
