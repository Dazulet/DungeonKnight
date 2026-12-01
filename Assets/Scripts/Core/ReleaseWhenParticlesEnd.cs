using UnityEngine;

namespace DungeonKnight
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ReleaseWhenParticlesEnd : MonoBehaviour
    {
        ParticleSystem particles;

        void Awake() => particles = GetComponent<ParticleSystem>();

        void LateUpdate()
        {
            if (!particles.IsAlive(true)) Pools.Despawn(gameObject);
        }
    }
}
