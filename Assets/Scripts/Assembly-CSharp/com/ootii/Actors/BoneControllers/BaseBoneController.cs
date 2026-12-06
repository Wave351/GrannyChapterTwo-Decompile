using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Base;

namespace com.ootii.Actors.BoneControllers
{
	public abstract class BaseBoneController : BaseMonoObject
	{
		public List<Transform> BoneTransforms;

		public abstract IKBone GetBone(string rBoneName);

		public abstract IKBone GetBone(Transform rBone);

		public abstract IKBone GetBone(HumanBodyBones rBone);

		public abstract IKBone TestPointCollision(Vector3 rPoint);

		public abstract bool TestRayCollision(Vector3 rStart, Vector3 rDirection, float rRange, out IKBone rHitBone, out Vector3 rHitPoint);

		public abstract void ResetBindPose();

		public abstract IKMotor GetMotor(string rName);

		public abstract IKMotor GetMotor(Type rType);

		public abstract T GetMotor<T>() where T : IKMotor;

		public abstract T GetMotor<T>(string rName) where T : IKMotor;

		public abstract void EnableMotors<T>(bool rEnable) where T : IKMotor;

		public static string CleanBoneName(string rBoneName)
		{
			int lIndex = rBoneName.IndexOf(':');
			if (lIndex >= 0)
			{
				rBoneName = rBoneName.Substring(lIndex + 1);
			}
			string lName = Regex.Replace(rBoneName, "(\\P{Ll})(\\P{Ll}\\p{Ll})", "$1 $2");
			return Regex.Replace(lName, "(\\p{Ll})(\\P{Ll})", "$1 $2");
		}
	}
}
