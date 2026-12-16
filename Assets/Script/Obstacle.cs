using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 10f;
    public float destroyZ = -20f;

    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        transform.Translate(0f, 0f, -speed * Time.deltaTime, Space.World);
        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}
