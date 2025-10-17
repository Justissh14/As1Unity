using UnityEngine;

public class PlayerFeet : MonoBehaviour
{
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private AudioClip SlimeDeath;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            FindAnyObjectByType<CounterUIManager>().AddKill(1);
            AudioManager.Instance.PlaySFX(SlimeDeath,1);

            Vector2 vel = playerRigidbody.linearVelocity;
            vel.y = bounceForce; 
            playerRigidbody.linearVelocity = vel;
        }
    }

}
