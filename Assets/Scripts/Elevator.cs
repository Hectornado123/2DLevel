using UnityEngine;

public class Elevator : MonoBehaviour
{
    float velocidad = 2;


    
    void Update()
    {
        if (transform.position.y > 0.3)
        {
            velocidad = -velocidad;
        }
        transform.Translate(0, velocidad * Time.deltaTime, 0);
        if (transform.position.y < -1.87)
        {
            velocidad = -velocidad;
        }
        transform.Translate(0, velocidad * Time.deltaTime, 0);
    }
}
