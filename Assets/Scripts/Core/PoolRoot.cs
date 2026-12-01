using UnityEngine;

namespace DungeonKnight
{
    public class PoolRoot : MonoBehaviour
    {
        void OnDestroy() => Pools.Forget(this);
    }
}
