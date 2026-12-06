using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	[IKName("Look At Motor")]
	[IKDescription("Use this motor to have bones rotate towards the target. Since most spine, neck, and head bones are oriented with 'bone forward' up... we have the 'bone up' look to the target.")]
	public class LookAtMotor : BoneControllerMotor
	{
		[Serializable]
		public class LookAtMotorBone
		{
			public Vector3 RotationOffset;

			public Quaternion Rotation;

			public Quaternion RotationTarget;

			public float RotationLerp;

			public float Weight;
		}

		public Transform _TargetTransform;

		public bool _UseAsDirection;

		public Vector3 _TargetPosition;

		public bool _InvertRotations;

		public List<LookAtMotorBone> _BoneInfo;

		public Transform TargetTransform
		{
			get
			{
				return _TargetTransform;
			}
			set
			{
				_TargetTransform = value;
			}
		}

		public bool UseAsDirection
		{
			get
			{
				return _UseAsDirection;
			}
			set
			{
				_UseAsDirection = value;
			}
		}

		public Vector3 TargetPosition
		{
			get
			{
				return _TargetPosition;
			}
			set
			{
				_TargetPosition = value;
			}
		}

		public bool InvertRotations
		{
			get
			{
				return _InvertRotations;
			}
			set
			{
				_InvertRotations = value;
			}
		}

		public LookAtMotor()
		{
			_TargetPosition = Vector3.zero;
			_BoneInfo = new List<LookAtMotorBone>();
			_FixedUpdateFPS = 60f;
			_IsFixedUpdateEnabled = false;
		}

		public LookAtMotor(BoneController rSkeleton)
			: base(rSkeleton)
		{
			_TargetPosition = Vector3.zero;
			_BoneInfo = new List<LookAtMotorBone>();
			_FixedUpdateFPS = 60f;
			_IsFixedUpdateEnabled = false;
		}

		public override void ClearBones()
		{
		}

		public virtual void AutoLoadBones(string rStyle)
		{
		}

		protected override void Update(float rDeltaTime, bool rUpdate)
		{
			if (mBones == null || mBones.Count == 0 || mBones[0] == null || mBones[0]._Transform == null)
			{
				return;
			}
			if (!rUpdate)
			{
				for (int i = mBones.Count - 1; i >= 0; i--)
				{
					if (i < _BoneInfo.Count && mBones[i] != null)
					{
						BoneControllerBone lBone = mBones[i];
						LookAtMotorBone lInfo = _BoneInfo[i];
						lBone.SetWorldRotation(lInfo.Rotation * GetBoneOffsetRotation(lBone, lInfo), _BoneWeight);
					}
				}
				return;
			}
			Vector3 lTargetPosition = _TargetPosition;
			if (_TargetTransform != null)
			{
				lTargetPosition = (_UseAsDirection ? (mBones[0]._Transform.position + _TargetTransform.forward * 2f) : _TargetTransform.position);
			}
			Vector3 lDirection = (lTargetPosition - mBones[0]._Transform.position).normalized;
			float lInvert = (_InvertRotations ? (-1f) : 1f);
			Vector3 lUp = ((mSkeleton != null && mSkeleton.transform != null) ? mSkeleton.transform.up : Vector3.up);
			Quaternion lLookRotation = Quaternion.LookRotation(lDirection, lUp * lInvert);
			for (int j = mBones.Count - 1; j >= 0; j--)
			{
				if (j >= _BoneInfo.Count || mBones[j] == null)
				{
					continue;
				}
				BoneControllerBone lBone = mBones[j];
				LookAtMotorBone lInfo = _BoneInfo[j];
				Quaternion lOffset = GetBoneOffsetRotation(lBone, lInfo);
				Quaternion lCurrent = lBone.Transform.rotation * lBone.ToBoneForward * Quaternion.Inverse(lOffset);
				Quaternion lTarget = lLookRotation * Quaternion.AngleAxis(180f, Vector3.up) * Quaternion.AngleAxis(-90f, Vector3.right);
				lTarget *= Quaternion.Inverse(lBone.BindRotation * lBone.ToBoneForward);
				lInfo.RotationTarget = Quaternion.Lerp(lCurrent, lTarget, _Weight * lInfo.Weight);
				float lLerp = ((!_IsFixedUpdateEnabled || mIsFirstUpdate) ? 1f : lInfo.RotationLerp);
				lInfo.Rotation = Quaternion.Lerp(lInfo.Rotation, lInfo.RotationTarget, lLerp);
				lBone.SetWorldRotation(lInfo.Rotation * lOffset, _BoneWeight);
			}
		}

		public LookAtMotorBone GetLookAtMotor(string rBoneName)
		{
			return null;
		}

		public override bool OnInspectorGUI(List<BoneControllerBone> rSelectedBones)
		{
			return false;
		}

		public override bool OnSceneGUI(List<BoneControllerBone> rSelectedBones)
		{
			return false;
		}

		protected override bool RenderBone(int rIndex, BoneControllerBone rBone)
		{
			return false;
		}

		public override void AddBone(BoneControllerBone rBone, bool rIncludeChildren)
		{
		}

		protected override void RemoveBone(BoneControllerBone rBone, bool rIncludeChildren)
		{
		}

		// R_i from LookAtMotor.Update: bind rotation in bone-forward space, then the per-bone yaw/pitch/roll offset.
		private static Quaternion GetBoneOffsetRotation(BoneControllerBone rBone, LookAtMotorBone rInfo)
		{
			return rBone.BindRotation * rBone.ToBoneForward * Quaternion.AngleAxis(rInfo.RotationOffset.y, Vector3.up) * Quaternion.AngleAxis(rInfo.RotationOffset.x, Vector3.right) * Quaternion.AngleAxis(rInfo.RotationOffset.z, Vector3.forward);
		}
	}
}
