using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuONLY : MonoBehaviour
{
    public Button Play, CreditsB, GetOut;
    public GameObject creditsPanel;
    void Start()
    {
        creditsPanel.SetActive(false);
        Play.interactable = true;
        CreditsB.interactable = true;
        GetOut.interactable = true;
    }
    public void Credits()
    {
        //SceneManager.LoadScene("Credits", LoadSceneMode.Single);
        creditsPanel.SetActive(true);
        Play.interactable = false;
        CreditsB.interactable = false;
        GetOut.interactable = false;
    }
    public void CloseCredits()
    {
        //SceneManager.LoadScene("Credits", LoadSceneMode.Single);
        creditsPanel.SetActive(false);
        Play.interactable = true;
        CreditsB.interactable = true;
        GetOut.interactable = true;
    }
}
