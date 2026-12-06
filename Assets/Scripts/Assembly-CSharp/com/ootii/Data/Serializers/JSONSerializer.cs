using com.ootii.Helpers;
using com.ootii.Geometry;
using System.Reflection;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEngine;
using com.ootii.Utilities;

namespace com.ootii.Data.Serializers
{
	public class JSONSerializer
	{
		public const string RootObjectID = "[OOTII_ROOT]";

		public static GameObject RootObject;

		public static string Serialize(object rObject, bool rIncludeProperties)
		{
			return null;
		}

		public static string SerializeValue(string rName, object rValue)
		{
			return null;
		}

		public static Type GetType(string rJSON)
		{
			JSONNode lNode = JSONNode.Parse(rJSON);
			if (lNode == null)
			{
				return null;
			}
			string lTypeString = lNode["__Type"].Value;
			if (string.IsNullOrEmpty(lTypeString))
			{
				return null;
			}
			bool lUpdateType;
			return AssemblyHelper.ResolveType(lTypeString, out lUpdateType);
		}

		public static Type GetType(string rJSON, string rTypeKey, out bool rUpdateType)
		{
			rUpdateType = false;
			JSONNode lNode = JSONNode.Parse(rJSON);
			if (lNode == null)
			{
				return null;
			}
			string lTypeString = lNode[rTypeKey].Value;
			if (string.IsNullOrEmpty(lTypeString))
			{
				return null;
			}
			return AssemblyHelper.ResolveType(lTypeString, out rUpdateType);
		}

		public static T DeserializeValue<T>(string rJSON)
		{
			return default(T);
		}

		public static T Deserialize<T>(string rJSON)
		{
			object lObject = Deserialize(rJSON);
			if (lObject == null)
			{
				return default(T);
			}
			return (T)lObject;
		}

		public static object Deserialize(string rJSON)
		{
			JSONNode lNode = JSONNode.Parse(rJSON);
			if (lNode == null)
			{
				return null;
			}
			string lTypeString = lNode["__Type"].Value;
			if (string.IsNullOrEmpty(lTypeString))
			{
				return null;
			}
			bool lUpdateType;
			Type lType = AssemblyHelper.ResolveType(lTypeString, out lUpdateType);
			if (lType == null)
			{
				return null;
			}
			if (lType.IsPrimitive || lType == typeof(string))
			{
				return DeserializeValue(lType, lNode["__Value"]);
			}
			object lObject = Activator.CreateInstance(lType);
			if (lObject == null)
			{
				return null;
			}
			PropertyInfo[] lProperties = lObject.GetType().GetProperties();
			for (int i = 0; i < lProperties.Length; i++)
			{
				PropertyInfo lProperty = lProperties[i];
				if (!lProperty.CanWrite)
				{
					continue;
				}
				object[] lAttributes = lProperty.GetCustomAttributes(typeof(SerializationIgnoreAttribute), true);
				if (lAttributes != null && lAttributes.Length != 0)
				{
					continue;
				}
				JSONNode lValueNode = lNode[lProperty.Name];
				if (lValueNode != null)
				{
					object lValue = DeserializeValue(lProperty.PropertyType, lValueNode);
					if (lValue != null)
					{
						lProperty.SetValue(lObject, lValue, null);
					}
				}
			}
			FieldInfo[] lFields = lObject.GetType().GetFields();
			for (int i = 0; i < lFields.Length; i++)
			{
				FieldInfo lField = lFields[i];
				if (lField.IsInitOnly || lField.IsLiteral)
				{
					continue;
				}
				object[] lAttributes = lField.GetCustomAttributes(typeof(NonSerializedAttribute), true);
				if (lAttributes != null && lAttributes.Length != 0)
				{
					continue;
				}
				JSONNode lValueNode = lNode[lField.Name];
				if (lValueNode != null)
				{
					object lValue = DeserializeValue(lField.FieldType, lValueNode);
					if (lValue != null)
					{
						lField.SetValue(lObject, lValue);
					}
				}
			}
			return lObject;
		}

