using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class temeller : MonoBehaviour
{
    // program baþladýðýnda 1 kez çalýþýr
    [SerializeField] public int say1;
    [SerializeField] public int say2;
    [SerializeField] public int Puan;
    [SerializeField] public int bagajKilo;
    [SerializeField] public string secim;
    int sonuc;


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

        /* int sayim1 = 15;
         int sayim2 = 25;
         Debug.Log(sayim1 < sayim2);
         Debug.Log(sayim1 > sayim2);
         Debug.Log(sayim1 <= sayim2);
         Debug.Log(sayim1 >= sayim2);
         Debug.Log(sayim1 != sayim2);
         Debug.Log(sayim1 == sayim2);
        */

        //Mantýksal Operatörler  &&(ve) (and)  || (veya) or   !  (Deðili)
        /* string kullaniciAdi = "Ertev";
         string sifre = "1234";
         Debug.Log(kullaniciAdi == "Ertev" && sifre == "1234");
        */
        /* string kullaniciAdi = "Ertev";
         string sifre = "1234";
         Debug.Log(kullaniciAdi == "Ertev1" || sifre == "12345");
          */

        /* int a = 5;
         int b = 10;
         Debug.Log(!(a == b));
        */

        //Tür Dönüþümleri(type Casting)
        /*float ondalikliSayi = 10 / 3f;
        Debug.Log(ondalikliSayi);
        Debug.Log((int)ondalikliSayi);
        */

        //karar yapýlarý
        /* int yas = 17;
         if (yas>=18)
         {
             Debug.Log("Yetiþkindir");
         }
         else
         {
             Debug.Log("yetiþkin deðildir");
         }
        */
        /* if (Puan<44)
         {
             Debug.Log("1");
         }
         else if (Puan<54)
         {
             Debug.Log("2");
         }
         else if (Puan<69)
         {
             Debug.Log("3");
         }
         else if (Puan<84)
         {
             Debug.Log(4);
         }
         else
         {
             Debug.Log(5);
         }
        */

        /*  int aradakiTutar = bagajKilo - 20;

          if (bagajKilo<=20)
          {
              Debug.Log("herhangi bir ücret ödemeniz gerekmiyor");
          }
          else
          {
              aradakiTutar *= 10;
              Debug.Log("Ödemeniz gereken tutar " + aradakiTutar + " TL");
          }*/

        //siwtch-case
        /*  switch (secim)
          {
              case "+":
                  sonuc = say1 + say2;
                  Debug.Log("sonuc: " + sonuc);
                  break;
              case "-":
                  sonuc = say1- say2;
                  Debug.Log("sonuc: " + sonuc);
                  break;
              case "/":
                  sonuc = say1 / say2;
                  Debug.Log("sonuc: " + sonuc);
                  break;
              case "*":
                  sonuc = say1 * say2;
                  Debug.Log("sonuc: " + sonuc);
                  break;
              default:
                  Debug.Log("hatalý bir giriþ yaptýnýz");
                  break;
          }
        */


        for (int i = 1; i <=10; i++)
        {
            Debug.Log(i+". Merhaba");
        }
























    }

    // sahne her güncellendiðinde çalýþýr (fps)
    void Update()
    {
       // Debug.Log("Ekrana mesaj verdiriyoruz daha geliþmiþ bir komut");
    }
}
