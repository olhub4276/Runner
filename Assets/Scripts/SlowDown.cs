using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowDown : MonoBehaviour
{
    PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GameObject.FindObjectOfType<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.GetComponent<Obstacle>() != null || 
            other.gameObject.GetComponent<Coin>() != null)
        {
            Destroy(gameObject);
            return;
        }

        if(other.gameObject.name != "Player") return;

        if(playerMovement.speed >= 15f)
        {
            playerMovement.speed -= 5f;
        }
        else
        {
            playerMovement.speed = 10f;
        }

        Destroy(gameObject);
    }
}
