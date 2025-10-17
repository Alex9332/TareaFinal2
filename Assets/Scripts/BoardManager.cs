using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int[,] board = new int[3, 3];

    private GameManager gameManager;
    private CanvasManager canvasManager;

    private int pointsFirstColumn;
    private int pointsSecondColumn;
    private int pointsThirdColumn;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        canvasManager = FindObjectOfType<CanvasManager>();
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
            PointsColumn();
            
        }
        else
        {
            Debug.Log("Error");
        }
        

    }

    private void PointsColumn()
    {
       
       for (int j = 0; j < 3; j++)
       {
            pointsFirstColumn = pointsFirstColumn + board[0, j];
            pointsSecondColumn = pointsSecondColumn + board[1, j];
            pointsThirdColumn = pointsThirdColumn + board[2, j];
       }

        canvasManager.UpdateTextPoints(pointsFirstColumn, pointsSecondColumn, pointsThirdColumn);

        pointsFirstColumn = 0;
        pointsSecondColumn = 0;
        pointsThirdColumn = 0;
        
    }
    
    

}
