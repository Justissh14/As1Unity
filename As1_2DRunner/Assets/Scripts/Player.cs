using UnityEngine;
using UnityEngine.InputSystem;

public class TienPlayer : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private Transform _playerRotation;
    [SerializeField] private Animator _animator;


    private float _horizontalMovement;
    private bool _jumpPressed;
    private bool _isMoving;
    private bool _isGrounded;
    private bool _isAlive = true;
    private float _playerHealth = 100;
    


    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(100);
        }

        if (collision.contacts[0].normal.y > 0.5f)
            _isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        _isGrounded = false;
    }


    private void Start()
    {
        _isAlive = true;
        _isMoving = false;
    }

    void Update()
    {

        //Debug.Log(_playerRotation.rotation.y);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _jumpPressed = true;
        }
    }

    void LateUpdate()
    {
        Vector3 camPos = Camera.main.transform.position;
        camPos.x = transform.position.x + 3f;
        camPos.y = transform.position.y;
        Camera.main.transform.position = camPos;
    }

    void FixedUpdate()
    {
        
        _rigidbody2D.linearVelocity = new Vector2(_horizontalMovement * _moveSpeed, _rigidbody2D.linearVelocity.y);

        
        if (_jumpPressed)
        {
            _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, _jumpForce);
            _jumpPressed = false;
        }

        
    }


    public void OnMove(InputValue value)
    {
        ResetAnimDirection();
        _horizontalMovement = value.Get<Vector2>().x;
        _isMoving = (_horizontalMovement != 0); 

        if (_isMoving)
        {
            _animator.SetBool("Running", true);

            
            if (_horizontalMovement < 0)
                _playerRotation.rotation = Quaternion.Euler(0, 180, 0);
            else
                _playerRotation.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            _animator.SetBool("Idle", true);
            
            _animator.SetBool("Running", false);
        }
    }


    private void ResetAnimDirection()
    {

        _animator.SetBool("Idle", false);
        _animator.SetBool("Running", false);
    }

    public void TakeDamage(float damage)
    {
        if (!_isAlive) return;
        _playerHealth -= damage;
        
        if (_playerHealth <= 0)
        {
            Death();
        }
    }


    private void Death()
    {
        Debug.Log("Player Died");
        _isAlive = false;
        gameObject.SetActive(false);
        GameManager.Instance.GameOver();
    }


   


}
