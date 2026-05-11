using System.Collections.Generic;
using UnityEngine;

public class dos5 : MonoBehaviour
{
    List<string> inventario = new List<string>() { "espada", "arco", "bombas", "poción", "varita" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        
        while (i < inventario.Count)
        {
            Debug.Log(inventario[i]);
            i++;

        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
