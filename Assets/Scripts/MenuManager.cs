using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject game;
    public GameObject menuPanel;
    public Sprite[] characterSpritesArray;
    public GameObject playerCharacter;
    public GameObject enemyCharacter;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void startGame()
    {
        game.SetActive(true);
        menuPanel.SetActive(false);
    }
}
