using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public GameObject game;
    public GameObject menuPanel;
    public BoardManager boardManagerPlayer;
    public BoardManager boardManagerEnemy;
    public GameManager gameManager;
    public Sprite[] characterSpritesArray;
    public GameObject playerCharacter;
    public GameObject enemyCharacter;
    public int indexSpritesPlayer = 0;
    public int indexSpritesEnemy = 0;
    public Image playerImage;
    public Image enemyImage;
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI enemyNameText;
    public TMP_InputField nombreTMPInputPlayer;
    public TMP_InputField nombreTMPInputEnemy;
    public Image hearth1;
    public Image hearth2;
    public Image hearth3;
    public int lifesSelected = 3;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        updateImages();
    }

    public void startGame()
    {
        game.SetActive(true);
        menuPanel.SetActive(false);
        playerCharacter.GetComponent<SpriteRenderer>().sprite = characterSpritesArray[indexSpritesPlayer];
        enemyCharacter.GetComponent<SpriteRenderer>().sprite = characterSpritesArray[indexSpritesEnemy];
        playerNameText.text = nombreTMPInputPlayer.text;
        enemyNameText.text = nombreTMPInputEnemy.text;
        boardManagerPlayer.lifes = lifesSelected;
        boardManagerEnemy.lifes = lifesSelected;
        gameManager.lifesSelected = lifesSelected;
        gameManager.UpdateLifesImages();

    }

    public void moveToLeftEnemyImage()
    {
        indexSpritesEnemy--;
        if (indexSpritesEnemy < 0)
        {
            indexSpritesEnemy = characterSpritesArray.Length - 1;
        }
    }
    public void moveToRightEnemyImage()
    {
        indexSpritesEnemy++;
        if (indexSpritesEnemy >= characterSpritesArray.Length)
        {
            indexSpritesEnemy = 0;
        }
    }

    public void moveToLeftPlayerImage()
    {
        indexSpritesPlayer--;
        if (indexSpritesPlayer < 0)
        {
            indexSpritesPlayer = characterSpritesArray.Length - 1;
        }
    }

    public void moveToRightPlayerImage()
    {
        indexSpritesPlayer++;
        if (indexSpritesPlayer >= characterSpritesArray.Length)
        {
            indexSpritesPlayer = 0;
        }
    }



    public void updateImages()
    {
        enemyImage.sprite = characterSpritesArray[indexSpritesEnemy];
        playerImage.sprite = characterSpritesArray[indexSpritesPlayer];
    }

    public void selectLifes1()
    {
        hearth1.enabled = true;
        hearth2.enabled = false;
        hearth3.enabled = false;
        lifesSelected = 1;
    }
    public void selectLifes2()
    {
        hearth1.enabled = true;
        hearth2.enabled = true;
        hearth3.enabled = false;
        lifesSelected = 2;
    }
    public void selectLifes3()
    {
        hearth1.enabled = true;
        hearth2.enabled = true;
        hearth3.enabled = true;
        lifesSelected = 3;
    }
}
