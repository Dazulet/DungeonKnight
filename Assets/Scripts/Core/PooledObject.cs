using UnityEngine;

namespace DungeonKnight
{
    public class PooledObject : MonoBehaviour
    {
        public PrefabPool Owner { get; internal set; }
        public bool InPool { get; internal set; }
        public ParticleSystem Particles { get; internal set; }
    }
}
