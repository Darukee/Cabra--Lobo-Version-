using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    //Game related
    public static int bloodLust, numSteps, bloodLustMax, currentLevelNumber, farmerSprite;
    public TextMeshProUGUI textSteps, textBlood;
    public static string currentLevel;
    public LayerMask wallLayer;
    public GameObject gameOver, winPanel, minus, farmer, fazendeiro;
    Vector3 position, position2;
    Animator anim;
    float ang;
    public Sprite farmerUp, farmerDown, farmerLeft, farmerRight, gameOver_horse, gameOver_frog, gameOver_steps, gameOver_farmer, minus2, minus1, plus1;
    public SpriteRenderer loboRender, minusRender;
    public static bool allowMinusOne;
    public Button Return;

    //Cabra related
    public static bool moveBlock; //controla se o jogador pode ou não se mover
    public static float moveDistance = 2.55f, checkRadius = 0.05f;

    //Audio
    [Header("AudioSource")]
    [SerializeField] AudioSource audioSource;
    [Header("AudioClip")]
    [SerializeField] AudioClip steps, error, s_frog, s_horse, s_wolf, s_gameOver, s_grass, win;

    void Start()
    {
        bloodLust = 0;
        moveBlock = false;
        Fases();
        textSteps.text = "" + numSteps;
        gameOver.SetActive(false);
        winPanel.SetActive(false);
        Return.interactable = true;
        position = new Vector3(13f, 7.3f);
        position2 = new Vector3(7.2f, 7.3f);
        anim = minus.GetComponent<Animator>();
    }
    void Update()
    {
        if (GrassScript2.grassTouched)
        {
            MinusTwo();
            audioSource.clip = s_grass;
            audioSource.Play();
            textSteps.text = "" + numSteps;
            GrassScript2.grassTouched = false;

            if (numSteps <= 0)
            {
                numSteps = 0;
                textSteps.text = "" + numSteps;
                audioSource.clip = s_gameOver;
                audioSource.Play();
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && !moveBlock)
        {
            Reset();
        }

        Interface();
        WinVerifier();

        if (!moveBlock)
        {
            Move();
        }

        if (CheckCollision.moveFarmer)
        {
            FarmerAction();
            CheckCollision.moveFarmer = false;
        }

        DebugMode();
    }

    public void DebugMode()
    {
        if (Input.GetKeyDown(KeyCode.Equals))
        {
            Unlocker.house2 = 0;
            Unlocker.house3 = 0;
            Unlocker.house4 = 0;
            Unlocker.house5 = 0;
            Unlocker.house6 = 0;
            Unlocker.house7 = 0;
            Unlocker.house8 = 0;
        }
        if (Input.GetKeyDown(KeyCode.Minus))
        {
            Unlocker.house2 = 1;
            Unlocker.house3 = 1;
            Unlocker.house4 = 1;
            Unlocker.house5 = 1;
            Unlocker.house6 = 1;
            Unlocker.house7 = 1;
            Unlocker.house8 = 1;
        }
    }
    public void Reset()
    {
        currentLevel = "Fase" + currentLevelNumber;
        SceneManager.LoadScene("Fase" + currentLevelNumber, LoadSceneMode.Single);
        moveBlock = false;
    }

    public void GameOver() //todos os tipos de game over diferentes que o jogador pode conseguir, possivelmente virá a ser um switch case
    {
        gameOver.SetActive(true);

    }
    public void Win() //menu que aparece quando o jogador ganha e a situação para isso acontecer
    {
        if (bloodLust == bloodLustMax)
        {
            moveBlock = true;
            winPanel.SetActive(true);
            Return.interactable = false;

            if (currentLevelNumber == 1)
            {
                Unlocker.house2 = 0;
                Debug.Log("if funcionando");
                //PlayerPrefs.SetInt("house2", Unlocker.house2);
            }
            if (currentLevelNumber == 2)
            {
                Unlocker.house3 = 0;
                //PlayerPrefs.SetInt("house3", Unlocker.house3);
            }
            if (currentLevelNumber == 3)
            {
                Unlocker.house4 = 0;
                //PlayerPrefs.SetInt("house4", Unlocker.house4);
            }
            if (currentLevelNumber == 4)
            {
                Unlocker.house5 = 0;
                //PlayerPrefs.SetInt("house5", Unlocker.house5);
            }
            if (currentLevelNumber == 5)
            {
                Unlocker.house6 = 0;
                //PlayerPrefs.SetInt("house6", Unlocker.house6);
            }
            if (currentLevelNumber == 6)
            {
                Unlocker.house7 = 0;
                //PlayerPrefs.SetInt("house7", Unlocker.house7);
            }
            if (currentLevelNumber == 7)
            {
                Unlocker.house8 = 0;
                //PlayerPrefs.SetInt("house8", Unlocker.house8);
            }

        }
    }
    void Fases() //Switch case que será utilizado para determinar a fase
    {
        switch (currentLevel)
        {
            case "Fase1":
                numSteps = 8;
                bloodLustMax = 1;
                break;
            case "Fase2":
                numSteps = 12;
                bloodLustMax = 1;
                farmerSprite = 3;
                break;
            case "Fase3":
                numSteps = 16;
                bloodLustMax = 1;
                farmerSprite = 3;
                break;
            case "Fase4":
                numSteps = 15;
                bloodLustMax = 1;
                farmerSprite = 1;
                break;
            case "Fase5":
                numSteps = 15;
                bloodLustMax = 1;
                farmerSprite = 3;
                break;
            case "Fase6":
                numSteps = 12;
                bloodLustMax = 1;
                farmerSprite = 3;
                break;
            case "Fase7":
                numSteps = 19;
                bloodLustMax = 2;
                farmerSprite = 3;
                break;
            case "Fase8":
                numSteps = 16;
                bloodLustMax = 3;
                farmerSprite = 3;
                break;

            case "Fase10":
                numSteps = 50;
                bloodLustMax = 1;
                break;

        }
    }
    void TryMove(Vector2 direction) //ações que ocorrem quando o personagem tenta se mover
    {
        Vector2 currentPos = transform.position;
        Vector2 targetPos = currentPos + direction * moveDistance;

        Collider2D hit = Physics2D.OverlapCircle(targetPos, checkRadius, wallLayer); //esse código checa se há paredes por perto e impede que o personagem se mova em direção a uma

        FarmerAction();

        if (hit == null) //caso não haja parede, o personagem se move
        {
            transform.position = targetPos;
            numSteps--;
            audioSource.clip = steps;
            audioSource.Play();
            MinusOne();
        }
        else //caso haja parede, o número de passos desce mas o personagem não se move
        {
            numSteps--;
            audioSource.clip = error;
            audioSource.Play();
            MinusOne();
        }

        if (numSteps <= 0 && !moveBlock) //se acabarem o número de passos, o jogador dá game over
        {
            numSteps = 0;
            textSteps.text = "" + numSteps;
            audioSource.clip = s_gameOver;
            audioSource.Play();
            gameOver.GetComponent<Image>().sprite = gameOver_steps;
            GameOver();
            moveBlock = true;
        }
        else
        {
            //Debug.Log("Número de passos: " + GameManager.numSteps); //atualiza o número de passos na interface
            textSteps.text = "" + numSteps;
        }
    }
    void MinusOne() //código longe de otimzado: instancias permanecem na cena
    {
        allowMinusOne = false;
        if (!allowMinusOne)
        {
            minusRender.sprite = minus1;
            Instantiate(minus, position, transform.rotation);
            anim.SetTrigger("Play");
        }
        allowMinusOne = true;

    }
    void PlusOne() //código longe de otimzado: instancias permanecem na cena
    {
            minusRender.sprite = plus1;
            Instantiate(minus, position2, transform.rotation);
            anim.SetTrigger("Play");

    }
    void MinusTwo()
    {
        minusRender.sprite = minus2;
        Instantiate(minus, position, transform.rotation);
        anim.SetTrigger("Play");
        allowMinusOne = true;
    }
    void Move()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
            TryMove(Vector2.up);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            TryMove(Vector2.down);
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            TryMove(Vector2.left);
            loboRender.flipX = true;
        }
            
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            TryMove(Vector2.right);
                loboRender.flipX = false;
        }
    }

    void Interface()
    {
        textBlood.text = bloodLust + "/" + bloodLustMax;
    }

    void FarmerAction()
    {
        ang -= 90f;
        farmer.transform.rotation = Quaternion.Euler(0, 0, ang);
        farmerSprite++;
        FarmerDirection();
    }

    void WinVerifier()
    {
        if (bloodLust != bloodLustMax)
        {
            if (AnimalScript.deadAnimal)
            {
                bloodLust++;
                PlusOne();
                AnimalScript.deadAnimal = false;

                if (bloodLust == bloodLustMax)
                {
                    audioSource.clip = win;
                    audioSource.Play();
                    Win();
                }
                else
                {
                    if (!moveBlock)
                        {
                        audioSource.clip = s_wolf;
                        audioSource.Play();
                    }

                }
            }
        }
    }

    void FarmerDirection()
    {
        if (farmerSprite == 0)
        {
            fazendeiro.GetComponent<SpriteRenderer>().sprite = farmerUp;
        }
        else if (farmerSprite == 1)
        {
            fazendeiro.GetComponent<SpriteRenderer>().sprite = farmerLeft;
        }
        else if (farmerSprite == 2)
        {
            fazendeiro.GetComponent<SpriteRenderer>().sprite = farmerDown;
        }
        else if (farmerSprite == 3)
        {
            fazendeiro.GetComponent<SpriteRenderer>().sprite = farmerRight;
        }
        else if (farmerSprite >= 4)
        {
            farmerSprite = 0;
            fazendeiro.GetComponent<SpriteRenderer>().sprite = farmerUp;
        }
    }

    void OnTrigger()
    {
        GameOver();
        moveBlock = true;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag.Equals("DeathByFrog"))
        {
            audioSource.clip = s_frog;
            gameOver.GetComponent<Image>().sprite = gameOver_frog;
            audioSource.Play();
            OnTrigger();
            
        }
        if (col.gameObject.tag.Equals("DeathByHorse"))
        {
            audioSource.clip = s_horse;
            gameOver.GetComponent<Image>().sprite = gameOver_horse;
            audioSource.Play();
            OnTrigger();
        }
        if (col.gameObject.tag.Equals("DeathByFarmer"))
        {
            gameOver.GetComponent<Image>().sprite = gameOver_farmer;
            audioSource.clip = s_gameOver;
            audioSource.Play();
            OnTrigger();
        }
    }

}
