using com.ootii.Data.Serializers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.BoneControllers
{
	[Serializable]
	[ExecuteInEditMode]
	[AddComponentMenu("ootii/Bone Controller")]
	public class BoneController : BaseBoneController, ISerializationCallbackReceiver
	{
		[NonSerialized]
		public static bool EditorForceRepaint;

		public static int MaxIterations;

		public Transform _RootTransform;

		protected BoneControllerBone mRoot;

		public List<BoneControllerBone> Bones;

		[NonSerialized]
		public List<BoneControllerMotor> Motors;

		[SerializeField]
		public List<string> MotorDefinitions;

		public string EditorBoneFilters;

		public bool EditorShowBones;

		protected string[] mBoneFilters;

		public bool EditorShowBoneLimits;

		public bool EditorShowBoneColliders;

		public bool EditorAutoScaleHandles;

		public bool EditorShowSelectedBones;

		public bool EditorForceTrueColliders;

		public bool EditorForceTrueBoxColliders;

		public float EditorLastTime;

		public float EditorDeltaTime;

		private bool mRaiseOnAfterDeserialize;

		private static GUIStyle sRowStyle;

		private static GUIStyle sTitleRowStyle;

		private static GUIStyle sSelectedRowStyle;

		private static Texture sItemSelector;

		public Transform RootTransform
		{
			get
			{
				return _RootTransform;
			}
			set
			{
				_RootTransform = value;
			}
		}

		public BoneControllerBone Root => mRoot;

		public static GUIStyle RowStyle => null;

		public static GUIStyle TitleRowStyle => null;

		public static GUIStyle SelectedRowStyle => null;

		public static Texture ItemSelector => null;

		private void Awake()
		{
			if (mRaiseOnAfterDeserialize)
			{
				OnAfterDeserializeCore();
				mRaiseOnAfterDeserialize = false;
			}
		}

		private void Start()
		{
		}

		public void InitializeRoot(Transform rRoot)
		{
		}

		public void InitializeBone(BoneControllerBone rBone)
		{
		}

		public override IKBone GetBone(string rBoneName)
		{
			return null;
		}

		public override IKBone GetBone(Transform rBone)
		{
			return null;
		}

		public override IKBone GetBone(HumanBodyBones rBone)
		{
			return null;
		}

		private BoneControllerBone GetChildBone(BoneControllerBone rParent, string rBoneName)
		{
			return null;
		}

		private BoneControllerBone GetChildBone(BoneControllerBone rParent, Transform rBoneTransform)
		{
			return null;
		}

		public BoneControllerBone AddBone(BoneControllerBone rParent)
		{
			return null;
		}

		public void RemoveBone(BoneControllerBone rBone)
		{
		}

		private void RemoveBoneChildren(BoneControllerBone rParent)
		{
		}

		public override IKBone TestPointCollision(Vector3 rPoint)
		{
			return null;
		}

		public override bool TestRayCollision(Vector3 rStart, Vector3 rDirection, float rRange, out IKBone rHitBone, out Vector3 rHitPoint)
		{
			rHitBone = null;
			rHitPoint = default(Vector3);
			return false;
		}

		public bool TestBoneNameFilter(string rName)
		{
			return false;
		}

		public override void ResetBindPose()
		{
		}

		public override IKMotor GetMotor(string rName)
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].Name == rName)
				{
					return Motors[i];
				}
			}
			return null;
		}

		public override IKMotor GetMotor(Type rType)
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == rType)
				{
					return Motors[i];
				}
			}
			return null;
		}

		public virtual List<IKMotor> GetMotors(Type rType)
		{
			List<IKMotor> lMotors = null;
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == rType)
				{
					if (lMotors == null)
					{
						lMotors = new List<IKMotor>();
					}
					lMotors.Add(Motors[i]);
				}
			}
			return lMotors;
		}

		public override T GetMotor<T>()
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == typeof(T))
				{
					return Motors[i] as T;
				}
			}
			return null;
		}

		public virtual List<T> GetMotors<T>() where T : BoneControllerMotor
		{
			List<T> lMotors = null;
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == typeof(T))
				{
					if (lMotors == null)
					{
						lMotors = new List<T>();
					}
					lMotors.Add(Motors[i] as T);
				}
			}
			return lMotors;
		}

		public override T GetMotor<T>(string rName)
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == typeof(T) && Motors[i].Name == rName)
				{
					return Motors[i] as T;
				}
			}
			return null;
		}

		public virtual List<T> GetMotors<T>(string rName) where T : BoneControllerMotor
		{
			List<T> lMotors = null;
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == typeof(T) && Motors[i].Name == rName)
				{
					if (lMotors == null)
					{
						lMotors = new List<T>();
					}
					lMotors.Add(Motors[i] as T);
				}
			}
			return lMotors;
		}

		public override void EnableMotors<T>(bool rEnable)
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == typeof(T))
				{
					Motors[i].IsEnabled = rEnable;
				}
			}
		}

		public void EnableMotors(Type rType, bool rEnable)
		{
			for (int i = 0; i < Motors.Count; i++)
			{
				if (Motors[i].GetType() == rType)
				{
					Motors[i].IsEnabled = rEnable;
				}
			}
		}

		public void Update()
		{
		}

		public void LateUpdate()
		{
			if (mRaiseOnAfterDeserialize)
			{
				OnAfterDeserializeCore();
				mRaiseOnAfterDeserialize = false;
			}
			if (mRoot == null)
			{
				return;
			}
			for (int i = 0; i < Motors.Count; i++)
			{
				BoneControllerMotor lMotor = Motors[i];
				if (lMotor.IsEnabled && (Application.isPlaying || lMotor.IsEditorEnabled))
				{
					lMotor.UpdateMotor();
				}
			}
			mRoot.Update();
		}

		public virtual void SetBoneColliders(string rType, int rDetailLevel)
		{
		}

		public virtual void SetBoneColliders(int rDetailLevel)
		{
		}

		public virtual void SetHumanoidBoneColliders(int rDetailLevel)
		{
		}

		protected void SetBoneBoxCollider(HumanBodyBones rBoneID, bool rTestForExisting)
		{
		}

		protected void SetBoneBoxCollider(BoneControllerBone rBone, bool rTestForExisting)
		{
		}

		protected void SetBoneCapsuleCollider(HumanBodyBones rBoneID, bool rTestForExisting)
		{
		}

		protected void SetBoneCapsuleCollider(HumanBodyBones rBoneID, float rWidthMultiplier, bool rTestForExisting)
		{
		}

		protected void SetBoneCapsuleCollider(BoneControllerBone rBone, float rWidthMultiplier, bool rTestForExisting)
		{
		}

		protected void SetBoneSphereCollider(HumanBodyBones rBoneID, bool rTestForExisting)
		{
		}

		protected void SetBoneSphereCollider(HumanBodyBones rBoneID, float rRadiusMultiplier, bool rCenter, bool rTestForExisting)
		{
		}

		protected void SetBoneSphereCollider(BoneControllerBone rBone, float rRadiusMultiplier, bool rCenter, bool rTestForExisting)
		{
		}

		public virtual void RemoveBoneColliders(int rDetailLevel)
		{
		}

		public virtual void SetBoneJoints(string rType, int rDetailLevel)
		{
		}

		public virtual void SetBoneJoints(int rDetailLevel)
		{
		}

		public virtual void SetHumanoidBoneJoints(int rDetailLevel)
		{
		}

		public virtual void RemoveBoneJoints(int rDetailLevel)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			mRaiseOnAfterDeserialize = true;
		}

		private void OnAfterDeserializeCore()
		{
			if (base.gameObject == null)
			{
				return;
			}
			if (BoneTransforms == null)
			{
				BoneTransforms = new List<Transform>();
			}
			BoneTransforms.Clear();
			if (Bones != null)
			{
				if (Bones.Count > 0)
				{
					mRoot = Bones[0];
				}
				for (int i = Bones.Count - 1; i >= 0; i--)
				{
					Bones[i].OnAfterSkeletonDeserialized(this);
				}
				for (int j = 0; j < Bones.Count; j++)
				{
					BoneTransforms.Add(Bones[j]._Transform);
				}
			}
			BoneTransforms.Add(base.gameObject.transform);
			Motors.Clear();
			for (int k = 0; k < MotorDefinitions.Count; k++)
			{
				BoneControllerMotor lMotor = JSONSerializer.Deserialize<BoneControllerMotor>(MotorDefinitions[k].Replace(".Objects.", ".Actors."));
				lMotor.OnAfterSkeletonDeserialized(this);
				Motors.Add(lMotor);
			}
		}

		public bool OnSceneGUI()
		{
			return false;
		}

		public Transform GetPrefabTransform(string rBoneName)
		{
			return null;
		}

		public bool RenderBoneList(List<BoneControllerBone> rBones, ref int rSelectedBoneIndex, ref BoneControllerBone rSceneSelectedBone)
		{
			return false;
		}

		public static Transform FindTransform(Transform rParent, string rBoneName)
		{
			return null;
		}

		private static Transform FindChildTransform(Transform rParent, string rBoneName)
		{
			return null;
		}

		public BoneController()
		{
			Bones = new List<BoneControllerBone>();
			Motors = new List<BoneControllerMotor>();
			MotorDefinitions = new List<string>();
			EditorBoneFilters = "IK_|FK_";
			EditorShowBones = true;
			EditorShowBoneLimits = true;
			EditorAutoScaleHandles = true;
			EditorForceTrueBoxColliders = true;
		}

		static BoneController()
		{
			EditorForceRepaint = false;
			MaxIterations = 10;
		}
	}
}
