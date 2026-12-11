using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class CoinSwamp : MonoBehaviour
{
    public GameObject coin;
    public Transform[] coinPos;
    int coinWait = 50;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }
        if (coinWait == 0) {
            Instantiate(coin, coinPos[Random.Range(0, 3)].position, Quaternion.identity);
            coinWait = 50;
        }
        else
        {
            coinWait = coinWait - 1;
        }
    }
}
