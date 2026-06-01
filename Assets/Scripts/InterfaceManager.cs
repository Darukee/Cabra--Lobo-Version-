using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InterfaceManager : MonoBehaviour
{
    public Sprite scene1, scene2, scene3, scene4;
    public GameObject Panel, creditsPanel;
    int whichScene;
    public Button Play, CreditsB, GetOut;
    private void Start()
    {
        creditsPanel.SetActive(false);
        Play.interactable = true;
        CreditsB.interactable = true;
        GetOut.interactable = true;
    }
    public void Fase1()
    {
        GameManager.currentLevelNumber = 1;
        Fase();
    }
    public void Fase2() 
    {
        GameManager.currentLevelNumber = 2;
        Fase();
    }
    public void Fase3()
    {
        GameManager.currentLevelNumber = 3;
        Fase();
    }
    public void Fase4()
    {
        GameManager.currentLevelNumber = 4;
        Fase();
    }
    public void Fase5()
    {
        GameManager.currentLevelNumber = 5;
        Fase();
    }
    public void Fase6()
    {
        GameManager.currentLevelNumber = 6;
        Fase();
    }
    public void Fase7()
    {
        GameManager.currentLevelNumber = 7;
        Fase();
    }
    public void Fase8()
    {
        GameManager.currentLevelNumber = 8;
        Fase();
    }
    public void Fase10()
    {
        GameManager.currentLevelNumber = 10;
        Fase();
    }
    public void Select()
    {
        GameManager.currentLevelNumber = -1;
        SceneManager.LoadScene("SelectFase", LoadSceneMode.Single);
    }
    public void Return()
    {
        GameManager.currentLevelNumber = 0;
        SceneManager.LoadScene("TitleScreen", LoadSceneMode.Single);
    }
    public void Fase()
    {
        GameManager.currentLevel = "Fase" + GameManager.currentLevelNumber;
        SceneManager.LoadScene("Fase" + GameManager.currentLevelNumber, LoadSceneMode.Single);
    }
    public void Next()
    {
        GameManager.currentLevelNumber++;
        Fase();
    }

    public void Tutorial()
    {
        SceneManager.LoadScene("Tutorial", LoadSceneMode.Single);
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

    public void Cutscene1()
    {
        SceneManager.LoadScene("Cutscene1", LoadSceneMode.Single);
        whichScene = 1;
    }

    public void Cutscene2()
    {
        SceneManager.LoadScene("Cutscene2", LoadSceneMode.Single);
    }
    public void Cutscene3()
    {
        SceneManager.LoadScene("Cutscene3", LoadSceneMode.Single);
    }
    public void Cutscene4()
    {
        SceneManager.LoadScene("Cutscene4", LoadSceneMode.Single);
    }
    public void ResetSettings()
    {
        Unlocker.house2 = 1;
        Unlocker.house3 = 1;
        Unlocker.house4 = 1;
        Unlocker.house5 = 1;
        Unlocker.house6 = 1;
        Unlocker.house7 = 1;
        Unlocker.house8 = 1;
    }

    public void SetSettings()
    {
        Unlocker.house2 = 0;
        Unlocker.house3 = 0;
        Unlocker.house4 = 0;
        Unlocker.house5 = 0;
        Unlocker.house6 = 0;
        Unlocker.house7 = 0;
        Unlocker.house8 = 0;
    }

    public void Special()
    {
        if (whichScene == 0)
        {
            whichScene = 1;
            Panel.GetComponent<Image>().sprite = scene2;
        }
        else if (whichScene == 1)
        {
            whichScene = 2;
            Panel.GetComponent<Image>().sprite = scene3;
        }
        else if (whichScene == 2)
        {
            whichScene = 3;
            Panel.GetComponent<Image>().sprite = scene4;
        }
        else if (whichScene == 3)
        {
            whichScene = 0;
            Fase1();
        }
    }
}
