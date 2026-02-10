using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;
    
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
                gameManager.OnTargetHit(collision.gameObject);

            Destroy(gameObject);
        }
    }
}
