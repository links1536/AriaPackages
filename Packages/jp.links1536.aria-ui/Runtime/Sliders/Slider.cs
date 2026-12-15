using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Aria.UI.Sliders
{
	public class Slider : UIBehaviour, IPointerDownHandler, IDragHandler
	{
		[SerializeField] RectTransform m_BackgroundRectTransform;
		[SerializeField] Image m_FillImage;
		[SerializeField] RectTransform m_HandleRectTransform;

		[SerializeField, Range(0f, 1f)] float m_Value = 0.5f;

		Camera m_CanvasCamera;

		public float Value
		{
			get => m_Value;
			set
			{
				m_Value = Mathf.Clamp01(value);
				OnChangeValue?.Invoke(m_Value);
				UpdateSliderVisuals();
			}
		}

		public event System.Action<float> OnChangeValue;

		protected override void OnEnable()
		{
			base.OnEnable();

			// CanvasのRender ModeがScreen Space - Cameraの場合に必要
			Canvas canvas = GetComponentInParent<Canvas>();
			if (canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera) {
				m_CanvasCamera = canvas.worldCamera;
			}
			else {
				m_CanvasCamera = null;
			}

			UpdateSliderVisuals();
		}

		// 幅はレイアウトで後から決まるため、変わるたびにハンドルの位置を合わせなおす
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			UpdateSliderVisuals();
		}

		// スライダーの視覚的な更新
		void UpdateSliderVisuals()
		{
			if (m_FillImage != null) {
				m_FillImage.fillAmount = m_Value;
			}

			if (m_HandleRectTransform != null && m_BackgroundRectTransform != null) {
				// ハンドルの位置をスライダーの値に基づいて更新
				var backgroundRect = m_BackgroundRectTransform.rect;
				float handleX = Mathf.Lerp(backgroundRect.xMin, backgroundRect.xMax, m_Value);
				m_HandleRectTransform.anchoredPosition = new Vector2(handleX, m_HandleRectTransform.anchoredPosition.y);
			}
		}

		public void OnPointerDown(PointerEventData eventData)
			=> UpdateSliderValue(eventData);

		public void OnDrag(PointerEventData eventData)
			=> UpdateSliderValue(eventData);

		// ポインターの位置に基づいてスライダーの値を更新
		void UpdateSliderValue(PointerEventData eventData)
		{
			if (m_BackgroundRectTransform == null)
				return;

			// グローバル座標からローカル座標への変換
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_BackgroundRectTransform, eventData.position, m_CanvasCamera, out var localPosition))
				return;

			// ローカル座標からスライダーの進捗度を計算
			var backgroundRect = m_BackgroundRectTransform.rect;
			float normalizedX = Mathf.InverseLerp(backgroundRect.xMin, backgroundRect.xMax, localPosition.x);
			Value = normalizedX;
		}
	}
}
