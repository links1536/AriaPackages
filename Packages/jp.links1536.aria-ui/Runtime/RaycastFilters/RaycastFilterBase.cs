using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Aria.UI.RaycastFilters
{
	public abstract class RaycastFilterBase : MonoBehaviour, ICanvasRaycastFilter
	{
		Canvas m_ParentCanvas;

		protected bool TryGetScaleFactor(out float scaleFactor)
		{
			// 親になるキャンバスを取得
			if (m_ParentCanvas == null) {
				m_ParentCanvas = GetComponentInParent<Canvas>();
				if (m_ParentCanvas == null) {
					scaleFactor = 1;
					return false;
				}
			}
			scaleFactor = m_ParentCanvas.scaleFactor;
			return true;
		}

		protected virtual void OnEnable()
		{
			m_ParentCanvas = GetComponentInParent<Canvas>();
		}

		public abstract bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera);

#if UNITY_EDITOR
		protected abstract void OnDrawGizmos();
#endif

	}
}
