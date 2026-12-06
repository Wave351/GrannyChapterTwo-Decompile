using System;
using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	public class IKBoneModifier
	{
		public bool IsDirty;

		public int Type;

		public Quaternion Swing;

		public Quaternion Twist;

		public Vector3 Position;

		public Vector3 Up;

		public float Weight;

		private static ObjectPool<IKBoneModifier> sPool = new ObjectPool<IKBoneModifier>(20, 5);

		public static int Length => sPool.Length;

		public IKBoneModifier()
		{
		}

		public IKBoneModifier(int rType)
		{
			Type = rType;
		}

		public static IKBoneModifier Allocate()
		{
			IKBoneModifier lInstance = sPool.Allocate();
			lInstance.Type = 0;
			lInstance.Swing = Quaternion.identity;
			lInstance.Twist = Quaternion.identity;
			lInstance.Position = Vector3.zero;
			lInstance.Up = Vector3.zero;
			lInstance.Weight = 1f;
			lInstance.IsDirty = false;
			return lInstance;
		}

		public static IKBoneModifier Allocate(int rType, Quaternion rSwing, Quaternion rTwist, float rWeight)
		{
			IKBoneModifier lInstance = sPool.Allocate();
			lInstance.Type = rType;
			lInstance.Swing = rSwing;
			lInstance.Twist = rTwist;
			lInstance.Position = Vector3.zero;
			lInstance.Up = Vector3.zero;
			lInstance.Weight = rWeight;
			lInstance.IsDirty = false;
			return lInstance;
		}

		public static IKBoneModifier Allocate(int rType, Vector3 rPosition, Vector3 rUp, float rWeight)
		{
			IKBoneModifier lInstance = sPool.Allocate();
			lInstance.Type = rType;
			lInstance.Swing = Quaternion.identity;
			lInstance.Twist = Quaternion.identity;
			lInstance.Position = rPosition;
			lInstance.Up = rUp;
			lInstance.Weight = rWeight;
			lInstance.IsDirty = false;
			return lInstance;
		}

		public static void Release(IKBoneModifier rInstance)
		{
			sPool.Release(rInstance);
		}
	}
}
