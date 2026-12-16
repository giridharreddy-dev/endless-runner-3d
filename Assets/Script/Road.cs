using UnityEngine;

public class Road : MonoBehaviour
{
    public float speed = 10f;
    public float resetZ = -50f;
    public float trackLength = 200f;

    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
        if (transform.position.z < resetZ)
        {
            Vector3 pos = transform.position;
            pos.z += trackLength;
            transform.position = pos;
        }
    }
}