		public static void DeserializeInto(string rJSON, ref object rObject)
		{
			if (string.IsNullOrEmpty(rJSON))
			{
				return;
			}
			JSONNode lNode = JSONNode.Parse(rJSON);
			if (lNode == null || lNode.Count == 0)
			{
				return;
			}
			if (rObject == null)
			{
				string lTypeString = lNode["__Type"].Value;
				if (string.IsNullOrEmpty(lTypeString))
				{
					return;
				}
				bool lUpdateType;
				rObject = Activator.CreateInstance(AssemblyHelper.ResolveType(lTypeString, out lUpdateType));
				if (rObject == null)
				{
					return;
				}
			}
			FieldInfo[] lFields = rObject.GetType().GetFields();
			for (int i = 0; i < lFields.Length; i++)
			{
				FieldInfo lField = lFields[i];
				if (lField.IsInitOnly || lField.IsLiteral)
				{
					continue;
				}
				object[] lAttributes = lField.GetCustomAttributes(typeof(NonSerializedAttribute), true);
				if (lAttributes != null && lAttributes.Length != 0)
				{
					continue;
				}
				JSONNode lValueNode = lNode[lField.Name];
				if (lValueNode != null)
				{
					object lValue = DeserializeValue(lField.FieldType, lValueNode);
					if (lValue != null)
					{
						lField.SetValue(rObject, lValue);
					}
				}
			}
			PropertyInfo[] lProperties = rObject.GetType().GetProperties();
			for (int i = 0; i < lProperties.Length; i++)
			{
				PropertyInfo lProperty = lProperties[i];
				if (!lProperty.CanWrite)
				{
					continue;
				}
				object[] lAttributes = lProperty.GetCustomAttributes(typeof(SerializationIgnoreAttribute), true);
				if (lAttributes != null && lAttributes.Length != 0)
				{
					continue;
				}
				JSONNode lValueNode = lNode[lProperty.Name];
				if (lValueNode != null)
				{
					object lValue = DeserializeValue(lProperty.PropertyType, lValueNode);
					if (lValue != null)
					{
						lProperty.SetValue(rObject, lValue, null);
					}
				}
			}
		}

		private static string SerializeValue(object rValue)
		{
			return null;
		}

