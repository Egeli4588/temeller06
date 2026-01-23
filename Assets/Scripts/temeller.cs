using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class temeller : MonoBehaviour
{
    // program baþladýðýnda 1 kez çalýþýr
    void Start()
    {
        // print("Merhaba Unity'e Hoþgeldiniz");
        // Debug.Log("Ekrana mesaj verdiriyoruz daha geliþmiþ bir komut");
        //deðiþken tanýmlama
        //string tanýmlama
        /* string ad = "Ali";
         string soyad = "Uysun";
         Debug.Log("Sayýn : " + ad+" "+soyad);
        */
        // sayýsal deðiþken tanýmlama
        //tam sayý tanýmlama
       // int damage = 10;
       //  Debug.Log("vereceði hasar : " + damage);
        // ondalýklý sayý tanýmlama
        float ondalikliBir = 1 / 3f;
        Debug.Log("floatýn hassasiyeti" + ondalikliBir);
        double ondalikliIki = 1 / 3d;
        Debug.Log("double'ýn hassasiyeti" + ondalikliIki);
        float kilo = 53.2f;
        Debug.Log("kilonuz: " + kilo);
        double gold = 7.588888888d;
        Debug.Log("gold ons" + gold);


    }

    // sahne her güncellendiðinde çalýþýr (fps)
    void Update()
    {
       // Debug.Log("Ekrana mesaj verdiriyoruz daha geliþmiþ bir komut");
    }
}
