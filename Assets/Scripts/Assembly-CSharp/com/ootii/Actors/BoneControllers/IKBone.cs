using System.Collections.Generic;
using UnityEngine;
using com.ootii.Base;

namespace com.ootii.Actors.BoneControllers
{
	public abstract class IKBone : BaseObject
	{
		public Transform _Transform;

		protected string mCleanName;

		public Quaternion _BindRotation;

		public Vector3 _BindPosition;

		public Matrix4x4 _BindMatrix;

		public Vector3 _BoneForward;

		public Vector3 _BoneUp;

		public Vector3 _BoneRight;

		public Quaternion _ToBoneForward;

		public bool _IsDirty;

		public float _Length;

		public float _Weight;

		public Quaternion _Swing;

		public Quaternion _Twist;

		public int _ColliderType;

		public Vector3 _ColliderSize;

		public int SerializationParentIndex;

		public List<int> SerializationChildIndexes;

		public virtual Transform Transform
		{
			get
			{
				return _Transform;
			}
			set
			{
				_Transform = value;
			}
		}

		public virtual string CleanName => mCleanName;

		public virtual Quaternion BindRotation => _BindRotation;

		public virtual Vector3 BindPosition => _BindPosition;

		public virtual Matrix4x4 BindMatrix => _BindMatrix;

		public virtual Vector3 BoneForward
		{
			get
			{
				return _BoneForward;
			}
			set
			{
				_BoneForward = value;
			}
		}

		public virtual Vector3 BoneUp
		{
			get
			{
				return _BoneUp;
			}
			set
			{
				_BoneUp = value;
			}
		}

		public virtual Vector3 BoneRight
		{
			get
			{
				return _BoneRight;
			}
			set
			{
				_BoneRight = value;
			}
		}

		public virtual Quaternion ToBoneForward
		{
			get
			{
				return _ToBoneForward;
			}
			set
			{
				_ToBoneForward = value;
			}
		}

		public virtual bool IsDirty
		{
			get
			{
				return _IsDirty;
			}
			set
			{
				_IsDirty = value;
			}
		}

		public virtual float Length
		{
			get
			{
				return _Length;
			}
			set
			{
				_Length = value;
			}
		}

		public virtual float Weight
		{
			get
			{
				return _Weight;
			}
			set
			{
				_Weight = value;
			}
		}

		public virtual Quaternion Swing => _Swing;

		public virtual Quaternion Twist => _Twist;

		public virtual int ColliderType
		{
			get
			{
				return _ColliderType;
			}
			set
			{
				_ColliderType = value;
			}
		}

		public Vector3 ColliderSize
		{
			get
			{
				return _ColliderSize;
			}
			set
			{
				_ColliderSize = value;
			}
		}

		public IKBone()
		{
			mCleanName = "";
			_BindRotation = Quaternion.identity;
			_BindPosition = Vector3.zero;
			_BindMatrix = Matrix4x4.identity;
			_BoneForward = Vector3.forward;
			_BoneUp = Vector3.up;
			_BoneRight = Vector3.right;
			_Length = 0.02f;
			_Weight = 1f;
			_ToBoneForward = Quaternion.identity;
			_Swing = Quaternion.identity;
			_Twist = Quaternion.identity;
			_ColliderSize = Vector3.zero;
			SerializationParentIndex = -1;
			SerializationChildIndexes = new List<int>();
		}

		public abstract void InvalidateBones();

		public abstract void LoadBones();

		public abstract void Clear();

		public abstract void ClearRotation();

		public abstract Quaternion TransformWorldRotationToLocalRotation(Quaternion rWorldRotation);

		public abstract Vector3 TransformWorldRotationToLocalRotation(Vector3 rWorldDirection);

		public abstract Quaternion TransformLocalRotationToWorldRotation(Quaternion rLocalRotation);

		public abstract Vector3 TransformLocalRotationToWorldRotation(Vector3 rLocalDirection);

		public abstract Vector3 TransformLocalPointToWorldPoint(Vector3 rLocalPoint);

		public abstract void SetWorldSwing(Quaternion rRotation, float rWeight);

		public abstract void SetWorldRotation(Vector3 rEuler, float rWeight);

		public abstract void SetWorldRotation(float rPitch, float rYaw, float rRoll, float rWeight);

		public abstract void SetWorldRotation(Quaternion rRotation, float rWeight);

		public abstract void SetWorldRotation(Quaternion rSwing, Quaternion rTwist, float rWeight);

		public abstract void SetLocalRotation(Vector3 rEuler, float rWeight);

		public abstract void SetLocalRotation(float rPitch, float rYaw, float rRoll, float rWeight);

		public abstract void SetLocalRotation(Quaternion rRotation, float rWeight);

		public abstract void SetLocalRotation(Quaternion rSwing, Quaternion rTwist, float rWeight);

		public abstract void SetWorldEndPosition(Vector3 rPosition, float rWeight);

		public abstract void SetWorldEndPosition(Vector3 rPosition, Vector3 rUp, float rWeight);

		public abstract bool TestPointCollision(Vector3 rPoint);

		public abstract bool TestRayCollision(Vector3 rStart, Vector3 rDirection, float rRange, out Vector3 rHitPoint);

		public abstract Vector3 ClosetPoint(Vector3 rPoint);
	}
}
