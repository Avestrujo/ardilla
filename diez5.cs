using System.Collections.Generic;
using UnityEngine;

public class diez5 : MonoBehaviour
{
    public List<string> inventario = new List<string>() { "pan", "poción", "calabaza", "piñata", "carta", "espada", "lanza" };
    public List<int> Orden = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        while (i < Orden.Count)
        {
         Debug.Log(inventario[i] + " esta en el slot " + Orden[i] + " de tu inventario");
        
            i++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
