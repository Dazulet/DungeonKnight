using System;
using UnityEngine;

namespace DungeonKnight
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] PlayerStats stats;
        [SerializeField, Min(0.01f)] float blinkInterval = 0.08f;
        [SerializeField] SpriteRenderer body;
        [SerializeField] HitFlash hitFlash;
        [SerializeField] GameObject deathEffect;
        [SerializeField] GameObject damageParticles;
        [SerializeField, Min(1)] int reviveHearts = 1;
        [SerializeField, Min(0f)] float reviveInvulnerableTime = 2f;

        float invulnerableUntil;

        public int MaxHearts { get; private set; }
        public int Hearts { get; private set; }
        public bool IsAlive => Hearts > 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        public event Action<int, int> HeartsChanged;
        public event Action Damaged;
        public event Action Died;
        public event Action Revived;

        void Awake()
        {
            MaxHearts = RefCheck.Valid(this, stats, nameof(stats)) ? stats.maxHearts : 1;
            Hearts = MaxHearts;
            RefCheck.Valid(this, body, nameof(body));
        }

        void Start() => HeartsChanged?.Invoke(Hearts, MaxHearts);

        public bool TakeDamage(int amount)
        {
            if (!IsAlive || IsInvulnerable || amount <= 0) return false;
            Hearts = Mathf.Max(0, Hearts - amount);
            invulnerableUntil = Time.time + (stats != null ? stats.invulnerableTime : 0f);
            if (hitFlash != null) hitFlash.Flash();
            HeartsChanged?.Invoke(Hearts, MaxHearts);
            GameAudio.Play(SoundId.PlayerHurt);
            JuiceFx.Spawn(damageParticles, transform.position);
            HitStop.Trigger();
            Damaged?.Invoke();
            if (Hearts == 0) Die();
            return true;
        }

        void Die()
        {
            if (deathEffect != null) Instantiate(deathEffect, transform.position, Quaternion.identity);
            if (body != null) body.enabled = false;
            foreach (var c in GetComponentsInChildren<Collider2D>()) c.enabled = false;
            Died?.Invoke();
        }

        public bool Revive()
        {
            if (IsAlive) return false;
            Hearts = Mathf.Clamp(reviveHearts, 1, MaxHearts);
            invulnerableUntil = Time.time + reviveInvulnerableTime;
            if (body != null) body.enabled = true;
            foreach (var c in GetComponentsInChildren<Collider2D>(true)) c.enabled = true;
            HeartsChanged?.Invoke(Hearts, MaxHearts);
            Revived?.Invoke();
            return true;
        }

        void Update()
        {
            if (body == null || !IsAlive) return;
            body.enabled = !IsInvulnerable || Mathf.Repeat(Time.time, blinkInterval * 2f) > blinkInterval;
        }
    }
}
