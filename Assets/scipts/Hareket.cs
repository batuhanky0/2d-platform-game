using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hareket : MonoBehaviour
{
    [SerializeField] private float hiz = 5f;
    private float tus;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        tus = Input.GetAxisRaw("Horizontal");
        if (tus > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (tus < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        rb.velocity = new Vector2(tus * hiz, rb.velocity.y);
    }
}
