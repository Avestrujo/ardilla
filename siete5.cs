using UnityEngine;

public class siete5 : MonoBehaviour
{
    public int[] daño = new int[20];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        while(i <= daño.Length)
        {
            Debug.Log(i);
            
            if (i == daño.Length)
            {
                Debug.Log((i * (i + 1)) / 2);
            }

            i++;
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
