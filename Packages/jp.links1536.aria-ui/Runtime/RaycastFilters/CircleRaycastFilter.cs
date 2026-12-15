using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Aria.UI.RaycastFilters
{
	public sealed class CircleRaycastFilter : RaycastFilterBase
	{
		public float Radius;

		public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			// 親になるキャンバスを取得
			if (!TryGetScaleFactor(out float scaleFactor))
				return false;

			// 座標を取得
			Vector3 position = transform.position;
			if (eventCamera != null)
				position = eventCamera.WorldToScreenPoint(position);

			// 画面上の距離を測る
			float radius = Radius * scaleFactor;
			float distance = Vector2.Distance(sp, position);

			//Debug.Log($"SP: {sp} Transform: {position} ({distance})");
			return distance <= radius;
		}

#if UNITY_EDITOR
		protected override void OnDrawGizmos()
		{
			UnityEditor.Handles.matrix = transform.localToWorldMatrix;
			UnityEditor.Handles.DrawWireDisc(Vector3.zero, Vector3.forward, Radius);
		}
#endif
	}
}
