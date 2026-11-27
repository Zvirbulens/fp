using UnityEngine;

public class teleport : MonoBehaviour
{

    public Transform TP_spot;

    public Transform death_1;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Teleport"))
        {
            transform.position = TP_spot.position;
        }
        if (other.CompareTag("Death_1"))
        {
            transform.position = death_1.position;
        }
    }
}
