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

    public void PutDiceInBoardPrefab(Transform cellTransform)
    {

        // Creamos una nueva instancia del prefab
        GameObject newDice = Instantiate(diceObject, cellTransform.position, Quaternion.identity);

        // Asignamos la cara del dado que salió
        SpriteRenderer newDiceSprite = newDice.GetComponent<SpriteRenderer>();
        newDiceSprite.sprite = diceSpritesArray[diceValue - 1];
        
    }
    
    



}
