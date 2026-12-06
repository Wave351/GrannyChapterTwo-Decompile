using System;
namespace com.ootii.Collections
{
	public sealed class ObjectPool<T> where T : new()
	{
		private int mGrowSize = 20;

		private T[] mPool;

		private int mNextIndex;

		public int Length => mPool.Length;

		public int Available => mPool.Length - mNextIndex;

		public int Allocated => mNextIndex;

		public ObjectPool(int rSize)
		{
			Resize(rSize, false);
		}

		public ObjectPool(int rSize, int rGrowSize)
		{
			mGrowSize = rGrowSize;
			Resize(rSize, false);
		}

		public T Allocate()
		{
			T lInstance = default(T);
			if (mNextIndex >= mPool.Length)
			{
				if (mGrowSize <= 0)
				{
					return lInstance;
				}
				Resize(mPool.Length + mGrowSize, true);
			}
			if (mNextIndex >= 0 && mNextIndex < mPool.Length)
			{
				lInstance = mPool[mNextIndex];
				mNextIndex++;
			}
			return lInstance;
		}

		public void Release(T rInstance)
		{
			if (mNextIndex > 0)
			{
				mNextIndex--;
				mPool[mNextIndex] = rInstance;
			}
		}

		public void Reset()
		{
			int lLength = mGrowSize;
			if (mPool != null)
			{
				lLength = mPool.Length;
			}
			Resize(lLength, false);
			mNextIndex = 0;
		}

		public void Resize(int rSize, bool rCopyExisting)
		{
			lock (this)
			{
				int lCount = 0;
				T[] lNewPool = new T[rSize];
				if (mPool != null && rCopyExisting)
				{
					lCount = mPool.Length;
					Array.Copy(mPool, lNewPool, Math.Min(lCount, rSize));
				}
				for (int i = lCount; i < rSize; i++)
				{
					lNewPool[i] = new T();
				}
				mPool = lNewPool;
			}
		}
	}
}
