using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    [Header("AudioSource")]
    [SerializeField] AudioSource audioSource;
    [Header("AudioClip")]
    [SerializeField] AudioClip mainMenu, mainMusic;

    public static AudioManager instance;
    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
   
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (GameManager.currentLevelNumber == 0)
        {
            if (audioSource.clip != mainMenu)
            {
                audioSource.clip = mainMenu;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.clip != mainMusic)
            {
                audioSource.clip = mainMusic;
                audioSource.Play();
            }
        }
    }
}
