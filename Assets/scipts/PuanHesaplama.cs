using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PuanHesaplama : MonoBehaviour
{
    public int Puan = 0;
    public TextMeshProUGUI PuanMetin;
    
    // Start is called before the first frame update
    void Start()
    {
        UpdateUI();
    }

    // Update is called once per frame
    void UpdateUI()
    {
        PuanMetin.text = "Puan : " + Puan.ToString();
    }

    public void PuanEkleme(int sayi)
    {
        Puan += sayi;
        UpdateUI();
    }

    
}
