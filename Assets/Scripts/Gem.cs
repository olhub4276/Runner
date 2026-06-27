using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    [SerializeField] float turnSpeed = 90f;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.GetComponent<Obstacle>() != null || 
            other.gameObject.GetComponent<SlowDown>() != null)
        {
            Destroy(gameObject);
            return;
        }

        if(other.gameObject.name != "Player") return;

        GameManager.inst.IncreasementScore(5);

        Destroy(gameObject);
    }

    void Update()
    {
        transform.Rotate(0, turnSpeed * Time.deltaTime, 0);
    }
}
