using UnityEngine;

public class enemies : MonoBehaviour
{
    void Update()
    {
        float moveX = 2f * Time.deltaTime;
        transform.position += new Vector3(-moveX, 0);
        if (transform.position.x < -10)
        {
            Destroy(gameObject);
        }
    }
}
