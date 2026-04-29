using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class scoreUIManager : MonoBehaviour
{
    public TextMeshProUGUI txtscore;
    public int score = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPointAndUpdateScore()
    {
        score ++;
         if (score >= 3)
        {
            txtscore.text = "Ganaste";
        }
        else
        {
            txtscore.text = score.ToString();
        }
    }
}
