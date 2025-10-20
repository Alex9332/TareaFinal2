using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CanvasManager : MonoBehaviour
{
    public TextMeshProUGUI pointsText1;
    public TextMeshProUGUI pointsText2;
    public TextMeshProUGUI pointsText3;
    public TextMeshProUGUI totalPointsText;

    public GameObject life1;
    public GameObject life2;
    public GameObject life3;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateTextPoints(int points1, int points2, int points3, int totalPoints)
    {
        pointsText1.text = points1.ToString();
        pointsText2.text = points2.ToString();
        pointsText3.text = points3.ToString();
        totalPointsText.text = totalPoints.ToString();
    }
    
    public void UpdateLifes(int lifes)
    {
        life1.SetActive(lifes >= 1);
        life2.SetActive(lifes >= 2);
        life3.SetActive(lifes >= 3);
    }
}
