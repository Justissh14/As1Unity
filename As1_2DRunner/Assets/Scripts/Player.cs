using UnityEngine;
using UnityEngine.InputSystem;

public class TienPlayer : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private Transform _playerRotation;
    //[SerializeField] private Animator _animator;

    private float _horizontalMovement;
    private bool _jumpPressed;
    private bool _isMoving;
    private bool _isGrounded;


    void OnCollisionEnter2D(Collision2D collision)
    {
        // Only set grounded if touching something below
        if (collision.contacts[0].normal.y > 0.5f)
            _isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        _isGrounded = false;
    }


    private void Start()
    {
        
        _isMoving = false;
    }

    void Update()
    {

        //Debug.Log(_playerRotation.rotation.y);


        // Jump input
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

        // Optional: Animations (commented)
        /*
        bool isMoving = _horizontalMovement != 0;
        _animator.SetBool("isMoving", isMoving);
        */
    }

    // Input System callback for horizontal movement
    public void OnMove(InputValue value)
    {

        ResetAnimDirection();
        _isMoving = (value.Get<Vector2>() != Vector2.zero);

        if (_isMoving)
        {
            //_animator.SetLayerWeight(1, 1);

            if (value.Get<Vector2>().x != 0)
            {

                if (value.Get<Vector2>().x < 0)
                {
                    //_animator.SetBool("Left", true);
                    _playerRotation.rotation = Quaternion.Euler(0, 180, 0);
                }
                else
                {
                    //_animator.SetBool("Right", true);
                    _playerRotation.rotation = Quaternion.Euler(0, 0, 0);
                }

            }
            else
            {
                if (value.Get<Vector2>().y < 0)
                {
                    //_animator.SetBool("Forward", true);
                }
                else
                {
                    //_animator.SetBool("Backward", true);
                }


            }


        }
        else
        {

            //_animator.SetLayerWeight(1, 0);
            //_animator.SetLayerWeight(2, 0);

        }


        _horizontalMovement = value.Get<Vector2>().x;

       
    }

    private void ResetAnimDirection()
    {
        // Reset all direction booleans
        // _animator.SetBool("Left", false);
        // _animator.SetBool("Right", false);
        // _animator.SetBool("Forward", false);
        // _animator.SetBool("Backward", false);
    }
}
