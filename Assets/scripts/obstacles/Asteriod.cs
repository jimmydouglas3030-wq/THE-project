using Unity.VisualScripting;
using UnityEngine;

public class Asteriod : MonoBehaviour
{

    private Rigidbody2D rb;

    [SerializeField] private GameObject destroyEffect;
    [SerializeField] private int Lives;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        float pushX = Random.Range(-1f, 0);
        float pushY = Random.Range(-1f, 1f);
        rb.linearVelocity = new Vector2(pushX, pushY);
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = 2f * Time.deltaTime;
        transform.position += new Vector3(-moveX, 0);
        if (transform.position.x < -10)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bullet"))
        {
            Lives--;
            if (Lives <= 0)
            {
                Instantiate(destroyEffect, transform.position, transform.rotation);

                Destroy(gameObject);

            }
        }
    }
}

 