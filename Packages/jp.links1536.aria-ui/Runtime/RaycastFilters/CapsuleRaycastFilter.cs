using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Aria.UI.RaycastFilters
{
	public sealed class CapsuleRaycastFilter : RaycastFilterBase
	{
		public float Radius;
		public float Height;
		public float Rotation;

		float ActualHeight
			=> Mathf.Max(Radius * 2, Height);

		float CircleOffset
			=> Mathf.Max(0, ActualHeight * 0.5f - Radius);

		public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			// 親になるキャンバスを取得
			if (!TryGetScaleFactor(out float scaleFactor))
				return false;

			// 座標を取得
			Vector3 position = transform.position;
			if (eventCamera != null)
				position = eventCamera.WorldToScreenPoint(position);

			// 円の判定
			float radius = Radius * scaleFactor;
			Vector2 offset = Matrix4x4.Rotate(transform.rotation).MultiplyPoint(Offset(CircleOffset, Rotation, scaleFactor));
			bool inCircle1 = Vector2.Distance(sp, (Vector2)position + offset) <= radius;
			bool inCircle2 = Vector2.Distance(sp, (Vector2)position - offset) <= radius;

			// 矩形の判定
			// 矩形は回転させず、座標を矩形に合わせて逆回転させる
			Matrix4x4 worldToLocalMatrix = (transform.localToWorldMatrix * Matrix4x4.Rotate(Quaternion.Euler(0, 0, transform.rotation.z + Rotation))).inverse;
			Vector2 localSP = eventCamera != null ? eventCamera.ScreenToWorldPoint(sp) : sp;
			localSP = worldToLocalMatrix.MultiplyPoint(localSP);
			Rect rect = new Rect();
			rect.min = new Vector2(-CircleOffset, -Radius);
			rect.max = new Vector2(+CircleOffset, +Radius);
			bool inRect = rect.Contains(localSP);

			//Debug.Log($"Circle1: {inCircle1}, Circle2: {inCircle2}, Rect: {inRect}");
			return inCircle1 || inCircle2 || inRect;
		}

		static Vector2 Offset(float height, float rotation, float scaleFactor)
			=> new Vector2(Mathf.Cos(rotation * Mathf.Deg2Rad), Mathf.Sin(rotation * Mathf.Deg2Rad)) * height * scaleFactor;

#if UNITY_EDITOR
		Vector2[] GetCorners()
		{
			Vector2 corner1 = new Vector2(+CircleOffset, +Radius);
			Vector2 corner2 = new Vector2(+CircleOffset, -Radius);
			Vector2 corner3 = new Vector2(-CircleOffset, -Radius);
			Vector2 corner4 = new Vector2(-CircleOffset, +Radius);
			return new Vector2[]
			{
				corner1,
				corner2,
				corner3,
				corner4,
			};
		}

		protected override void OnDrawGizmos()
		{
			UnityEditor.Handles.matrix = transform.localToWorldMatrix;
			Vector2 offset = Offset(CircleOffset, Rotation, 1.0f);
			UnityEditor.Handles.DrawWireDisc( offset, Vector3.forward, Radius);
			UnityEditor.Handles.DrawWireDisc(-offset, Vector3.forward, Radius);

			Matrix4x4 matrix = Matrix4x4.Rotate(Quaternion.Euler(0, 0, Rotation));
			UnityEditor.Handles.matrix = transform.localToWorldMatrix * matrix;
			Vector2[] corners = GetCorners();
			UnityEditor.Handles.DrawLines(new Vector3[]
			{
				corners[0], corners[1],
				corners[1], corners[2],
				corners[2], corners[3],
				corners[3], corners[0],
			});
		}
#endif
	}
}
