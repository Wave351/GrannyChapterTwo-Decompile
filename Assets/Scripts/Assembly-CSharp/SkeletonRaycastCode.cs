using UnityEngine;
using com.ootii.Actors.BoneControllers;

public partial class SkeletonRaycastCode : SceneCode
{
	private GameObject mHuman;
	private BoneController mSkeleton;
	private GameObject mGun1;
	private float mGun1Up;
	private float mGun1Right;
	private Vector3 mGun1Position;
	private bool mGun1IsActive;
	private IKBone mHitBone;
	private Vector3 mHitPoint;
}
