using UnityEngine;
using UnityEngine.SceneManagement;

public class TheOneShip : MonoBehaviour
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

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Level1Complete");
        }
    }
}

