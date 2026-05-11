using System.Collections.Generic;
using UnityEngine;

public class EjemploWhile : MonoBehaviour
{
    public int count = 10;
    public bool IsValid = false;
    public List<string> nombres = new List<string>() { "A", "B", "C", "D", "E" };
    
    void Start()
    {
        Debug.Log(nombres[nombres.Count - 1]);
        int i = 0;

        while (i < nombres.Count)
        { 
          Debug.Log ("El elemento en la posición: " + i + "Tiene valor " + nombres[i]);
            i++;
        }

      //while (count > 0)
        {
            //Debug.Log("cuenta regresiva: " + count);
            //count--;//
        }
      //while (IsValid == false)
        {
            //Debug.Log("Se ha logrado verificar al jugador");
            //IsValid = true;//
        }

        while(i <= count)
        {
            if(i % 2 == 0)
            {
                Debug.Log("El valor " + i + " es par");
            }
            else
            {
                Debug.Log("El valor " + i + " es impar");
            }
            i++;

        }


    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
