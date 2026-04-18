using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speedProjectile;

    private void Update()
    {
        transform.Translate(Vector2.right * speedProjectile * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Projectile hit the {collision.gameObject.name}");

        if (collision.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
