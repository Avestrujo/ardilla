using UnityEngine;

public class seis5 : MonoBehaviour
{
    public int[] puntajes = new int[100];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int i = 0;
        while (i <= puntajes.Length)
        {
            Debug.Log(i);

            i++;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
