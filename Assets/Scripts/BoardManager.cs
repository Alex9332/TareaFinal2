using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int[,] board = new int[3, 3];
    public GameObject[,] diceObjects = new GameObject[3, 3];

    private GameManager gameManager;
    public CanvasManager canvasManager;

    public int pointsFirstColumn;
    public int pointsSecondColumn;
    public int pointsThirdColumn;
    public int totalPoints;
    public int lifes = 3;

    public BoardManager enemyBoardManager;
    public bool turnPlayer;
    public AudioManager audioManager;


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

    public void PutDiceInBoard(int column, int row, Transform cellTransform)
    {
        if (turnPlayer != gameManager.turnPlayer)
        {
            Debug.Log("No es tu turno");
            return;
        }

        if (CheckIfIsEmpty(column, row))
        {
            board[column, row] = gameManager.diceValue;
            AttackEnemyColumn(column);
            UpdatePoints();
            diceObjects[column, row] = gameManager.PutDiceInBoardPrefab(cellTransform);
            gameManager.RollDice();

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

    public void UpdatePoints()
    {
        pointsFirstColumn = PointsColumn(0);
        pointsSecondColumn = PointsColumn(1);
        pointsThirdColumn = PointsColumn(2);
        totalPoints = pointsFirstColumn + pointsSecondColumn + pointsThirdColumn;

        canvasManager.UpdateTextPoints(pointsFirstColumn, pointsSecondColumn, pointsThirdColumn, totalPoints);
    }


    public void AttackEnemyColumn(int column)
    {
        int myValue = gameManager.diceValue;
        for (int row = 0; row < 3; row++)
        {
            int enemyValue = enemyBoardManager.board[column, row];

            if (myValue != 0 && myValue == enemyValue)
            {
                enemyBoardManager.board[column, row] = 0;
                StartCoroutine(gameManager.diceDestroyAnimation(enemyBoardManager.diceObjects[column, row]));
                Destroy(enemyBoardManager.diceObjects[column, row], 0.6f);
                enemyBoardManager.diceObjects[column, row] = null;
                audioManager.PlayHitSound();
            }
        }

        UpdatePoints();
        enemyBoardManager.UpdatePoints();
    }

    public void cleanBoard()
    {
        StopAllCoroutines();
        for (int col = 0; col < 3; col++)
        {
            for (int row = 0; row < 3; row++)
            {
                board[col, row] = 0;
                if (diceObjects[col, row] != null)
                {
                    Destroy(diceObjects[col, row]);
                    diceObjects[col, row] = null;
                }
            }
        }
        pointsFirstColumn = 0;
        pointsSecondColumn = 0;
        pointsThirdColumn = 0;
        totalPoints = 0;
        canvasManager.UpdateTextPoints(pointsFirstColumn, pointsSecondColumn, pointsThirdColumn, totalPoints);
        canvasManager.UpdateLifes(lifes);
    }

    public bool CheckIfBoardFull()
    {
        for (int col = 0; col < 3; col++)
        {
            for (int row = 0; row < 3; row++)
            {
                if (board[col, row] == 0)
                {
                    return false;
                }
            }
        }
        return true;
    }


}
