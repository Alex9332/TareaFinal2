using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public int[,] board = new int[3, 3];
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void CheckIfIsEmpty(int column, int row)
    {
        if (board[column, row] == 0)
        {
            Debug.Log("Cell is empty at (" + column + ", " + row + ")");
            board[column, row] = 1; // Mark the cell as occupied
        }
        else
        {
            Debug.Log("Cell is occupied at (" + column + ", " + row + ")");
        }
    }
}
