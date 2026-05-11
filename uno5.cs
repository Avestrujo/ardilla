using UnityEngine;

public class uno5 : MonoBehaviour
{
    public string[] enemigos = new string[] { "Caballero", "Arquero", "Gigante", "Dragón" };
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;

       
        while (i < enemigos.Length)
        {

            Debug.Log(enemigos[i]);
            
            if (enemigos[i] == "Dragón")
            {
                print("Se encontro al dragón en la posición: " + i);
            }
            else
            {
                Debug.Log("Buscando Dragón");
            }
            

            i++;

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
