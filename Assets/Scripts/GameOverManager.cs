using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI winnerName;
    public TextMeshProUGUI loserName;

    public Image winnerImage;
    public Image loserImage;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void SetupGameOverScreen(bool playerWin, Sprite playerSprite, Sprite enemySprite, string playerName, string enemyName)
    {
        if (playerWin)
        {
            winnerName.text = playerName;
            loserName.text = enemyName;
            winnerImage.sprite = playerSprite;
            loserImage.sprite = enemySprite;
        }
        else
        {
            winnerName.text = enemyName;
            loserName.text = playerName;
            winnerImage.sprite = enemySprite;
            loserImage.sprite = playerSprite;
        }
    }
}
