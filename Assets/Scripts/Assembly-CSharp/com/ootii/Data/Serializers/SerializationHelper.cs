// Ported from Annotated-Pseudocode-ootii/com.ootii.Data.Serializers.SerializationHelper.c (Granny: Chapter Two, IL2CPP x64).
using System.Globalization;
using System.Text;
using UnityEngine;

namespace com.ootii.Data.Serializers
{
	public static class SerializationHelper
	{
		public static string Serialize(this float lValue)
		{
			return lValue.ToString("G8", CultureInfo.InvariantCulture);
		}

		public static string Serialize(this int lValue)
		{
			return lValue.ToString(CultureInfo.InvariantCulture);
		}

		public static string Serialize(this Vector2 lValue)
		{
			return "(" + lValue.x.Serialize() + "," + lValue.y.Serialize() + ")";
		}

		public static string Serialize(this Vector3 lValue)
		{
			return "(" + lValue.x.Serialize() + ", " + lValue.y.Serialize() + ", " + lValue.z.Serialize() + ")";
		}

		public static string Serialize(this Vector4 lValue)
		{
			return "(" + lValue.x.Serialize() + ", " + lValue.y.Serialize() + ", " + lValue.z.Serialize() + ", " + lValue.w.Serialize() + ")";
		}

		public static string Serialize(this Quaternion lValue)
		{
			return "(" + lValue.x.Serialize() + ", " + lValue.y.Serialize() + ", " + lValue.z.Serialize() + ", " + lValue.w.Serialize() + ")";
		}

		// Keys are "time|value|leftMode|inTangent|outTangent|rightMode" joined with ';'.
		public static string Serialize(this AnimationCurve rCurve)
		{
			if (rCurve == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < rCurve.keys.Length; i++)
			{
				Keyframe keyframe = rCurve.keys[i];
				stringBuilder.Append(keyframe.time.ToString("f5", CultureInfo.InvariantCulture) + "|" + keyframe.value.ToString("f5", CultureInfo.InvariantCulture) + "|" + GetLeftTangentMode(rCurve, i).ToString() + "|" + keyframe.inTangent.ToString("f5", CultureInfo.InvariantCulture) + "|" + keyframe.outTangent.ToString("f5", CultureInfo.InvariantCulture) + "|" + GetRightTangentMode(rCurve, i).ToString());
				if (i < rCurve.keys.Length - 1)
				{
					stringBuilder.Append(";");
				}
			}
			return stringBuilder.ToString();
		}

		public static AnimationCurve GetAnimationCurve(string rValue)
		{
			AnimationCurve animationCurve = null;
			if (rValue.Length > 0)
			{
				animationCurve = new AnimationCurve();
				string[] array = rValue.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split('|');
					if (array2.Length != 5 && array2.Length != 6)
					{
						continue;
					}
					float result = 0f;
					Keyframe key = default(Keyframe);
					if (float.TryParse(array2[0], NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						key.time = result;
					}
					if (float.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						key.value = result;
					}
					if (float.TryParse(array2[3], NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						key.inTangent = result;
					}
					if (float.TryParse(array2[4], NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						key.outTangent = result;
					}
					// Five-part keys are parsed but never added, as in the original.
					if (array2.Length == 6)
					{
						int keyIndex = animationCurve.AddKey(key);
						int result2 = 0;
						if (int.TryParse(array2[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
						{
							SetLeftTangentMode(animationCurve, keyIndex, result2);
						}
						if (int.TryParse(array2[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
						{
							SetRightTangentMode(animationCurve, keyIndex, result2);
						}
					}
				}
			}
			return animationCurve;
		}

		// The tangent-mode helpers are empty / return 0 in this build (editor-only in ootii).
		private static void SetLeftTangentMode(AnimationCurve rCurve, int rIndex, int rTangentMode)
		{
		}

		private static void SetRightTangentMode(AnimationCurve rCurve, int rIndex, int rTangentMode)
		{
		}

		private static int GetLeftTangentMode(AnimationCurve rCurve, int rIndex)
		{
			return 0;
		}

		public static int GetRightTangentMode(AnimationCurve rCurve, int rIndex)
		{
			return 0;
		}
	}
}
