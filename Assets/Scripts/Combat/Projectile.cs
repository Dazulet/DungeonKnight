using UnityEngine;

namespace DungeonKnight
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] GameObject hitEffect;

        Rigidbody2D rb;
        Vector2 direction = Vector2.right;
        int damage;
        float knockback;
        float lifeLeft;
        bool spent;

        void Awake() => rb = GetComponent<Rigidbody2D>();

        void OnEnable()
        {
            spent = false;
            lifeLeft = float.MaxValue;
        }

        void OnDisable()
        {
            if (rb != null) rb.SetVelocity(Vector2.zero);
        }

        void Update()
        {
            if (spent) return;
            lifeLeft -= Time.deltaTime;
            if (lifeLeft <= 0f)
            {
                spent = true;
                Pools.Despawn(gameObject);
            }
        }

        public void Launch(Vector2 dir, float speed, int boltDamage, float lifetime, float boltKnockback)
        {
            damage = boltDamage;
            knockback = boltKnockback;
            direction = dir.sqrMagnitude > 0f ? dir.normalized : Vector2.right;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            rb.SetVelocity(direction * speed);
            lifeLeft = lifetime;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (spent) return;
            int layer = other.gameObject.layer;
            if (layer == GameLayers.Enemy)
            {
                var enemy = other.GetComponentInParent<EnemyHealth>();
                if (enemy == null || !enemy.IsAlive) return;
                enemy.TakeDamage(damage, direction * knockback);
                Break();
            }
            else if (layer == GameLayers.Obstacle)
            {
                Break();
            }
        }

        void Break()
        {
            spent = true;
            Pools.Spawn(hitEffect, transform.position, Quaternion.identity);
            Pools.Despawn(gameObject);
        }
    }
}
