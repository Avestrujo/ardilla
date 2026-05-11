using UnityEngine;

public class tres5 : MonoBehaviour
{ 
    public int monedas = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        while (monedas <= 100)
        {
          if (monedas == 100)
          {
                print("Tienes " + monedas + " monedas");
          }
            monedas++;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
