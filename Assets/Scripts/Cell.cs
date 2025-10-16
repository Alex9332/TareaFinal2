using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    public int column;
    public int row;
    private BoardManager boardManager;
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        boardManager = FindObjectOfType<BoardManager>();
        gameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void OnMouseDown()
    {
        boardManager.PutDiceInBoard(column, row);
        gameManager.PutDiceInBoard(transform);
    }
}
