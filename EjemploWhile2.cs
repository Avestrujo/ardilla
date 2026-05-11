using UnityEngine;

public class EjemploWhile2 : MonoBehaviour
{ // hola
    public string[] nombres = new string[] { "A", "B", "C", "D", "E" }; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(nombres[nombres.Length - 1]);
        int i = 0;
        
        while (i < nombres.Length)
        {
            Debug.Log("El elemento en la posición: " + i + "Tiene valor: " + nombres[i]);
            i++;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
