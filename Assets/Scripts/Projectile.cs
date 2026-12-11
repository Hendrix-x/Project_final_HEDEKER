using UnityEditor;
using UnityEngine;

/// <summary>
/// Fired by the player. Is launched forward once with a force, damages enemies,
/// ignores the player and coins, and is destroyed when it hits anything else
/// or when its lifetime runs out.
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private float launchForce = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float timerTick = 0.05f;
    [SerializeField] private int damage = 1;
    public Rigidbody Rbody;

    void Start()
    {
        // TODO: Launch the projectile forward one time using its Rigidbody and the launchForce variable.
        //       Hint: AddForce takes a ForceMode. Pick one that sets the speed instantly
        //       instead of pushing gradually over time.
        Rbody.AddForce(transform.forward * launchForce);

        // TODO: Make the projectile ignore the player's collider.
        //       Hint: Physics has a method that turns off collisions between two specific colliders.
        //Physics.IgnoreCollision(GameManager.GetInstance().GetPlayer().);

        // TODO: Destroy the projectile once the lifetime variable runs out.

    }

    void Update()
    {
        lifetime -= timerTick;
        if (lifetime <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // TODO: When the projectile hits an enemy, damage it using the damage variable.
        //       Hint: Coins use trigger colliders, so they never call OnCollisionEnter.
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            enemy.TakeHit(damage);
        }
        // TODO: Destroy the projectile when it hits anything.
        Destroy(gameObject);
    }
}
