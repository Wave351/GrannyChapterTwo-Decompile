using UnityEngine;

namespace com.ootii.Geometry
{
	public static class QuaternionExt
	{
		public static float EPSILON = 1E-06f;

		public static Quaternion InverseIdentity = new Quaternion(0f, 0f, 0f, -1f);

		public static bool IsEqual(Quaternion rLeft, Quaternion rRight)
		{
			return Mathf.Abs(rLeft.x - rRight.x) <= EPSILON && Mathf.Abs(rLeft.y - rRight.y) <= EPSILON && Mathf.Abs(rLeft.z - rRight.z) <= EPSILON && Mathf.Abs(rLeft.w - rRight.w) <= EPSILON;
		}

		public static bool IsEqual(ref Quaternion rLeft, ref Quaternion rRight)
		{
			return Mathf.Abs(rLeft.x - rRight.x) <= EPSILON && Mathf.Abs(rLeft.y - rRight.y) <= EPSILON && Mathf.Abs(rLeft.z - rRight.z) <= EPSILON && Mathf.Abs(rLeft.w - rRight.w) <= EPSILON;
		}

		public static bool IsIdentity(this Quaternion rThis)
		{
			return rThis.x == 0f && rThis.y == 0f && rThis.z == 0f && (rThis.w == 1f || rThis.w == -1f);
		}

		public static Quaternion RotationTo(this Quaternion rFrom, Quaternion rTo)
		{
			return default(Quaternion);
		}

		public static Quaternion OrientTo(this Quaternion rFrom, Quaternion rTo)
		{
			return default(Quaternion);
		}

		public static Quaternion Subtract(this Quaternion rLHS, Quaternion rRHS)
		{
			return default(Quaternion);
		}

		public static Quaternion Negate(this Quaternion rThis)
		{
			return default(Quaternion);
		}

		public static Quaternion Conjugate(this Quaternion rThis)
		{
			return new Quaternion(0f - rThis.x, 0f - rThis.y, 0f - rThis.z, rThis.w);
		}

		public static Vector3 Forward(this Quaternion rThis)
		{
			return default(Vector3);
		}

		public static Vector3 Up(this Quaternion rThis)
		{
			return default(Vector3);
		}

		public static Vector3 Right(this Quaternion rThis)
		{
			return default(Vector3);
		}

		public static Quaternion FromToRotation(Vector3 u, Vector3 v)
		{
			return default(Quaternion);
		}

		public static void DecomposeSwingTwist(this Quaternion rThis, Vector3 rAxis, ref Quaternion rSwing, ref Quaternion rTwist)
		{
			Vector3 lAxis = Vector3.Normalize(rAxis);
			float lDot = lAxis.x * rThis.x + lAxis.y * rThis.y + lAxis.z * rThis.z;
			Quaternion lTwist = new Quaternion(lAxis.x * lDot, lAxis.y * lDot, lAxis.z * lDot, rThis.w);
			float lMagnitude = Mathf.Sqrt(lTwist.x * lTwist.x + lTwist.y * lTwist.y + lTwist.z * lTwist.z + lTwist.w * lTwist.w);
			if (lMagnitude < Mathf.Epsilon)
			{
				lTwist = Quaternion.identity;
			}
			else
			{
				lTwist = new Quaternion(lTwist.x / lMagnitude, lTwist.y / lMagnitude, lTwist.z / lMagnitude, lTwist.w / lMagnitude);
			}
			rTwist = lTwist;
			rSwing = rThis * Quaternion.Inverse(lTwist);
		}

		public static void DecomposeTwistSwingAxisAngles(this Quaternion rThis, Vector3 rTwistAxis, ref float rTwistAngle, ref Vector3 rSwingAxis, ref float rSwingAngle)
		{
		}

		public static Quaternion FromString(this Quaternion rThis, string rString)
		{
			string[] lValues = Vector3Ext.SplitVectorString(rString);
			if (lValues == null || lValues.Length != 4)
			{
				return rThis;
			}
			return new Quaternion(float.Parse(lValues[0]), float.Parse(lValues[1]), float.Parse(lValues[2]), float.Parse(lValues[3]));
		}
	}
}
