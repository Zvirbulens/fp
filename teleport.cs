using UnityEngine;
using UnityEngine.SceneManagement;

public class teleport : MonoBehaviour
{

    public Transform TP_spot;

    public Transform death_1;
    public Transform portal_A;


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
        if (other.CompareTag("Portal_A"))
        {
          //  transform.position = portal_A.position;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}

