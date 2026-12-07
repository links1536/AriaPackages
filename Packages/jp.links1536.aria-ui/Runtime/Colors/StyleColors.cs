 #nullable enable
using System;
using UnityEngine;

namespace Aria.UI.Colors
{
	[Serializable]
	public struct StyleColors
	{
		[SerializeField] StateColors m_Image;
		[SerializeField] StateColors m_Label;
		[SerializeField] StateColors m_Outline;

		StyleColors(StateColors image, StateColors label, StateColors outline)
		{
			m_Image = image;
			m_Label = label;
			m_Outline = outline;
		}

		public static StyleColors Default
			=> new StyleColors(StateColors.Default, StateColors.Default, new StateColors(Color.black));

		public StateColors Image
			=> m_Image;

		public StateColors Label
			=> m_Label;

		public StateColors Outline
			=> m_Outline;
	}
}
