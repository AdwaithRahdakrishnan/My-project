
using UnityEngine;
using TMPro;

public class ScoreObj : MonoBehaviour
{
    [Header("Score")]
    public TextMeshProUGUI score;
    private int scoreValue = 0;

    [Header("Particle Effect")]
    public ParticleSystem collisionParticle;

    private void Start()
    {
        UpdateScoreUI();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Increase score
            scoreValue++;

            // Update UI
            UpdateScoreUI();

            // Play particle effect
            if (collisionParticle != null)
            {
                collisionParticle.Play();
            }
        }
    }
    //hello

    private void UpdateScoreUI()
    {
        if (score != null)
        {
            score.text = "SCOREEEEE: " + scoreValue;
        }
        Debug.Log("meoww");
    }
}
