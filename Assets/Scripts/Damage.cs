using UnityEngine;
using UnityEngine.SceneManagement;

public class Damage : MonoBehaviour
{
   
    public string nivel = "HAG_Etapa01";

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {

            CargarEscena();


        }
    }

    void CargarEscena()
    {
        SceneManager.LoadScene(nivel);
    }

}
