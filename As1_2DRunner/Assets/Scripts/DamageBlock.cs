using UnityEngine;

public class DamageBlock : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _collider2D ;
    [SerializeField] private GameObject _playerRef;

    private bool touched = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        renderer.enabled = false;

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (!touched && collision.gameObject.CompareTag("Player"))
        {
            touched = true; 
            Debug.Log("Tile touched by player!");
            _playerRef.GetComponent<TienPlayer>().TakeDamage(100);


        }
    }

    


}




