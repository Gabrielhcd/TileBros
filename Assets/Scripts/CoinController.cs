using UnityEngine;

public class CoinController : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX;
    [SerializeField] int coinScoreValue = 100;
    string playerTag = "Player";
    bool bWasCollected = false;

    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag) && !bWasCollected)
        {
            bWasCollected = true;
            AudioSource.PlayClipAtPoint(coinPickupSFX, transform.position);
            FindAnyObjectByType<GameSession>().PlayerScore(coinScoreValue);
            Destroy(gameObject);
        }
    }
}
