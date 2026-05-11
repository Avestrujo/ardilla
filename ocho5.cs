using System.Collections.Generic;
using UnityEngine;

public class ocho5 : MonoBehaviour
{
    public List<string> enemigos = new List<string>() { "zombie", "esqueleto", "araña", "fantasma" };
    public List<int> VidaEnemigos = new List<int>() { 0, 10, 5,-10 };
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        //v[i] > 0
        int i = 0;

        while (i < VidaEnemigos.Count)
        {
            Debug.Log(enemigos[i] + " tiene " + VidaEnemigos[i] + " de vida");

            i++;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
