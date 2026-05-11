using System.Collections.Generic;
using UnityEngine;

public class cinco5 : MonoBehaviour
{
    public List<string> pociones = new List<string>() { "poción de vida pequeña", "poción de vida media", "poción de vida grande", "poción de regeneración", "poción de energía" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        while (i < pociones.Count)
        {
            Debug.Log(pociones[i]);
            i++;
        }
        if (i >= pociones.Count)
        {
            Debug.Log("Hay: " + i + " pociones");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
