using UnityEngine;

namespace MStar.Pooling
{
	public class LocalObjectPool : ObjectPool<MonoBehaviour>
	{
		private static LocalObjectPool _localPool;

		public static T Acquire<T>(T prefab, Vector3 pos = default, Quaternion rot = default, Transform p = default) where T : MonoBehaviour
		{
			if (_localPool == null)
			{
				GameObject go = new GameObject("LocalObjectPool");
				DontDestroyOnLoad(go);
				_localPool = go.AddComponent<LocalObjectPool>();
			}
			return (T) _localPool.AcquireInstance(prefab, pos,rot,p);
		}

		public static void Release(MonoBehaviour obj)
		{
			_localPool.ReleaseInstance(obj);
		}

		public static void Clear()
        {
			_localPool.ClearPools();
        }
	}
}