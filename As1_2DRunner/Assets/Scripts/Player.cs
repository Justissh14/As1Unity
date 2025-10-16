using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TienPlayer : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private Transform _playerRotation;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioClip _PlayerDeath;
    [SerializeField] private AudioClip _JumpLand;
    [SerializeField] private float _groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask _groundLayer;


    private float _horizontalMovement;
    private bool _jumpPressed;
    private bool _isMoving;
    private bool _isGrounded;
    private bool _isAlive = true;
    private float _playerHealth = 100;
    private bool _wasGrounded = true;



    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(100);
        }
    }


    private void Start()
    {
        _isAlive = true;
        _isMoving = false;
    }

    void Update()
    {

        //Debug.Log(_playerRotation.rotation.y);

        _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, _groundCheckRadius, _groundLayer);

        if (!_wasGrounded && _isGrounded)
        {
            AudioManager.Instance.PlaySFX(_JumpLand, 0.5f);
        }

        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (_isGrounded)
            {
                _jumpPressed = true;
            }
        }

        
        _wasGrounded = _isGrounded;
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


        if (_jumpPressed && _isGrounded)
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
            AudioManager.Instance.PlaySFX(_PlayerDeath, 0.6f);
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
