using com.ootii.Base;

namespace com.ootii.Actors.BoneControllers
{
	public abstract class IKMotor : BaseObject
	{
		public bool _IsEnabled;

		public bool _IsEditorEnabled;

		public bool _IsDebugEnabled;

		public bool _IsFixedUpdateEnabled;

		public float _FixedUpdateFPS;

		public float _Weight;

		public float _BoneWeight;

		public virtual bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public virtual bool IsEditorEnabled
		{
			get
			{
				return _IsEditorEnabled;
			}
			set
			{
				_IsEditorEnabled = value;
			}
		}

		public virtual bool IsDebugEnabled
		{
			get
			{
				return _IsDebugEnabled;
			}
			set
			{
				_IsDebugEnabled = value;
			}
		}

		public virtual bool IsFixedUpdateEnabled
		{
			get
			{
				return _IsFixedUpdateEnabled;
			}
			set
			{
				_IsFixedUpdateEnabled = value;
			}
		}

		public virtual float FixedUpdateFPS
		{
			get
			{
				return _FixedUpdateFPS;
			}
			set
			{
				_FixedUpdateFPS = value;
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

		public virtual float BoneWeight
		{
			get
			{
				return _BoneWeight;
			}
			set
			{
				_BoneWeight = value;
			}
		}

		public IKMotor()
		{
			_IsEnabled = true;
			_FixedUpdateFPS = 60f;
			_Weight = 1f;
			_BoneWeight = 1f;
		}
	}
}
