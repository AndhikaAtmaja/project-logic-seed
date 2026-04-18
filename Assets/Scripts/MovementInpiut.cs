using UnityEngine;

public class MovementInput : MonoBehaviour
{
    [SerializeField] private MovementCharacter movementCharacter;
    [SerializeField] private CharacterAttack characterAttack;

    [Header("Key Bind")]
    [SerializeField] private KeyCode jumpKey;

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        movementCharacter.OnMovementCharacter(horizontalInput);

        if (Input.GetKeyDown(jumpKey))
        {
            Debug.Log("Player Input try to Jump");
            movementCharacter.OnJumpCharacter();
        }

        if (Input.GetButtonDown("Fire1"))
        {
            characterAttack.OnAttackCharacter();
        }
    }
}