		private static object DeserializeValue(Type rType, JSONNode rValue)
		{
			if (rValue == null)
			{
				if (rType != null && rType.IsValueType)
				{
					return Activator.CreateInstance(rType);
				}
				return null;
			}
			if (rType == typeof(string))
			{
				return rValue.Value;
			}
			if (rType == typeof(int))
			{
				return rValue.AsInt;
			}
			if (rType == typeof(float))
			{
				return rValue.AsFloat;
			}
			if (rType == typeof(bool))
			{
				return rValue.AsBool;
			}
			if (rType == typeof(Vector2))
			{
				return Vector2.zero.FromString(rValue.Value);
			}
			if (rType == typeof(Vector3))
			{
				return Vector3.zero.FromString(rValue.Value);
			}
			if (rType == typeof(Vector4))
			{
				return Vector4.zero.FromString(rValue.Value);
			}
			if (rType == typeof(Quaternion))
			{
				return Quaternion.identity.FromString(rValue.Value);
			}
			if (rType == typeof(HumanBodyBones))
			{
				return (HumanBodyBones)rValue.AsInt;
			}
			if (rType == typeof(Transform))
			{
				string lPath = rValue.Value;
				Transform lTransform = FindTransform(lPath);
				if (lTransform == null)
				{
					Debug.LogWarning("ootii.JSONSerializer.DeserializeValue - Transform name '" + lPath + "' not found, resulting in null");
					return null;
				}
				return lTransform;
			}
			if (rType == typeof(GameObject))
			{
				string lPath = rValue.Value;
				Transform lTransform = FindTransform(lPath);
				if (lTransform == null)
				{
					Debug.LogWarning("ootii.JSONSerializer.DeserializeValue - GameObject name '" + lPath + "' not found, resulting in null");
					return null;
				}
				return lTransform.gameObject;
			}
			if (typeof(Component) == rType || typeof(Component).IsAssignableFrom(rType))
			{
				string lPath = rValue.Value;
				Transform lTransform = FindTransform(lPath);
				if (lTransform == null)
				{
					Debug.LogWarning("ootii.JSONSerializer.DeserializeValue - Component  name '" + lPath + "' not found, resulting in null");
					return null;
				}
				return lTransform.gameObject.GetComponent(rType);
			}
			if (typeof(IList).IsAssignableFrom(rType))
			{
				JSONArray lArray = rValue.AsArray;
				IList lList = null;
				Type lItemType = rType;
				if (!rType.IsGenericType)
				{
					if (rType.IsArray)
					{
						lItemType = rType.GetElementType();
						if (lItemType != null)
						{
							lList = Array.CreateInstance(lItemType, lArray.Count);
						}
					}
				}
				else
				{
					lItemType = rType.GetGenericArguments()[0];
					lList = Activator.CreateInstance(rType) as IList;
				}
				for (int i = 0; i < lArray.Count; i++)
				{
					object lItem = DeserializeValue(lItemType, lArray[i]);
					if (lList != null)
					{
						if (i < lList.Count)
						{
							lList[i] = lItem;
						}
						else
						{
							lList.Add(lItem);
						}
					}
				}
				return lList;
			}
			if (typeof(IDictionary).IsAssignableFrom(rType))
			{
				if (!rType.IsGenericType)
				{
					return null;
				}
				Type lKeyType = rType.GetGenericArguments()[0];
				Type lValueType = rType.GetGenericArguments()[1];
				IDictionary lDictionary = Activator.CreateInstance(rType) as IDictionary;
				if (lDictionary == null)
				{
					return null;
				}
				JSONArray lArray = rValue.AsArray;
				for (int i = 0; i < lArray.Count; i++)
				{
					JSONNode lItem = lArray[i];
					JSONClass lObject = lItem.AsObject;
					if (lObject == null)
					{
						break;
					}
					foreach (KeyValuePair<string, JSONNode> lPair in lObject)
					{
						object lKey = DeserializeValue(lKeyType, (JSONNode)lPair.Key);
						object lValue = DeserializeValue(lValueType, lItem[lPair.Key]);
						if (lDictionary.Contains(lKey))
						{
							lDictionary[lKey] = lValue;
						}
						else
						{
							lDictionary.Add(lKey, lValue);
						}
					}
				}
				return lDictionary;
			}
			if (rType == typeof(AnimationCurve) && rValue.Value.Length > 0)
			{
				return SerializationHelper.GetAnimationCurve(rValue.Value);
			}
			return Deserialize(rValue.ToString());
		}

		private static bool IsSimpleType(Type rType)
		{
			return rType == typeof(string) || rType == typeof(int) || rType == typeof(float) || rType == typeof(bool) || rType == typeof(Vector2) || rType == typeof(Vector3) || rType == typeof(Vector4) || rType == typeof(Quaternion) || rType == typeof(HumanBodyBones) || rType == typeof(Transform);
		}

		public static string GetFullPath(Transform rTransform)
		{
			return null;
		}

		public static string ReplaceFirst(string rText, string rSearch, string rReplace)
		{
			return null;
		}

		// Shared path lookup used by the Transform / GameObject / Component branches of DeserializeValue:
		// "[OOTII_ROOT]/a/b" is resolved under RootObject, anything else through GameObject.Find.
		private static Transform FindTransform(string rPath)
		{
			if (rPath == null)
			{
				return null;
			}
			if (rPath.Contains("[OOTII_ROOT]") && RootObject != null)
			{
				string lPath = rPath.Replace("[OOTII_ROOT]", "");
				if (lPath.Length > 0 && lPath.Substring(0, 1) == "/")
				{
					lPath = lPath.Substring(1);
				}
				if (lPath.Length == 0)
				{
					return RootObject.transform;
				}
				return RootObject.transform.Find(lPath);
			}
			GameObject lObject = GameObject.Find(rPath);
			if (lObject != null)
			{
				return lObject.transform;
			}
			return null;
		}
	}
}
