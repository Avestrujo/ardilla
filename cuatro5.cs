using System.Collections.Generic;
using UnityEngine;

public class cuatro5 : MonoBehaviour
{
    public string contraseña = "admin";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        
        do
        {
            Debug.Log("ingresar contraseña");
            
            if(contraseña == "admin")
            {
                Debug.Log("contraseña correcta");
                break;
            }
            else
            {
                Debug.Log("contraseña incorrecta");
            }
            
          
            i++;
        }
        while (i < 10);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
