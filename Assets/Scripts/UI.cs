// Game UI helper.

using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
	#region Inspector
	public Level Level;
	public History history;
	#endregion


	#region Private fields
	GameObject gameOver;
	GameObject victory;
	Text levelNumber;
	Text levelCommentary;
	#endregion


	#region Text/UI state
	private void Start()
	{
		gameOver = transform.Find("bottom/gameover").gameObject;
		victory = transform.Find("bottom/victory").gameObject;
		levelNumber = transform.Find("top/level_text").GetComponent<Text>();
		levelCommentary = transform.Find("top/comment").GetComponent<Text>();
	}

	public void SetGameoverText(bool state)
	{
		gameOver.SetActive(state);
	}

	public void SetVictoryText(bool state)
	{
		victory.SetActive(state);
	}

	public void SetLevelNumber(int number)
	{
        levelNumber.text = string.Format("Level {0}", number);
	}

	public void SetLevelCommentary(string text)
	{
		levelCommentary.text = text;
	}
	#endregion


	#region Callbacks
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
		if (name == "previous")
			Level.PreviousLevel();
		if (name == "next")
			Level.NextLevel();
	}
	#endregion
}
