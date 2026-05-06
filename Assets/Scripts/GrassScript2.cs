using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrassScript2 : MonoBehaviour
{
    public static bool grassTouched;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D col) //código entre a interação do lobo e do animal matado e com a fase
    {
        if (col.gameObject.tag.Equals("Lobo"))
        {
            Debug.Log("Encostou no Lobo!");
            GameManager.numSteps--;
            grassTouched = true;
            GameManager.allowMinusOne = true;

        }
    }
}
