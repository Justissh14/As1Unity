using UnityEngine;

public class NPCPatrol : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float waitTime = 1f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector3 _startPos;
    private bool _movingLeft = true;
    private bool _waiting = false;

    private void Start()
    {
        _startPos = transform.position;
    }

    private void Update()
    {
        if (_waiting) return;


        if (_movingLeft)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            spriteRenderer.flipX = false;
            if (transform.position.x <= _startPos.x - moveDistance)
                StartCoroutine(WaitAndSwitch());
        }
        else
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
            spriteRenderer.flipX = true;
            if (transform.position.x >= _startPos.x + moveDistance)
                StartCoroutine(WaitAndSwitch());
        }
    }

    private System.Collections.IEnumerator WaitAndSwitch()
    {
        _waiting = true;
        yield return new WaitForSeconds(waitTime);
        _movingLeft = !_movingLeft;
        _waiting = false;
    }
}
