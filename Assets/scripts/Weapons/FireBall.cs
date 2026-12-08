using System;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    public static FireBall Instance;


    [SerializeField] private GameObject preFab;

    public float speed;
    public int damage;



    void Awake()
    {
        if (Instance = null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;

        }

    }

    public void Shoot()
    {
   Instantiate(preFab, transform.position, transform.rotation);
    }
} 
