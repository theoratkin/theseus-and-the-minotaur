using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public Vector2Int position { get; protected set; }

    void Start()
    {
        
    }

    public void SetPosition(Vector2Int pos)
	{
        position = pos;
        transform.position = new Vector2(pos.x, pos.y);
	}
}
