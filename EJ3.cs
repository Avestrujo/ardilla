using System.Collections.Generic;
using UnityEngine;

public class EJ3 : MonoBehaviour
{
    public List<string> nombres = new List<string>() { "A", "B", "C", "D", "E" };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        while (i < nombres.Count)
        {
            Debug.Log(nombres[i]);
            if (nombres[i] == "C")
            {
                Debug.Log("El elemento C se encuntra en la posición: " + i);
            }


            i++;
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
