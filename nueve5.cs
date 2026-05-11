using System.Collections.Generic;
using UnityEngine;

public class nueve5 : MonoBehaviour
{
    public List<string> items = new List<string>() { "Arco", "Pico", "Cadena", "Espada Legendaria", "Mazo" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string item = "Espada Legendaria";
        int i = 0;
        while (i < items.Count)
        {
           
            if (items[i] == item)
            {
                Debug.Log("Equipar Espada Legendaria?");
                break;
            }
            else
            {
                i++;
            }
                
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
