using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	public class BoneControllerMotor : IKMotor
	{
		[NonSerialized]
		protected BoneController mSkeleton;

		public bool _ApplyLimits;

		protected List<BoneControllerBone> mBones;

		protected bool mIsValid;

		protected bool mIsFirstUpdate;

		protected float mPhysicsElapsedTime;

		public List<int> SerializationBoneIndexes;

		public BoneController Skeleton
		{
			get
			{
				return mSkeleton;
			}
			set
			{
				mSkeleton = value;
			}
		}

		public override bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
				if (!value)
				{
					ResetBoneRotations(false);
				}
			}
		}

		public override bool IsEditorEnabled
		{
			get
			{
				return _IsEditorEnabled;
			}
			set
			{
				_IsEditorEnabled = value;
				if (!value)
				{
					ResetBoneRotations(false);
				}
			}
		}

		public virtual bool ApplyLimits
		{
			get
			{
				return _ApplyLimits;
			}
			set
			{
				_ApplyLimits = value;
			}
		}

		public List<BoneControllerBone> Bones
		{
			get
			{
				return mBones;
			}
			set
			{
				mBones = value;
			}
		}

		public BoneControllerMotor()
		{
			_ApplyLimits = true;
			mBones = new List<BoneControllerBone>();
			mIsFirstUpdate = true;
			SerializationBoneIndexes = new List<int>();
		}

		public BoneControllerMotor(BoneController rSkeleton)
			: this()
		{
			mSkeleton = rSkeleton;
			rSkeleton.Motors.Add(this);
		}

		public virtual void InvalidateBones()
		{
			mIsValid = false;
		}

		public virtual void ClearBones()
		{
			mBones.Clear();
		}

		public virtual void LoadBones()
		{
			mBones.Clear();
			for (int i = 0; i < SerializationBoneIndexes.Count; i++)
			{
				int lIndex = SerializationBoneIndexes[i];
				if (lIndex >= 0)
				{
					mBones.Add(mSkeleton.Bones[lIndex]);
				}
			}
			mIsValid = true;
			mIsFirstUpdate = true;
		}

		public virtual void RefreshBones()
		{
		}

		public BoneControllerBone GetBone(HumanBodyBones rBoneID)
		{
			return mSkeleton.GetBone(rBoneID) as BoneControllerBone;
		}

		public int GetBoneIndex(HumanBodyBones rBoneID)
		{
			BoneControllerBone lBone = mSkeleton.GetBone(rBoneID) as BoneControllerBone;
			if (lBone == null)
			{
				return -1;
			}
			return mBones.IndexOf(lBone);
		}

		public virtual void ResetBoneRotations(bool rAllBones)
		{
			if (rAllBones)
			{
				if (mSkeleton == null)
				{
					return;
				}
				for (int i = 0; i < mSkeleton.Bones.Count; i++)
				{
					mSkeleton.Bones[i].ClearRotation();
					mSkeleton.Bones[i].SetLocalRotation(Quaternion.identity, Quaternion.identity, 1f);
				}
				return;
			}
			for (int j = 0; j < mBones.Count; j++)
			{
				if (mBones[j] != null)
				{
					mBones[j].SetLocalRotation(Quaternion.identity, Quaternion.identity, 1f);
				}
			}
		}

		public void UpdateMotor()
		{
			if (!_IsEnabled || (!Application.isPlaying && !_IsEditorEnabled))
			{
				return;
			}
			if (!mIsValid || mBones == null || mBones.Count == 0)
			{
				LoadBones();
			}
			if (!_IsFixedUpdateEnabled || _FixedUpdateFPS <= 0f)
			{
				Update(Time.deltaTime, true);
				mIsFirstUpdate = false;
				return;
			}
			float lTime = 1f / _FixedUpdateFPS;
			if (Mathf.Abs(lTime - Time.deltaTime) < lTime * 0.1f)
			{
				Update(lTime, true);
				mIsFirstUpdate = false;
				return;
			}
			mPhysicsElapsedTime += Time.deltaTime;
			int lCount = 0;
			while (mPhysicsElapsedTime >= lTime)
			{
				lCount++;
				mPhysicsElapsedTime -= lTime;
				if (lCount >= 5)
				{
					mPhysicsElapsedTime = 0f;
					break;
				}
			}
			if (lCount == 0)
			{
				Update(lTime, false);
				return;
			}
			for (int i = 0; i < lCount; i++)
			{
				Update(lTime, true);
				mIsFirstUpdate = false;
			}
		}

		protected virtual void Update(float rDeltaTime, bool rUpdate)
		{
		}

		public void OnBeforeSkeletonSerialized(BoneController rSkeleton)
		{
		}

		public virtual void OnAfterSkeletonDeserialized(BoneController rSkeleton)
		{
			mSkeleton = rSkeleton;
			mBones.Clear();
			for (int i = 0; i < SerializationBoneIndexes.Count; i++)
			{
				int lIndex = SerializationBoneIndexes[i];
				if (lIndex >= 0)
				{
					mBones.Add(mSkeleton.Bones[lIndex]);
				}
			}
			mIsValid = true;
		}

		public virtual bool OnInspectorGUI(List<BoneControllerBone> rSelectedBones)
		{
			return false;
		}

		public virtual bool OnSceneGUI(List<BoneControllerBone> rSelectedBones)
		{
			return false;
		}

		protected bool RenderBoneList(List<BoneControllerBone> rBones, List<BoneControllerBone> rSelectedBones)
		{
			return false;
		}

		protected bool RenderBoneList(List<BoneControllerBone> rBones, List<BoneControllerBone> rSelectedBones, bool rIncludeChildren)
		{
			return false;
		}

		protected bool RenderBoneList(List<BoneControllerBone> rBones, List<BoneControllerBone> rSelectedBones, int rMaxBones)
		{
			return false;
		}

		protected bool RenderBoneList(List<BoneControllerBone> rBones, List<BoneControllerBone> rSelectedBones, bool rIncludeChildren, int rMaxBones)
		{
			return false;
		}

		protected bool RenderBoneList(List<BoneControllerBone> rBones, ref int rSelectedBoneIndex, ref BoneControllerBone rSceneSelectedBone, bool rIncludeChildren, int rMaxBones)
		{
			return false;
		}

		protected virtual bool RenderBone(int rIndex, BoneControllerBone rBone)
		{
			return false;
		}

		public virtual void AddBone(BoneControllerBone rBone, bool rIncludeChildren)
		{
		}

		protected virtual void RemoveBone(int rBoneIndex, bool rIncludeChildren)
		{
		}

		protected virtual void RemoveBone(BoneControllerBone rBone, bool rIncludeChildren)
		{
		}
	}
}
