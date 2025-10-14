using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class DissapearOnTouch : MonoBehaviour
{

    [SerializeField] private float delay = 1f;

    private bool _isTriggered = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        Debug.Log("Triggered");

        if (!_isTriggered && collision.gameObject.CompareTag("Player"))
        {
            _isTriggered = true;
            StartCoroutine(DissapearAfterDelay());

        }
    }
    
    private System.Collections.IEnumerator DissapearAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
        //Debug.Log("Object dissapeared");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    { 

    }

               
   

    // Update is called once per frame
    void Update()
    {
        
    }
}
