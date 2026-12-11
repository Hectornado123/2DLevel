using UnityEngine;

public class PlatformMoveCheckpoints : MonoBehaviour
{
    public Transform[] moveSpot;
    public float speed = 0.5f;
    int i = 0;



    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, moveSpot[i].transform.position, speed);


        if (Vector2.Distance(transform.position, moveSpot[i].position) < 0.1f)
        {

            if (moveSpot[i] != moveSpot[moveSpot.Length - 1])
            {

                i++;
            }

            else
            {
                i = 0;
            }
        }
    }
}
