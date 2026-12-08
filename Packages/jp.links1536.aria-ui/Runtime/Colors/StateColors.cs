#nullable enable
using System;
using UnityEngine;

namespace Aria.UI.Colors
{
	[Serializable]
	public struct StateColors
	{
		[SerializeField] Color m_Normal;
		[SerializeField] Color m_Highlighted;
		[SerializeField] Color m_Pressed;
		[SerializeField] Color m_Disabled;
		[SerializeField] Color m_On;

		public StateColors(Color color)
		{
			m_Normal = color;
			m_Highlighted = color;
			m_Pressed = color;
			m_Disabled = color;
			m_On = color;
		}

		public StateColors(Color normal, Color highlighted, Color pressed, Color disabled, Color on)
		{
			m_Normal = normal;
			m_Highlighted = highlighted;
			m_Pressed = pressed;
			m_Disabled = disabled;
			m_On = on;
		}

		public static StateColors Default
			=> new StateColors(
				new Color32(255, 255, 255, 255),
				new Color32(245, 245, 245, 255),
				new Color32(200, 200, 200, 255),
				new Color32(200, 200, 200, 128),
				new Color32(200, 200, 200, 255)
			);

		public Color Get(ColorState state)
			=> state switch
			{
				ColorState.Highlighted => m_Highlighted,
				ColorState.Pressed => m_Pressed,
				ColorState.Disabled => m_Disabled,
				ColorState.On => m_On,
				_ => m_Normal,
			};
	}
}
