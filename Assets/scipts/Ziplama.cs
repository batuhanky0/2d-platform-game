using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ziplama : MonoBehaviour
{
    public float ZiplamaGucu = 11f;
    public Transform ZeminKontrol;
    public LayerMask ZeminMask;
    private bool Temas;
    private Rigidbody2D rb;

    void Start() // Start is called before the first frame update
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() // Update is called once per frame
    {
        Temas = Physics2D.OverlapCircle(ZeminKontrol.position, 0.5f, ZeminMask);
        if (Input.GetKey(KeyCode.Space) && Temas)
        {
            rb.velocity = new Vector2(rb.velocity.x, ZiplamaGucu);
        }
    }
}
