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

    public void PutDiceInBoard(int column, int row,Transform cellTransform)
    {
        if (CheckIfIsEmpty(column, row))
        {
            board[column, row] = gameManager.diceValue;
            gameManager.PutDiceInBoard(cellTransform);
            UpdatePoints();
            
        }
        else
        {
            Debug.Log("Error");
        }
        

    }

    private int PointsColumn(int column)
    {
        //Lista de 1-6 para contar cada cara del dado
        int[] conteo = new int[7];

        //Recorremos la columna
        for (int row = 0; row < 3; row++)
        {
            //Cogemos el valor de la celda
            int diceValue = board[column, row];
            if (diceValue != 0)
            {
                //si no es 0, aumentamos el contador de esa cara del dado
                conteo[diceValue]++;
            }
        }

        //Calculamos los puntos de la columna
        int points = 0;

        for (int valor = 0; valor <= 6; valor++)
        {
            int cantidad = conteo[valor];
            int pointsForValue = 0;
            if (cantidad > 0)
            {
                for (int j = 0; j < cantidad; j++)
                {

                    pointsForValue = (valor * cantidad) * cantidad;
                }
                points += pointsForValue;

            }
        }

        return points;
    }
    
    private void UpdatePoints()
    {
        pointsFirstColumn = PointsColumn(0);
        pointsSecondColumn = PointsColumn(1);
        pointsThirdColumn = PointsColumn(2);

        canvasManager.UpdateTextPoints(pointsFirstColumn, pointsSecondColumn, pointsThirdColumn);
    }
    
    

}
