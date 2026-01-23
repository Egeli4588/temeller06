using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objectSelector : MonoBehaviour
{
    public GameObject obj1;
    public GameObject obj2;
    public GameObject obj3;

    private int selectedIndex = 1;

    void Start()
    {
        SelectObject(selectedIndex);
    }

    void Update()
    {
        // Klavye ile seçim (1 - 2 - 3)
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedIndex = 1;
            SelectObject(selectedIndex);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedIndex = 2;
            SelectObject(selectedIndex);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedIndex = 3;
            SelectObject(selectedIndex);
        }
    }

    void SelectObject(int index)
    {
        // Önce hepsini pasif hale getir
        obj1.SetActive(false);
        obj2.SetActive(false);
        obj3.SetActive(false);

        // Switch-Case ile seçimi yap
        switch (index)
        {
            case 1:
                obj1.SetActive(true);
                Debug.Log("1. obje seçildi");
                break;

            case 2:
                obj2.SetActive(true);
                Debug.Log("2. obje seçildi");
                break;

            case 3:
                obj3.SetActive(true);
                Debug.Log("3. obje seçildi");
                break;

            default:
                Debug.LogWarning("Geçersiz seçim");
                break;
        }
    }
}
