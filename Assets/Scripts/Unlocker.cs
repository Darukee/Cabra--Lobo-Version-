using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Unlocker : MonoBehaviour
{
    public static int house2 = 1, house3 = 1, house4 = 1, house5 = 1, house6 = 1, house7 = 1, house8 = 1;
    public Button b_house2, b_house3, b_house4, b_house5, b_house6, b_house7, b_house8;
    void Start()
    {
        /* PlayerPrefs.GetInt("house2", house2);
        PlayerPrefs.GetInt("house3", house3);
        PlayerPrefs.GetInt("house4", house4);
        PlayerPrefs.GetInt("house5", house5);
        PlayerPrefs.GetInt("house6", house6);
        PlayerPrefs.GetInt("house7", house7);
        PlayerPrefs.GetInt("house8", house8);
        Debug.Log("pegar playerprefs funcionando");
        */
        Check();
    }

    void Update()
    {
        
    }

    void Check()
    {
        if (house2 == 0)
        {
            Debug.Log("deveria funcionar");
            b_house2.interactable = true;
        }
        else b_house2.interactable = false;
        if (house3 == 0)
        {
            b_house3.interactable = true;
        }
        else b_house3.interactable = false;
        if (house4 == 0)
        {
            b_house4.interactable = true;
        }
        else b_house4.interactable = false;
        if (house5 == 0)
        {
            b_house5.interactable = true;
        }
        else b_house5.interactable = false;
        if (house6 == 0)
        {
            b_house6.interactable = true;
        }
        else b_house6.interactable = false;
        if (house7 == 0)
        {
            b_house7.interactable = true;
        }
        else b_house7.interactable = false;
        if (house8 == 0)
        {
            b_house8.interactable = true;
        }
        else b_house8.interactable = false;
    }
}
