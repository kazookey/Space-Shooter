using UnityEngine;

public class EnemyHealth : MonoBehaviour

{
    public AudioClip explode;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            Destroy(other.gameObject);

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddScore(100);
                AudioSource.PlayClipAtPoint(explode, transform.position);
            }

            Destroy(gameObject);
        }
    }
}
