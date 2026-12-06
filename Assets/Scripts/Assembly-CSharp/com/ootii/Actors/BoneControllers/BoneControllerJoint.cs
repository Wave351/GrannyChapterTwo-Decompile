using System;
using UnityEngine;
using com.ootii.Base;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	public class BoneControllerJoint : BaseObject
	{
		[NonSerialized]
		protected BoneControllerBone mBone;

		public Vector3 _UpAxis;

		private static GUIStyle sRowStyle;

		private static GUIStyle sSelectedRowStyle;

		private static Texture sItemSelector;

		public BoneControllerBone Bone
		{
			get
			{
				return mBone;
			}
			set
			{
				mBone = value;
			}
		}

		public Vector3 UpAxis
		{
			get
			{
				return _UpAxis;
			}
			set
			{
				_UpAxis = value;
			}
		}

		public virtual float MinTwistAngle
		{
			get
			{
				return -180f;
			}
			set
			{
			}
		}

		public virtual float MaxTwistAngle
		{
			get
			{
				return 180f;
			}
			set
			{
			}
		}

		public static GUIStyle RowStyle => null;

		public static GUIStyle SelectedRowStyle => null;

		public static Texture ItemSelector => null;

		public BoneControllerJoint()
		{
			_UpAxis = Vector3.forward;
		}

		public BoneControllerJoint(BoneControllerBone rBone)
		{
			_UpAxis = Vector3.forward;
			Initialize(rBone);
		}

		public virtual void Initialize(BoneControllerBone rBone)
		{
			mBone = rBone;
		}

		public virtual float GetTwistStress()
		{
			return GetTwistStress(mBone.Twist);
		}

		public virtual float GetTwistStress(Quaternion rLocalTwist)
		{
			return 0f;
		}

		public virtual void ApplyLimits(ref Quaternion rRotation)
		{
		}

		public virtual bool ApplyLimits(ref Quaternion rSwing, ref Quaternion rTwist)
		{
			return true;
		}

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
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
