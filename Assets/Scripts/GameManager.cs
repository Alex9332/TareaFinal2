using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{

    public int diceValue;
    public Sprite[] diceSpritesArray;
    public GameObject diceObject;
    public GameObject previewDiceObject;
    public BoardManager boardManagerPlayer;
    public BoardManager boardManagerEnemy;
    public GameObject game;
    public GameObject menuPanel;
    public bool turnPlayer = true;

    // Start is called before the first frame update
    private SpriteRenderer previewDiceSprite;  // SpriteRenderer del preview

    void Start()
    {
        // Cogemos el SpriteRenderer del preview
        previewDiceSprite = previewDiceObject.GetComponent<SpriteRenderer>();
        RollDice();
    }

    public void RollDice()
    {
        // Sacamos número del 1 al 6
        diceValue = Random.Range(1, 7);

        // Actualizamos la cara del dado preview
        previewDiceSprite.sprite = diceSpritesArray[diceValue - 1];

    }

    public GameObject PutDiceInBoardPrefab(Transform cellTransform)
    {

        // Creamos una nueva instancia del prefab
        GameObject newDice = Instantiate(diceObject, previewDiceObject.transform.position, Quaternion.identity);

        //cambios escala del dado
        newDice.transform.localScale = new Vector3(0.9f, 0.9f, 0.7f);
        
        //Movemos el dado a la posición de la celda con forward
        StartCoroutine(MoveToCell(newDice.transform, cellTransform));

        // Asignamos la cara del dado que salió
        SpriteRenderer newDiceSprite = newDice.GetComponent<SpriteRenderer>();
        newDiceSprite.sprite = diceSpritesArray[diceValue - 1];


        turnPlayer = !turnPlayer;
        ChechWin();
        return newDice;

    }

    public IEnumerator MoveToCell(Transform dice, Transform targetCellTransform)
    {
        while (Vector3.Distance(dice.position, targetCellTransform.position) > 0.01f)
        {
            dice.position = Vector3.Lerp(dice.position, targetCellTransform.position, 10f * Time.deltaTime);
            yield return null;
        }
        dice.position = targetCellTransform.position; // asegura que quede exacto
    }

    public void ChechWin()
    {
        if (boardManagerEnemy.CheckIfBoardFull() || boardManagerPlayer.CheckIfBoardFull())
        {
            if (boardManagerPlayer.totalPoints > boardManagerEnemy.totalPoints)
            {
                Debug.Log("Has Ganado");
            }
            else if (boardManagerPlayer.totalPoints < boardManagerEnemy.totalPoints)
            {
                Debug.Log("Has Perdido");
            }
            else
            {
                Debug.Log("Empate");
            }
        }

    }

    public void startGame()
    {
        game.SetActive(true);
        menuPanel.SetActive(false);
    }
    
}
