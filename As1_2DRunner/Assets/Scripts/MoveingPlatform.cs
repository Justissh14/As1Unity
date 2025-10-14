using UnityEngine;

public class MoveingPlatform : MonoBehaviour
{

    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _distance = 5f;
    [SerializeField] private int _direction = 1;

    private Vector3 _startPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
    {
        _startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float movement = Mathf.PingPong(Time.time * _speed, _distance * 2) - _distance;
        transform.position = _startPos + Vector3.right * movement * _direction;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.parent = transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.parent = null;
        }
    }
}
