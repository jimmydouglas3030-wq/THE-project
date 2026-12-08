 using UnityEngine;

public class FireBreath : MonoBehaviour
{
    
    void Update()
    {
        transform.position += new Vector3(FireBall.Instance.speed * Time.deltaTime, 0f);
        if(transform.position.x > 9)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle")) { 
            Destroy(gameObject);
        }

    }
}
