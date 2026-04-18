using UnityEngine;
using UnityEngine.UIElements;

public class MovementCharacter : MonoBehaviour
{
    private Rigidbody2D _rb2d;
    public float speed;

    [Header("Jump Character Config")]
    [SerializeField] private Transform groundPosition;
    [SerializeField] private float radiusGroundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGround;

    private void Start()
    {
        _rb2d = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        isGround = Physics2D.OverlapCircle(groundPosition.position, radiusGroundCheck, groundLayer);
    }

    public void OnMovementCharacter(float dirX)
    {
        Debug.Log("Received Horizontal Input: " + dirX);
        _rb2d.AddForce(new Vector2(dirX * speed, 0f)); // Example force to move the character
        // Here you can add code to move the character based on the horizontal input
    }

    public void OnJumpCharacter()
    {
        if (isGround)
        {
            Debug.Log("Character Try to Jump");

            _rb2d.AddForce(Vector2.up * jumpForce);
        }
    }
}
