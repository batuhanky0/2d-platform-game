using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Toplama : MonoBehaviour
{
    public int deger = 0;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Elmas"))
        {
            FindObjectOfType<PuanHesaplama>().PuanEkleme(10);    
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Kiraz"))
        {
            FindObjectOfType<PuanHesaplama>().PuanEkleme(50);     
            Destroy(other.gameObject);
        }

    }
}
