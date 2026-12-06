using com.ootii.Data.Serializers;
using com.ootii.Geometry;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	public class BoneControllerBone : IKBone, ISerializationCallbackReceiver
	{
		[NonSerialized]
		public BoneControllerJoint _Joint;

		[NonSerialized]
		protected BoneController mSkeleton;

		[NonSerialized]
		protected BoneControllerBone mParent;

		public Quaternion _ToBoneForwardInv;

		[NonSerialized]
		protected List<BoneControllerBone> mChildren;

		protected bool mIsInLimits;

		protected bool _ApplyLimits;

		protected bool _ApplyLimitsInFrame;

		public Quaternion _TargetSwing;

		public Quaternion _TargetTwist;

		private List<IKBoneModifier> mModifiers;

		private bool mIsValid;

		public string SerializationJoint;

		public bool _ShowDebug;

		private int mSelectedJointIndex;

		private static GUIContent[] sJointNames;

		private static Type[] sJointTypes;

		public override Transform Transform
		{
			get
			{
				return _Transform;
			}
			set
			{
				if (value != null)
				{
					if (Name.Length == 0)
					{
						Name = value.name;
						mCleanName = BaseBoneController.CleanBoneName(Name);
					}
					if (mParent != null)
					{
						if (_Transform != null)
						{
							_Transform.parent = null;
						}
						if (value != null && value.parent != mParent.Transform)
						{
							value.parent = mParent.Transform;
						}
					}
				}
				_Transform = value;
				// Editor-only bind pose capture (InitializeBoneRotations, BoneController.InitializeBone) is not ported:
				// the bind data is serialized with the scene.
			}
		}

		public BoneControllerJoint Joint
		{
			get
			{
				return _Joint;
			}
			set
			{
				_Joint = value;
				if (_Joint != null)
				{
					_Joint.Initialize(this);
				}
			}
		}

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

		public BoneControllerBone Parent
		{
			get
			{
				return mParent;
			}
			set
			{
				mParent = value;
			}
		}

		public override Quaternion ToBoneForward
		{
			get
			{
				return _ToBoneForward;
			}
			set
			{
				_ToBoneForward = value;
				_ToBoneForwardInv = value.Conjugate();
			}
		}

		public Quaternion ToBoneForwardInv => _ToBoneForwardInv;

		public List<BoneControllerBone> Children
		{
			get
			{
				return mChildren;
			}
			set
			{
				mChildren = value;
			}
		}

		public virtual bool IsInLimits => mIsInLimits;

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

		public virtual bool ApplyLimitsInFrame
		{
			get
			{
				return _ApplyLimitsInFrame;
			}
			set
			{
				_ApplyLimitsInFrame = value;
			}
		}

		public Quaternion TargetSwing => _TargetSwing;

		public Quaternion TargetTwist => _TargetTwist;

		public Quaternion WorldBindRotation
		{
			get
			{
				Quaternion lParentRotation = ((mParent != null) ? mParent.Transform.rotation : Quaternion.identity);
				return lParentRotation * _BindRotation * _ToBoneForward;
			}
		}

		public Vector3 WorldBindPosition => default(Vector3);

		public Vector3 WorldEndPosition => default(Vector3);

		public bool ShowDebug
		{
			get
			{
				return _ShowDebug;
			}
			set
			{
				_ShowDebug = value;
			}
		}

		public BoneControllerBone()
		{
			_ToBoneForwardInv = Quaternion.identity.Conjugate();
			mChildren = new List<BoneControllerBone>();
			mIsInLimits = true;
			_ApplyLimits = true;
			_ApplyLimitsInFrame = true;
			_TargetSwing = Quaternion.identity;
			_TargetTwist = Quaternion.identity;
			mModifiers = new List<IKBoneModifier>();
			mIsValid = true;
			SerializationJoint = "";
		}

		public BoneControllerBone(BoneController rSkeleton)
			: this()
		{
			mSkeleton = rSkeleton;
		}

		private void InitializeBoneRotations()
		{
		}

		public override void InvalidateBones()
		{
			mIsValid = false;
		}

		public override void LoadBones()
		{
			if (mSkeleton == null)
			{
				return;
			}
			mCleanName = BaseBoneController.CleanBoneName(Name);
			mParent = ((SerializationParentIndex < 0) ? null : mSkeleton.Bones[SerializationParentIndex]);
			mChildren.Clear();
			for (int i = 0; i < SerializationChildIndexes.Count; i++)
			{
				if (SerializationChildIndexes[i] >= 0)
				{
					mChildren.Add(mSkeleton.Bones[SerializationChildIndexes[i]]);
				}
			}
			if (_Joint != null)
			{
				_Joint.Initialize(this);
			}
			mIsValid = true;
		}

		public BoneControllerBone GetChild(Transform rTransform)
		{
			return null;
		}

		public BoneControllerBone AddChild()
		{
			return null;
		}

		public BoneControllerBone InsertChild()
		{
			return null;
		}

		public BoneControllerBone AddChild(Transform rTransform)
		{
			return null;
		}

		private void AddChild(BoneControllerBone rChild, bool rInsert)
		{
		}

		public void RemoveChild(BoneControllerBone rChild)
		{
		}

		public override void Clear()
		{
		}

		public override void ClearRotation()
		{
			_Swing = Quaternion.identity;
			_TargetSwing = Quaternion.identity;
			_Twist = Quaternion.identity;
			_TargetTwist = Quaternion.identity;
		}

		public override Quaternion TransformWorldRotationToLocalRotation(Quaternion rWorldRotation)
		{
			return Quaternion.Inverse(WorldBindRotation) * rWorldRotation;
		}

		public override Vector3 TransformWorldRotationToLocalRotation(Vector3 rWorldDirection)
		{
			return Quaternion.Inverse(WorldBindRotation) * rWorldDirection;
		}

		public Quaternion TransformWorldTwistToLocalTwist(Quaternion rWorldTwist)
		{
			return default(Quaternion);
		}

		public override Quaternion TransformLocalRotationToWorldRotation(Quaternion rLocalRotation)
		{
			return default(Quaternion);
		}

		public override Vector3 TransformLocalRotationToWorldRotation(Vector3 rLocalDirection)
		{
			return default(Vector3);
		}

		public override Vector3 TransformLocalPointToWorldPoint(Vector3 rLocalPoint)
		{
			return default(Vector3);
		}

		public override void SetWorldSwing(Quaternion rRotation, float rWeight)
		{
			SetWorldRotation(rRotation, Quaternion.identity, rWeight);
		}

		public override void SetWorldRotation(Vector3 rEuler, float rWeight)
		{
			SetWorldRotation(Quaternion.AngleAxis(rEuler.y, Vector3.up) * Quaternion.AngleAxis(rEuler.x, Vector3.right) * Quaternion.AngleAxis(rEuler.z, Vector3.forward), Quaternion.identity, rWeight);
		}

		public override void SetWorldRotation(float rPitch, float rYaw, float rRoll, float rWeight)
		{
			SetWorldRotation(Quaternion.AngleAxis(rYaw, Vector3.up) * Quaternion.AngleAxis(rPitch, Vector3.right) * Quaternion.AngleAxis(rRoll, Vector3.forward), Quaternion.identity, rWeight);
		}

		public override void SetWorldRotation(Quaternion rRotation, float rWeight)
		{
			_IsDirty = true;
			Quaternion lRotation = rRotation * _ToBoneForwardInv;
			Quaternion lSwing = Quaternion.identity;
			Quaternion lTwist = Quaternion.identity;
			lRotation.DecomposeSwingTwist(WorldBindRotation * Vector3.forward, ref lSwing, ref lTwist);
			mModifiers.Add(IKBoneModifier.Allocate(1, lSwing, lTwist, rWeight));
		}

		public override void SetWorldRotation(Quaternion rSwing, Quaternion rTwist, float rWeight)
		{
			_IsDirty = true;
			mModifiers.Add(IKBoneModifier.Allocate(1, rSwing * _ToBoneForwardInv, rTwist, rWeight));
		}

		public override void SetLocalRotation(Vector3 rEuler, float rWeight)
		{
			SetLocalRotation(rEuler.x, rEuler.y, rEuler.z, rWeight);
		}

		public override void SetLocalRotation(float rPitch, float rYaw, float rRoll, float rWeight)
		{
			Quaternion lRotation = Quaternion.AngleAxis(rYaw, _Transform.up) * Quaternion.AngleAxis(rPitch, _Transform.right) * Quaternion.AngleAxis(rRoll, _Transform.forward) * _Transform.rotation;
			SetLocalRotation(TransformWorldRotationToLocalRotation(lRotation), rWeight);
		}

		public override void SetLocalRotation(Quaternion rRotation, float rWeight)
		{
			_IsDirty = true;
			Quaternion lSwing = Quaternion.identity;
			Quaternion lTwist = Quaternion.identity;
			rRotation.DecomposeSwingTwist(Vector3.forward, ref lSwing, ref lTwist);
			mModifiers.Add(IKBoneModifier.Allocate(0, lSwing, lTwist, rWeight));
		}

		public override void SetLocalRotation(Quaternion rSwing, Quaternion rTwist, float rWeight)
		{
			_IsDirty = true;
			mModifiers.Add(IKBoneModifier.Allocate(0, rSwing, rTwist, rWeight));
		}

		public override void SetWorldEndPosition(Vector3 rPosition, float rWeight)
		{
			SetWorldEndPosition(rPosition, Vector3.up, rWeight);
		}

		public override void SetWorldEndPosition(Vector3 rPosition, Vector3 rUp, float rWeight)
		{
			_IsDirty = true;
			mModifiers.Add(IKBoneModifier.Allocate(3, rPosition, rUp, rWeight));
		}

		public void Update()
		{
			if (!mIsValid)
			{
				LoadBones();
			}
			if (_Joint != null && _Joint.Bone == null)
			{
				_Joint.Initialize(this);
			}
			if (_IsDirty && _Weight > 0f)
			{
				Quaternion lSwing = Quaternion.identity;
				Quaternion lTwist = Quaternion.identity;
				for (int i = 0; i < mModifiers.Count; i++)
				{
					IKBoneModifier lModifier = mModifiers[i];
					if (lModifier.Type == 0)
					{
						lSwing = lModifier.Swing;
						lTwist = lModifier.Twist;
					}
					else if (lModifier.Type == 1)
					{
						Quaternion lRotation = Quaternion.Inverse(WorldBindRotation) * (lModifier.Swing * lModifier.Twist) * _ToBoneForward;
						lRotation.DecomposeSwingTwist(Vector3.forward, ref lSwing, ref lTwist);
					}
					else if (lModifier.Type == 3)
					{
						Quaternion lLook = Quaternion.LookRotation(lModifier.Position - _Transform.position, lModifier.Up);
						Quaternion lRotation = Quaternion.Inverse(WorldBindRotation) * (lLook * _ToBoneForwardInv) * _ToBoneForward;
						lRotation.DecomposeSwingTwist(Vector3.forward, ref lSwing, ref lTwist);
					}
					if (i == 0)
					{
						_TargetSwing = lSwing;
						_TargetTwist = lTwist;
					}
					else
					{
						_TargetSwing = Quaternion.Lerp(_TargetSwing, lSwing, lModifier.Weight);
						_TargetTwist = Quaternion.Lerp(_TargetTwist, lTwist, lModifier.Weight);
					}
					IKBoneModifier.Release(lModifier);
				}
				mModifiers.Clear();
				if (_Joint != null && _ApplyLimits && _ApplyLimitsInFrame)
				{
					mIsInLimits = _Joint.ApplyLimits(ref _TargetSwing, ref _TargetTwist);
				}
				Quaternion lLocalRotation = _BindRotation * _ToBoneForward * (_TargetSwing * _TargetTwist * _ToBoneForwardInv);
				if (!QuaternionExt.IsEqual(_Transform.localRotation, lLocalRotation))
				{
					_Transform.localRotation = Quaternion.Lerp(_Transform.localRotation, lLocalRotation, _Weight);
				}
				_Swing = _TargetSwing;
				_Twist = _TargetTwist;
			}
			for (int j = 0; j < mChildren.Count; j++)
			{
				mChildren[j].Update();
			}
			_ApplyLimitsInFrame = true;
			_IsDirty = false;
		}

		public override bool TestPointCollision(Vector3 rPoint)
		{
			return false;
		}

		public bool TestLocalPointCollision(Vector3 rLocalPoint)
		{
			return false;
		}

		public override bool TestRayCollision(Vector3 rStart, Vector3 rDirection, float rRange, out Vector3 rHitPoint)
		{
			rHitPoint = default(Vector3);
			return false;
		}

		public override Vector3 ClosetPoint(Vector3 rPoint)
		{
			return default(Vector3);
		}

		public void OnBeforeSkeletonSerialized(BoneController rSkeleton)
		{
		}

		public void OnAfterSkeletonDeserialized(BoneController rSkeleton)
		{
			mSkeleton = rSkeleton;
			mCleanName = BaseBoneController.CleanBoneName(Name);
			mParent = ((SerializationParentIndex < 0) ? null : rSkeleton.Bones[SerializationParentIndex]);
			mChildren.Clear();
			for (int i = 0; i < SerializationChildIndexes.Count; i++)
			{
				if (SerializationChildIndexes[i] >= 0)
				{
					mChildren.Add(rSkeleton.Bones[SerializationChildIndexes[i]]);
				}
			}
			_Joint = JSONSerializer.Deserialize(SerializationJoint) as BoneControllerJoint;
			if (_Joint != null)
			{
				_Joint.Initialize(this);
			}
			mIsValid = true;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			InvalidateBones();
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		public virtual bool OnInspectorGUI(bool rIsSelected)
		{
			return false;
		}

		public bool OnSceneGUI(bool rIsSelected)
		{
			return false;
		}

		public virtual bool OnInspectorConstraintGUI(bool rIsSelected)
		{
			return false;
		}

		public virtual bool OnSceneConstraintGUI(bool rIsSelected)
		{
			return false;
		}

		public virtual bool OnInspectorManipulatorGUI(IKBoneModifier rModifier)
		{
			return false;
		}

		public virtual bool OnSceneManipulatorGUI(IKBoneModifier rModifier)
		{
			return false;
		}
	}
}
