using UnityEngine;

public class Gravity: MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                // 1. Invierte la gravedad
                rb.gravityScale *= -1f;

                // 2. Voltea visualmente al personaje en el eje Y sin girar sus ejes X
                Vector3 scale = other.transform.localScale;
                scale.y *= -1f;
                other.transform.localScale = scale;
            }
        }
    }
}