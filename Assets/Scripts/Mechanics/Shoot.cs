using System;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    private SpriteRenderer sr;

    [SerializeField] private Vector2 initShotVelocity = new Vector2(5, 5);
    [SerializeField] private Transform spawnPointLeft;
    [SerializeField] private Transform spawnPointRight;
    [SerializeField] private Projectile projectilePrefab;

    public Action<Vector2> OnShotFired;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (initShotVelocity == Vector2.zero)
        {
            initShotVelocity = new Vector2(5, 5);
            Debug.LogWarning("Shoot: InitShotVelocity not defined - using default.");
        }

        if (spawnPointLeft == null || spawnPointRight == null || projectilePrefab == null)
        {
            Debug.LogError("Shoot: Missing spawn point or projectile prefab!");
        }
    }

    public void Fire()
    {
        if (spawnPointLeft == null || spawnPointRight == null || projectilePrefab == null)
        {
            Debug.LogError("Shoot: Cannot fire. Missing references!");
            return;
        }

        Vector2 direction = sr.flipX ? Vector2.left : Vector2.right;

        Transform spawnPoint = sr.flipX ? spawnPointLeft : spawnPointRight;

        Vector2 velocity = new Vector2(
            initShotVelocity.x * direction.x,
            initShotVelocity.y
        );

        Quaternion rotation = sr.flipX ? Quaternion.Euler(0f, 0f, 180f) : Quaternion.identity;

        Projectile curProjectile = Instantiate(projectilePrefab, spawnPoint.position, rotation);

        curProjectile.SetVelocity(velocity);

        OnShotFired?.Invoke(velocity);
    }
}
