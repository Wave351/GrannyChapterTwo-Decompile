using System;

namespace com.ootii.Base
{
	[Serializable]
	public class BaseObject : IBaseObject
	{
		public GUIDChangedDelegate GUIDChangedEvent;

		public string _GUID = "";

		public string _Name = "";

		public virtual string GUID
		{
			get
			{
				if (_GUID.Length == 0)
				{
					_GUID = Guid.NewGuid().ToString();
				}
				return _GUID;
			}
			set
			{
				if (value != null && value.Length != 0)
				{
					string lOldGUID = _GUID;
					_GUID = value;
					if (lOldGUID.Length > 0 && value != lOldGUID)
					{
						OnGUIDChanged(lOldGUID, _GUID);
					}
				}
			}
		}

		public virtual string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

		public BaseObject()
		{
		}

		public BaseObject(string rGUID)
		{
			_GUID = rGUID;
		}

		public string GenerateGUID()
		{
			_GUID = Guid.NewGuid().ToString();
			return _GUID;
		}

		public virtual void OnGUIDChanged(string rOldGUID, string rNewGUID)
		{
			if (GUIDChangedEvent != null)
			{
				GUIDChangedEvent(rOldGUID, rNewGUID);
			}
		}
	}
}
