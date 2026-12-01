using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonKnight
{
    public class MainThreadQueue : MonoBehaviour
    {
        static readonly Queue<Action> pending = new Queue<Action>();
        static MainThreadQueue instance;

        public static void Ensure()
        {
            if (instance != null) return;
            var go = new GameObject(nameof(MainThreadQueue));
            DontDestroyOnLoad(go);
            instance = go.AddComponent<MainThreadQueue>();
        }

        public static void Post(Action action)
        {
            if (action == null) return;
            lock (pending) pending.Enqueue(action);
        }

        void Update()
        {
            while (true)
            {
                Action next;
                lock (pending)
                {
                    if (pending.Count == 0) return;
                    next = pending.Dequeue();
                }
                try { next(); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lock (pending) pending.Clear();
            instance = null;
        }
    }
}
