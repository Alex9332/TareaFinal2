using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{

    public int diceValue;
    public Sprite[] diceSpritesArray;
    public Sprite[] diceSpritesDestroyArray;
    public GameObject diceObject;
    public GameObject previewDiceObject;

    public BoardManager boardManagerPlayer;
    public BoardManager boardManagerEnemy;
    public GameOverManager gameOverManager;
    public GameObject playerCharacter;
    public GameObject enemyCharacter;
    public Camera mainCamera;

    public GameObject game;
    public GameObject menuPanel;
    public GameObject gameOverPanel;
    public bool turnPlayer = true;

    private Vector3 originalPos;
    private Vector3 otherPos;
    private bool inOriginalPos = true;

    public bool playerWin = false;
    public TextMeshProUGUI playerName;
    public TextMeshProUGUI enemyName;
    
    public GameObject hearth1P;
    public GameObject hearth2P;
    public GameObject hearth3P;

    public GameObject hearth1E;
    public GameObject hearth2E;
    public GameObject hearth3E;
    public int lifesSelected = 3;
    public AudioManager audioManager;
    public int rollsCount = 0;
    private bool firstClick = false;

    // Start is called before the first frame update
    private SpriteRenderer previewDiceSprite;  // SpriteRenderer del preview

    void Start()
    {
        // Cogemos el SpriteRenderer del preview
        previewDiceSprite = previewDiceObject.GetComponent<SpriteRenderer>();
        menuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        game.SetActive(false);
        originalPos = previewDiceObject.transform.localPosition;
        otherPos = new Vector3(-439.910004f, -264.470001f, 0f);
        RollDice();

    }

    void Update()
    {
        if (!firstClick && Input.anyKeyDown)
        {
            firstClick = true;
            Screen.fullScreen = true;
        }
    }


    public void RollDice()
    {
        StartCoroutine(diceAnimation());
        
        if(rollsCount > 0)
        {
            audioManager.PlayRollSound();
        }
        
        
        if(inOriginalPos)
        {
            previewDiceObject.transform.localPosition = otherPos;
            inOriginalPos = false;
        }
        else
        {
            previewDiceObject.transform.localPosition = originalPos;
            inOriginalPos = true;
        }
        // Sacamos número del 1 al 6
        diceValue = Random.Range(1, 7);

        // Actualizamos la cara del dado preview
        previewDiceSprite.sprite = diceSpritesArray[diceValue - 1];
        rollsCount++;
    }

    public GameObject PutDiceInBoardPrefab(Transform cellTransform)
    {

        // Creamos una nueva instancia del prefab
        GameObject newDice = Instantiate(diceObject, previewDiceObject.transform.position, Quaternion.identity);

        //cambios escala del dado
        newDice.transform.localScale = new Vector3(0.9f, 0.9f, 0.7f);

        // Asignamos la cara del dado que salió
        SpriteRenderer newDiceSprite = newDice.GetComponent<SpriteRenderer>();
        newDiceSprite.sprite = diceSpritesArray[diceValue - 1];

        //Movemos el dado a la posición de la celda con forward
        StartCoroutine(MoveToCell(newDice.transform, cellTransform));
        turnPlayer = !turnPlayer;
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
        CheckWin();
    }

    public void CheckWin()
    {
        if (boardManagerEnemy.CheckIfBoardFull() || boardManagerPlayer.CheckIfBoardFull())
        {
            restLife();
            if(boardManagerEnemy.lifes > 0 && boardManagerPlayer.lifes > 0)
            {
                Restart();
            }
            if (boardManagerEnemy.lifes == 0)
            {
                Debug.Log("¡Has ganado!");
                playerWin = true;
                gameOverManager.SetupGameOverScreen(playerWin, playerCharacter.GetComponent<SpriteRenderer>().sprite, enemyCharacter.GetComponent<SpriteRenderer>().sprite, playerName.text, enemyName.text);
                boardManagerEnemy.cleanBoard();
                boardManagerPlayer.cleanBoard();
                Invoke("stopGame", 1f);
            }
            else if (boardManagerPlayer.lifes == 0)
            {
                Debug.Log("¡Has perdido!");
                playerWin = false;
                gameOverManager.SetupGameOverScreen(playerWin, playerCharacter.GetComponent<SpriteRenderer>().sprite, enemyCharacter.GetComponent<SpriteRenderer>().sprite, playerName.text, enemyName.text);
                boardManagerEnemy.cleanBoard();
                boardManagerPlayer.cleanBoard();
                Invoke("stopGame", 1f);
            }
            
            
        }

    }


    public void restartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void stopGame()
    {
        gameOverPanel.SetActive(true);
        game.SetActive(false);
    }

    public void restLife()
    {
        mainCamera.StartCoroutine(mainCamera.Shake());
        audioManager.PlayRestLifeSound();
        if (boardManagerPlayer.totalPoints > boardManagerEnemy.totalPoints)
        {
            boardManagerEnemy.lifes--;
            Debug.Log("Vida enemigo: " + boardManagerEnemy.lifes);
        }
        else if (boardManagerPlayer.totalPoints < boardManagerEnemy.totalPoints)
        {
            boardManagerPlayer.lifes--;
            Debug.Log("Vida jugador: " + boardManagerPlayer.lifes);
        }
        turnPlayer = true;
        previewDiceObject.transform.localPosition = originalPos;
        inOriginalPos = true;


    }

    public void Restart()
    {
        boardManagerPlayer.cleanBoard();
        boardManagerEnemy.cleanBoard();
        RollDice();
    }

    public IEnumerator diceAnimation()
    {
        for (int i = 0; i < 10; i++)
        {
            previewDiceSprite.sprite = diceSpritesArray[Random.Range(0, 6)];
            yield return new WaitForSeconds(0.05f);
        }
        previewDiceSprite.sprite = diceSpritesArray[diceValue - 1];

    }

    public IEnumerator diceDestroyAnimation(GameObject dice)
    {
        SpriteRenderer diceSprite = dice.GetComponent<SpriteRenderer>();
        for (int i = 0; i < 6; i++)
        {
            diceSprite.sprite = diceSpritesDestroyArray[i];
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void UpdateLifesImages()
    {
      if(lifesSelected == 3)
      {
        hearth1P.SetActive(true);
        hearth2P.SetActive(true);
        hearth3P.SetActive(true);
        hearth1E.SetActive(true);
        hearth2E.SetActive(true);
        hearth3E.SetActive(true);
      }
      else if(lifesSelected == 2)
      {
        hearth1P.SetActive(true);
        hearth2P.SetActive(true);
        hearth3P.SetActive(false);
        hearth1E.SetActive(true);
        hearth2E.SetActive(true);
        hearth3E.SetActive(false);
      }
      else if(lifesSelected == 1)
      {
        hearth1P.SetActive(true);
        hearth2P.SetActive(false);
        hearth3P.SetActive(false);
        hearth1E.SetActive(true);
        hearth2E.SetActive(false);
        hearth3E.SetActive(false);
      }
    }
    
    
}
