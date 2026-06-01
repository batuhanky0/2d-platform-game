using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mvn : MonoBehaviour
{
    public Transform NoktaA, NoktaB;
    public int Hiz;
    Vector2 Hedef;

    // Start is called before the first frame update
    void Start()
    {

        Hedef = NoktaB.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, NoktaA.position) < 0.1f)
        { Hedef = NoktaB.position; }


        if (Vector2.Distance(transform.position, NoktaB.position) < 0.1f)
        { Hedef = NoktaA.position; }

        transform.position = Vector2.MoveTowards(transform.position, Hedef, Hiz * Time.deltaTime);

    }

    private void OnTriggerEnter2D(Collider2D tahta)
    {
        if (tahta.CompareTag("Player"))
        {
            tahta.transform.SetParent(this.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D tahta)
    {
        if (tahta.CompareTag("Player"))
        {
            tahta.transform.SetParent(null);
        }
    }
}
