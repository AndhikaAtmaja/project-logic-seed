using UnityEngine;

public class CharacterAttack : MonoBehaviour
{
    [Header("Character Attack Settings")]
    [SerializeField] private GameObject prefabProjectile;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform containerProjectile;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip attackSound;

    public void OnAttackCharacter()
    {
        Debug.Log("Player Try to Shoot");

        Instantiate(prefabProjectile, spawnPoint.position, Quaternion.identity, containerProjectile);

        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }
}
