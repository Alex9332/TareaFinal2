using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int[,] board = new int[3, 3];
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool CheckIfIsEmpty(int column, int row)
    {
        if (board[column, row] == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void PutDiceInBoard(int column, int row)
    {
        if (CheckIfIsEmpty(column, row))
        {
            board[column, row] = gameManager.diceValue;
            
        }
        else
        {
            Debug.Log("Cell is not empty");
        }

    }
    
    

}
