#nullable enable
using R3;
using UnityEngine;

namespace Aria.UI.Colors
{
	[CreateAssetMenu(fileName = "ColorStylePreset", menuName = "Aria/UI/Color Style Preset")]
	public class ColorStylePreset : ScriptableObject
	{
		[SerializeField] StyleColors[] m_Styles = new StyleColors[] { StyleColors.Default };
		[SerializeField, Min(0.0f)] float m_FadeDuration = 0.1f;
		[SerializeField] Color m_FrameColor = Color.white;
		[SerializeField, Min(0.0f)] float m_FrameWidth = 4.0f;

		readonly Subject<Unit> m_Changed = new Subject<Unit>();

		public float FadeDuration
			=> m_FadeDuration;

		public Color FrameColor
			=> m_FrameColor;

		public float FrameWidth
			=> m_FrameWidth;

		public Observable<Unit> Changed
			=> m_Changed;

		public StyleColors GetColors(OverrideColorStyle style)
		{
			int index = style.Index;
			if (index >= 0 && index < m_Styles.Length)
				return m_Styles[index];
			return m_Styles.Length > 0
				? m_Styles[0]
				: StyleColors.Default;
		}

#if UNITY_EDITOR
		void OnValidate()
			=> m_Changed.OnNext(Unit.Default);
#endif
	}
}
