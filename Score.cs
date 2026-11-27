using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public Text txtElement;
    public int score = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fruit"))
        {
            Destroy(other.gameObject);
            score += 1;
        }
    }

    private void Update()
    {
        txtElement.text = "Score: " + score.ToString();
    }
    
}
