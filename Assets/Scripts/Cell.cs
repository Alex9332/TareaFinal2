using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell : MonoBehaviour
{
    public int column;
    public int row;

    private BoardManager boardManager;
    // Start is called before the first frame update
    void Start()
    {
        boardManager = FindObjectOfType<BoardManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void OnMouseDown()
    {
        boardManager.CheckIfIsEmpty(column, row);
    }
}
