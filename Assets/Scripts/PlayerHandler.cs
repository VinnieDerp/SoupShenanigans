using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHandler : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpForce;
    private Rigidbody rb;
    private Vector3 movement;
    private bool isGrounded;
    public bool canCounterAttack = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnJump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnMove(InputValue value)
    {
        Vector2 movementVector = value.Get<Vector2>();
        movement = new Vector3(movementVector.x, 0.0f, movementVector.y);
    }

    void FixedUpdate()
    {
        rb.AddForce(movement * _speed, ForceMode.Force);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("CounterAttackPowerup"))
        {
            canCounterAttack = true;
            Destroy(other.gameObject);
            Debug.Log("Counter Attack Ready!");
        }

        else if (other.gameObject.CompareTag("BossProjectile"))
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                other.gameObject.GetComponent<BossHandler>().ReturnProjectile();
            }

            else
            {
                Debug.Log("Hit by Boss Projectile!");
                canCounterAttack = false;
            }
        }
    }
}
