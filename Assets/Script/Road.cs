using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Road : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, 0, -10f * Time.deltaTime));
        if (transform.position.z < -50f)
        {
            transform.position = new Vector3(0, 0, 150f);
        }
    }
}
