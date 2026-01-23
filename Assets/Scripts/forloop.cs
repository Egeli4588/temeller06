using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class forloop : MonoBehaviour
{
    void Start()
    {
        // Parent altýndaki çocuk sayýsýný al
        int childCount = transform.childCount;

        // FOR DÖNGÜSÜ
        for (int i = 0; i < childCount; i++)
        {
            // i. çocuðu al
            GameObject cube = transform.GetChild(i).gameObject;

            // Renderer bileþenine ulaþ
            Renderer rend = cube.GetComponent<Renderer>();

            // Küplerin rengini kýrmýzý yap
            rend.material.color = Color.red;

            // Konsola bilgi yazdýr
            Debug.Log(i + ". küp renklendirildi");
        }
    }
}
