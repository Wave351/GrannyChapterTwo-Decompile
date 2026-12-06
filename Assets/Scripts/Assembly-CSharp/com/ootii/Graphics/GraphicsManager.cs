using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace com.ootii.Graphics
{
	[ExecuteInEditMode]
	public class GraphicsManager : MonoBehaviour
	{
		public class Octahedron
		{
			public Vector3[] Vertices;

			public int[] Triangles;

			private Vector3[] CreateVertices()
			{
				return null;
			}

			private int[] CreateTriangles()
			{
				return null;
			}
		}

		private class Icosahedron
		{
			public Vector3[] Vertices;

			public int[] Triangles;

			private Vector3[] CreateVertices()
			{
				return null;
			}

			private int[] CreateTriangles()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GraphicsManager _003C_003E4__this;

			private WaitForEndOfFrame _003ClWait_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStart_003Ed__37(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private static Material mSimpleMaterial;

		private static List<Vector3> mVectors1;

		private static List<Vector3> mVectors2;

		private static Stopwatch mInternalTimer;

		private static List<Line> mLines;

		private static List<Triangle> mTriangles;

		private static List<Text> mText;

		private static string mShader;

		private static Font mFont;

		private static Dictionary<Font, TextFont> mFonts;

		private static Octahedron mOctahedron;

		public string _DefaultShader;

		public Font _DefaultFont;

		public bool _DrawToSceneView;

		public bool _DrawToGameView;

		protected bool mIsSceneActive;

		private static float InternalTime => 0f;

		public string DefaultShader
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Font DefaultFont
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool DrawToSceneView
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool DrawToGameView
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int LineCount => 0;

		public int TriangleCount => 0;

		public int TextCount => 0;

		private GraphicsManager()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__37))]
		public IEnumerator Start()
		{
			return null;
		}

		protected void OnPostRender()
		{
		}

		public static void ClearGraphics()
		{
		}

		public static void ClearText()
		{
		}

		public static void DrawLine(Vector3 rStart, Vector3 rEnd, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawLines(List<Vector3> rLines, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawTriangle(Vector3 rPoint1, Vector3 rPoint2, Vector3 rPoint3, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawBox(Vector3 rCenter, float rWidth, float rHeight, float rDepth, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawBox(Bounds rBounds, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawCollider(BoxCollider rColldier, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCollider(BoxCollider rColldier, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawCircle(Vector3 rCenter, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawCircle(Vector3 rCenter, float rRadius, Color rColor, Vector3 rNormal, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCircle(Vector3 rCenter, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCircle(Vector3 rCenter, float rRadius, Color rColor, Vector3 rNormal, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCone(Vector3 rPosition, Vector3 rDirection, float rDistance, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawArc(Vector3 rCenter, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawArc(Vector3 rCenter, Vector3 rNormal, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidArc(Vector3 rCenter, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidArc(Vector3 rCenter, Vector3 rNormal, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCenteredArc(Vector3 rCenter, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawSolidCenteredArc(Vector3 rCenter, Vector3 rNormal, Vector3 rFrom, float rAngle, float rRadius, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawArrow(Vector3 rStart, Vector3 rEnd, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawFrustum(Vector3 rPosition, Quaternion rRotation, float rHAngle, float rVAngle, float rMinDistance, float rMaxDistance, Color rColor, bool rIsSpherical = true)
		{
		}

		public static void DrawSolidFrustum(Vector3 rPosition, Quaternion rRotation, float rHAngle, float rVAngle, float rMinDistance, float rMaxDistance, Color rColor, bool rIsSpherical = true)
		{
		}

		public static void DrawPoint(Vector3 rCenter, Color rColor, Transform rTransform = null, float rDuration = 0f)
		{
		}

		public static void DrawQuaternion(Vector3 rCenter, Quaternion rRotation, float rScale = 1f, float rDuration = 0f)
		{
		}

		public static void DrawCapsule(Vector3 rStart, Vector3 rEnd, float rRadius, Color rColor, float rDuration = 0f)
		{
		}

		public static void DrawSphere(Vector3 rCenter, float rRadius, Color rColor, float rDuration = 0f)
		{
		}

		public static void DrawTexture(Texture rTexture, Vector3 rPosition, float rWidth, float rHeight)
		{
		}

		public static void DrawTexture(Texture rTexture, Vector2 rPosition, float rWidth, float rHeight)
		{
		}

		public static void DrawText(string rText, Vector3 rPosition, Color rColor, float rDuration = 0f)
		{
		}

		public static void DrawText(string rText, Vector3 rPosition, Color rColor, Font rFont, float rDuration = 0f)
		{
		}

		public static bool AddFont(Font rFont)
		{
			return false;
		}

		private static void RenderLines()
		{
		}

		private static void RenderTriangles()
		{
		}

		private static void RenderText()
		{
		}

		private static void CreateMaterials()
		{
		}

		private static TextCharacter GetCharacterPixels(Font rFont, char rCharacter)
		{
			return null;
		}

		private static Color[] RotatePixelsLeft(Color[] rArray, int rWidth, int rHeight)
		{
			return null;
		}

		private static Color[] FlipPixelsHorizontally(Color[] rArray, int rWidth, int rHeight)
		{
			return null;
		}

		private static Color[] FlipPixelsVertically(Color[] rArray, int rWidth, int rHeight)
		{
			return null;
		}
	}
}
