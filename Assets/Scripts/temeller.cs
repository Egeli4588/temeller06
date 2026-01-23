using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class temeller : MonoBehaviour
{
    // program baþladýðýnda 1 kez çalýþýr
    [SerializeField] public int say1;
    [SerializeField] public int say2;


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
        /* float ondalikliBir = 1 / 3f;
         Debug.Log("floatýn hassasiyeti" + ondalikliBir);
         double ondalikliIki = 1 / 3d;
         Debug.Log("double'ýn hassasiyeti" + ondalikliIki);
         float kilo = 53.2f;
         Debug.Log("kilonuz: " + kilo);
         double gold = 7.588888888d;
         Debug.Log("gold ons" + gold);
        */
        //karaketer tanýmlama
        // char cinsiyet = 'E';
        // Debug.Log("Cinsiyetiniz: " + cinsiyet);
        //Boolean Tanýmlama     0,1    true,false
        /* bool isDeath;
         isDeath = false;
         Debug.Log("karakter öldü mü" + isDeath);
        */

        //Aritmetik Operatörler +, - ,/ ,* , %(mod alma)
        //hard code
        /*int say1 = 15;
        int say2 = 10;
        int toplam = say1 + say2;
        Debug.Log("sayýlarýn Toplamý" + toplam);
        int fark = say1 - say2;
        Debug.Log("sayýlarýn Farký" + fark);
        int carpim = say1 * say2;
        Debug.Log("sayýlarýn Çarpýmý" + carpim);
        int bolme = say1 / say2;
        Debug.Log("Bölme iþlem sonucu" + bolme);
        int kalan = say1 % say2;
        Debug.Log(say1 + "in" + say2+"ye bölümünden kalan" + kalan);
        */

        //biraz dinamikleþtirelim
        // int toplam2 = say1 + say2;
        // Debug.Log("girdiðiniz sayýlarýn Toplamý " + toplam2);

        //Tekli Operatörler x++,x--,++x,--x;
        // x++  =>   x=x+1
        // x--  =>   x=x-1
        //++x  deðere +1 ekle

        /*   int puan = 0;
           puan++;//1
           puan++;//2
           puan++;//3
           puan--;//2
           puan--;//1
           ++puan;//2
           --puan;//1
           Debug.Log("Puanýnýz " + puan);
        */

        //Atama Operatörü   = , += ,-= , /= ,*=

        /* int score;// score adýnda bir deðiþken tanýmladýk
         score = 10;// score deðiþkenine 10 sayýsýný atadýk
         score += 10;//  score = score +10
         score -= 5;// score =score -5
         score *= 2;// score= score*2
         score /= 5;// score=score/5
         Debug.Log("Skorumuz : " + score);
        */

        //iliþkisel Operatörler <,>,<=,>=, != ,==
        //!= Eþit deðilse
        // == Eþitse

        int sayim1 = 15;
        int sayim2 = 25;
        Debug.Log(sayim1 < sayim2);
        Debug.Log(sayim1 > sayim2);
        Debug.Log(sayim1 <= sayim2);
        Debug.Log(sayim1 >= sayim2);
        Debug.Log(sayim1 != sayim2);
        Debug.Log(sayim1 == sayim2);



       


















    }

    // sahne her güncellendiðinde çalýþýr (fps)
    void Update()
    {
       // Debug.Log("Ekrana mesaj verdiriyoruz daha geliþmiþ bir komut");
    }
}
