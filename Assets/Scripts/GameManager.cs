using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    int score;
    public static int maxCoins;
    public static GameManager inst;

    [SerializeField] Text scoreText;

    [SerializeField] PlayerMovement playerMovement;

    public void IncreasementScore(int incIndex)
    {
        score += incIndex;
        scoreText.text = score.ToString();
        playerMovement.speed += playerMovement.speedIncreasePerPoint;
    }

    void Awake()
    {
        inst = this;
    }

    void Update()
    {
        if(score > maxCoins)
        {
            maxCoins = score;
        }
    }
}
