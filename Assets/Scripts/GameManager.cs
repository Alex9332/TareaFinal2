using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{

    public int diceValue;
    public Sprite[] diceSprites;
    public GameObject diceObject;
    private SpriteRenderer diceSprite;
    // Start is called before the first frame update
    void Start()
    {
        diceSprite = diceObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RollDice()
    {
        diceValue = Random.Range(1, 7);
        diceSprite.sprite = diceSprites[diceValue - 1];
        
    }

    public void PutDiceInBoard(Transform cellTransform)
    {
        diceObject.transform.position = cellTransform.position;
    }



}
