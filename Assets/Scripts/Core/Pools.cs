using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonKnight
{
    public static class Pools
    {
        public const int DefaultCapacity = 8;
        public const int MaxSize = 64;

        static readonly Dictionary<GameObject, PrefabPool> pools = new Dictionary<GameObject, PrefabPool>();
        static PoolRoot root;

        public static bool Enabled { get; set; } = true;

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;
            if (!Enabled) return Object.Instantiate(prefab, position, rotation);
            return For(prefab).Get(position, rotation);
        }

        public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
        {
            if (prefab == null) return null;
            GameObject instance = Spawn(prefab.gameObject, position, rotation);
            return instance != null ? instance.GetComponent<T>() : null;
        }

        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;
            if (instance.TryGetComponent(out PooledObject pooled) && pooled.Owner != null) pooled.Owner.Release(pooled);
            else Object.Destroy(instance);
        }

        public static void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null || !Enabled) return;
            For(prefab).Prewarm(count);
        }

        public static PrefabPool Find(GameObject prefab) =>
            prefab != null && pools.TryGetValue(prefab, out PrefabPool pool) ? pool : null;

        public static int PoolCount => pools.Count;

        static PrefabPool For(GameObject prefab)
        {
            if (pools.TryGetValue(prefab, out PrefabPool pool)) return pool;
            if (root == null)
            {
                var go = new GameObject("Pools");
                root = go.AddComponent<PoolRoot>();
            }
            pool = new PrefabPool(prefab, root.transform, DefaultCapacity, MaxSize);
            pools.Add(prefab, pool);
            return pool;
        }

        internal static void Forget(PoolRoot destroyedRoot)
        {
            if (destroyedRoot != root) return;
            pools.Clear();
            root = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pools.Clear();
            root = null;
            Enabled = true;
        }
    }

    public class PrefabPool
    {
        readonly GameObject prefab;
        readonly Transform parent;
        readonly ObjectPool<PooledObject> pool;

        public int CountAll => pool.CountAll;
        public int CountActive => pool.CountActive;
        public int CountInactive => pool.CountInactive;
        public int Created { get; private set; }

        public PrefabPool(GameObject prefab, Transform parent, int defaultCapacity, int maxSize)
        {
            this.prefab = prefab;
            this.parent = parent;
            pool = new ObjectPool<PooledObject>(Create, null, OnRelease, OnDestroyItem, false, defaultCapacity, maxSize);
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            PooledObject item = pool.Get();
            item.InPool = false;
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            if (item.Particles != null)
            {
                item.Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                item.Particles.Play(true);
            }
            return item.gameObject;
        }

        public void Release(PooledObject item)
        {
            if (item == null || item.InPool) return;
            item.InPool = true;
            pool.Release(item);
        }

        public void Prewarm(int count)
        {
            var items = new List<PooledObject>();
            while (pool.CountAll < count) items.Add(pool.Get());
            foreach (PooledObject item in items)
            {
                item.InPool = true;
                pool.Release(item);
            }
        }

        PooledObject Create()
        {
            GameObject instance = Object.Instantiate(prefab, parent);
            instance.name = prefab.name;
            instance.SetActive(false);
            Created++;
            if (!instance.TryGetComponent(out PooledObject item)) item = instance.AddComponent<PooledObject>();
            item.Owner = this;
            if (instance.TryGetComponent(out ParticleSystem particles))
            {
                ParticleSystem.MainModule main = particles.main;
                if (main.stopAction == ParticleSystemStopAction.Destroy)
                {
                    main.stopAction = ParticleSystemStopAction.None;
                    item.Particles = particles;
                    instance.AddComponent<ReleaseWhenParticlesEnd>();
                }
            }
            return item;
        }

        static void OnRelease(PooledObject item)
        {
            if (item != null) item.gameObject.SetActive(false);
        }

        static void OnDestroyItem(PooledObject item)
        {
            if (item != null) Object.Destroy(item.gameObject);
        }
    }
}
