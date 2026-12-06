using com.ootii.Geometry;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	[IKBoneJointName("Limited Swing and Twist")]
	public class LimitedSwingAndTwistJoint : BoneControllerJoint
	{
		[Serializable]
		public class ReachCone
		{
			public float Volume;

			public Vector3 SlicePlane;

			public Vector3 BoundaryPlane;

			public Vector3 Origin;

			public Vector3 VisiblePoint;

			public Vector3 BoundaryPoint1;

			public Vector3 BoundaryPoint2;

			public bool IsVisiblePointValid => Volume > 0f;

			public ReachCone(Vector3 rOrigin, Vector3 rVisiblePoint, Vector3 rBoundaryPoint1, Vector3 rBoundaryPoint2)
			{
				Origin = rOrigin;
				VisiblePoint = rVisiblePoint;
				BoundaryPoint1 = rBoundaryPoint1;
				BoundaryPoint2 = rBoundaryPoint2;
				Volume = 0f;
				SlicePlane = Vector3.zero;
				BoundaryPlane = Vector3.zero;
			}

			public void PreProcess()
			{
				Vector3 lCross = Vector3.Cross(VisiblePoint, BoundaryPoint1);
				Volume = Vector3.Dot(lCross, BoundaryPoint2) / 6f;
				SlicePlane = Vector3.Normalize(lCross);
				BoundaryPlane = Vector3.Normalize(Vector3.Cross(BoundaryPoint1, BoundaryPoint2));
			}
		}

		public bool _LimitSwing;

		public List<Vector3> BoundaryPoints;

		private Vector3[] mReachPoints;

		private ReachCone[] mReachCones;

		public bool _PreventSwingTwisting;

		public bool _AllowTwist;

		public bool _LimitTwist;

		public float _MinTwistAngle;

		public float _MaxTwistAngle;

		public int _SmoothingIterations;

		private bool mIsEditing;

		private int mSelectedPoint;

		public bool LimitSwing
		{
			get
			{
				return _LimitSwing;
			}
			set
			{
				_LimitSwing = value;
			}
		}

		public bool PreventSwingTwisting
		{
			get
			{
				return _PreventSwingTwisting;
			}
			set
			{
				_PreventSwingTwisting = value;
			}
		}

		public bool AllowTwist
		{
			get
			{
				return _AllowTwist;
			}
			set
			{
				_AllowTwist = value;
			}
		}

		public bool LimitTwist
		{
			get
			{
				return _LimitTwist;
			}
			set
			{
				_LimitTwist = value;
			}
		}

		public override float MinTwistAngle
		{
			get
			{
				return _MinTwistAngle;
			}
			set
			{
				_MinTwistAngle = value;
			}
		}

		public override float MaxTwistAngle
		{
			get
			{
				return _MaxTwistAngle;
			}
			set
			{
				_MaxTwistAngle = value;
			}
		}

		public int SmoothingIterations
		{
			get
			{
				return _SmoothingIterations;
			}
			set
			{
				_SmoothingIterations = ((value < 0) ? 0 : ((value > 3) ? 3 : value));
			}
		}

		public override float GetTwistStress(Quaternion rLocalTwist)
		{
			if (_AllowTwist && _LimitTwist)
			{
				float lAngle = Vector3Ext.SignedAngle(Vector3.up, rLocalTwist * Vector3.up, Vector3.forward);
				if (lAngle != 0f)
				{
					if (lAngle < 0f)
					{
						if (lAngle <= _MinTwistAngle)
						{
							return 1f;
						}
						return 1f - (_MinTwistAngle - lAngle) / _MinTwistAngle;
					}
					if (_MaxTwistAngle <= lAngle)
					{
						return 1f;
					}
					return 1f - (_MaxTwistAngle - lAngle) / _MaxTwistAngle;
				}
			}
			return 0f;
		}

		public LimitedSwingAndTwistJoint()
		{
			_LimitSwing = true;
			mReachCones = new ReachCone[0];
			_AllowTwist = true;
			_LimitTwist = true;
			_MinTwistAngle = -20f;
			_MaxTwistAngle = 20f;
			_SmoothingIterations = 1;
		}

		public LimitedSwingAndTwistJoint(BoneControllerBone rBone)
		{
			_LimitSwing = true;
			mReachCones = new ReachCone[0];
			_AllowTwist = true;
			_LimitTwist = true;
			_MinTwistAngle = -20f;
			_MaxTwistAngle = 20f;
			_SmoothingIterations = 1;
			_UpAxis = Vector3.forward;
			Initialize(rBone);
		}

		public override void Initialize(BoneControllerBone rBone)
		{
			mBone = rBone;
			if (BoundaryPoints != null && BoundaryPoints.Count != 0)
			{
				BuildReachCones();
			}
			else
			{
				ClearBoundaryPoints();
			}
		}

		public override bool ApplyLimits(ref Quaternion rSwing, ref Quaternion rTwist)
		{
			if (BoundaryPoints == null || BoundaryPoints.Count == 0)
			{
				ClearBoundaryPoints();
			}
			bool lIsInLimits = ((!_LimitSwing || rSwing.IsIdentity()) ? (!_LimitTwist || rTwist.IsIdentity()) : false);
			if (_LimitSwing && !rSwing.IsIdentity())
			{
				Vector3 lBoneAxis = rSwing * Vector3.forward;
				int lIndex = GetReachConeIndex(lBoneAxis);
				if (lIndex >= 0)
				{
					ReachCone lCone = mReachCones[lIndex];
					if (Vector3.Dot(lBoneAxis, lCone.BoundaryPlane) >= 0f)
					{
						lIsInLimits = true;
						if (_PreventSwingTwisting)
						{
							rSwing = Quaternion.FromToRotation(Vector3.forward, lBoneAxis);
						}
					}
					else
					{
						Quaternion lSwing = Quaternion.identity;
						Quaternion lTwist = Quaternion.identity;
						if (!_PreventSwingTwisting)
						{
							rSwing.DecomposeSwingTwist(Vector3.forward, ref lSwing, ref lTwist);
						}
						Vector3 lExit = GetReachConeExit(Vector3.forward, lBoneAxis);
						rSwing = Quaternion.FromToRotation(Vector3.forward, lExit);
						if (!_PreventSwingTwisting)
						{
							rSwing *= lTwist;
						}
					}
				}
			}
			if (!_AllowTwist)
			{
				rTwist = Quaternion.identity;
			}
			else
			{
				if (!_LimitTwist)
				{
					return lIsInLimits;
				}
				if (_MinTwistAngle <= -180f && _MaxTwistAngle >= 180f)
				{
					return lIsInLimits;
				}
				if (rTwist.IsIdentity())
				{
					return lIsInLimits;
				}
				float lAngle = Vector3Ext.SignedAngle(Vector3.up, rTwist * Vector3.up, Vector3.forward);
				if (lAngle > _MaxTwistAngle)
				{
					lAngle = _MaxTwistAngle;
				}
				else if (lAngle < _MinTwistAngle)
				{
					lAngle = _MinTwistAngle;
				}
				rTwist = Quaternion.AngleAxis(lAngle, Vector3.forward);
			}
			return lIsInLimits;
		}

		public void ClearBoundaryPoints()
		{
			if (BoundaryPoints == null)
			{
				BoundaryPoints = new List<Vector3>();
			}
			BoundaryPoints.Clear();
			BoundaryPoints.Add(new Vector3(1f, 0f, 0f));
			BoundaryPoints.Add(new Vector3(0f, 1f, 0f));
			BoundaryPoints.Add(new Vector3(-1f, 0f, 0f));
			BoundaryPoints.Add(new Vector3(0f, -1f, 0f));
			BuildReachCones();
		}

		public void BuildReachCones()
		{
			_SmoothingIterations = ((_SmoothingIterations < 0) ? 0 : ((_SmoothingIterations > 3) ? 3 : _SmoothingIterations));
			mReachPoints = new Vector3[BoundaryPoints.Count];
			for (int i = 0; i < BoundaryPoints.Count; i++)
			{
				mReachPoints[i] = BoundaryPoints[i].normalized;
			}
			for (int j = 0; j < _SmoothingIterations; j++)
			{
				mReachPoints = SmoothReachPoints();
			}
			mReachCones = new ReachCone[mReachPoints.Length];
			for (int k = 0; k < mReachCones.Length - 1; k++)
			{
				mReachCones[k] = new ReachCone(Vector3.zero, Vector3.forward, mReachPoints[k], mReachPoints[k + 1]);
			}
			mReachCones[mReachPoints.Length - 1] = new ReachCone(Vector3.zero, Vector3.forward, mReachPoints[mReachPoints.Length - 1], mReachPoints[0]);
			for (int l = 0; l < mReachCones.Length; l++)
			{
				mReachCones[l].PreProcess();
			}
		}

		private Vector3[] SmoothReachPoints()
		{
			float lConstant = GetSmoothingConstant(mReachPoints.Length);
			Vector3[] lPoints = new Vector3[mReachPoints.Length * 2];
			for (int i = 0; i < lPoints.Length; i += 2)
			{
				lPoints[i] = SpherePointToTangentPlane(mReachPoints[i / 2], Vector3.forward, 1f);
			}
			for (int j = 1; j < lPoints.Length; j += 2)
			{
				int lPrevious = (j - 3) % lPoints.Length;
				if (lPrevious < 0)
				{
					lPrevious += lPoints.Length;
				}
				Vector3 lCurrent = lPoints[j - 1];
				Vector3 lNext = lPoints[(j + 1) % lPoints.Length];
				Vector3 lNextNext = lPoints[(j + 3) % lPoints.Length];
				lPoints[j] = (lCurrent - lNextNext) * lConstant + (lNext - lPoints[lPrevious]) * lConstant + (lNext + lCurrent) * 0.5f;
			}
			for (int k = 0; k < lPoints.Length; k++)
			{
				lPoints[k] = TangentPointToSpherePoint(lPoints[k], Vector3.forward, 1f);
			}
			return lPoints;
		}

		private float GetSmoothingConstant(int rBoundaryPointCount)
		{
			if (rBoundaryPointCount < 4)
			{
				return 0.1667f;
			}
			switch (rBoundaryPointCount)
			{
			case 4:
				return 0.1036f;
			case 5:
				return 0.085f;
			case 6:
				return 0.0773f;
			case 7:
				return 0.07f;
			default:
				return 0.0625f;
			}
		}

		private Vector3 SpherePointToTangentPlane(Vector3 rReachPoint, Vector3 rVisiblePoint, float rRadius)
		{
			float lRadiusSqr = rRadius * rRadius;
			float lScale = (lRadiusSqr + lRadiusSqr) / (Vector3.Dot(rReachPoint, rVisiblePoint) + lRadiusSqr);
			return -rVisiblePoint * (1f - lScale) + rReachPoint * lScale;
		}

		private Vector3 TangentPointToSpherePoint(Vector3 rTangentPoint, Vector3 rVisiblePoint, float rRadius)
		{
			float lScale = rRadius * rRadius * 4f;
			lScale /= (rTangentPoint - rVisiblePoint).sqrMagnitude + lScale;
			return -rVisiblePoint * (1f - lScale) + rTangentPoint * lScale;
		}

		private int GetReachConeIndex(Vector3 rBoneAxis)
		{
			float lDot = Vector3.Dot(mReachCones[0].SlicePlane, rBoneAxis);
			for (int i = 0; i < mReachCones.Length; i++)
			{
				float lPreviousDot = lDot;
				lDot = Vector3.Dot(mReachCones[(i + 1) % mReachCones.Length].SlicePlane, rBoneAxis);
				if (lPreviousDot >= 0f && lDot < 0f)
				{
					return i;
				}
			}
			return -1;
		}

		private bool IsInReachCone(Vector3 rBoneAxis)
		{
			int lIndex = GetReachConeIndex(rBoneAxis);
			if (lIndex < 0)
			{
				return false;
			}
			return Vector3.Dot(rBoneAxis, mReachCones[lIndex].BoundaryPlane) >= 0f;
		}

		private Vector3 GetReachConeExit(Vector3 rStart, Vector3 rEnd)
		{
			int lIndex = GetReachConeIndex(rEnd);
			if (lIndex >= 0 && Vector3.Dot(rEnd, mReachCones[lIndex].BoundaryPlane) >= 0f)
			{
				return rEnd;
			}
			Vector3 lDirection = rEnd - rStart;
			float lDistance = lDirection.magnitude * 0.5f;
			lDirection.Normalize();
			Vector3 lPoint = rStart + lDirection * lDistance;
			int lIteration = 0;
			do
			{
				lIteration++;
				lIndex = GetReachConeIndex(lPoint);
				if (lIndex >= 0 && Vector3.Dot(lPoint, mReachCones[lIndex].BoundaryPlane) >= 0f)
				{
					rStart = lPoint;
				}
				lDistance *= 0.5f;
				if (lDistance < 0.0005f)
				{
					break;
				}
				lPoint = rStart + lDirection * lDistance;
			}
			while (lIteration < 10);
			return lPoint;
		}

		private Vector3 GetReachConeExit(Vector3 rStart, Vector3 rEnd, int rStartReachSliceIndex)
		{
			int lIndex = ((rStartReachSliceIndex >= 0) ? rStartReachSliceIndex : 0);
			int lStep = ((Vector3.Dot(Vector3.forward, Vector3.Cross(rStart, rEnd)) >= 0f) ? 1 : (-1));
			for (int i = 0; i < mReachCones.Length; i++)
			{
				int lConeIndex = ((lIndex >= 0) ? lIndex : (lIndex + mReachCones.Length)) % mReachCones.Length;
				ReachCone lCone = mReachCones[lConeIndex];
				float lTime = Vector3.Dot(lCone.BoundaryPlane, -rStart) / Vector3.Dot(lCone.BoundaryPlane, rEnd - rStart);
				if (lTime > 0f && lTime < 1f)
				{
					return rStart + (rEnd - rStart) * lTime;
				}
				lIndex += lStep;
			}
			return rStart;
		}

		public override void OnEnable()
		{
			mIsEditing = false;
			mSelectedPoint = -1;
		}

		public override void OnDisable()
		{
			mIsEditing = false;
			mSelectedPoint = -1;
		}

		public override bool OnInspectorConstraintGUI(bool rIsSelected)
		{
			return false;
		}

		public override bool OnSceneConstraintGUI(bool rIsSelected)
		{
			return false;
		}

		public override bool OnInspectorManipulatorGUI(IKBoneModifier rModifier)
		{
			return false;
		}

		public override bool OnSceneManipulatorGUI(IKBoneModifier rModifier)
		{
			return false;
		}

		private int AddBoundaryPoint(int rSelectedPoint)
		{
			return 0;
		}

		private int RemoveBoundaryPoint(int rSelectedPoint)
		{
			return 0;
		}
	}
}
