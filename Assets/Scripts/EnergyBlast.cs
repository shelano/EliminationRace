
using UnityEngine;

public class EnergyBlast : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 3f;

    private PlayerController owner;
    private float direction;

    public void Initialize(
        PlayerController shooter,
        float attackDirection)
    {
        owner = shooter;
        direction = attackDirection;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(
            Vector2.right * direction * speed * Time.deltaTime
        );
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player != null && player != owner)
        {
            player.ReceiveAttack();
            Destroy(gameObject);
        }
    }
}
