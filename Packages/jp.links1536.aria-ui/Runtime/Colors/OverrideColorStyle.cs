#nullable enable
using System;
using UnityEngine;

namespace Aria.UI.Colors
{
	[Serializable]
	public struct OverrideColorStyle
	{
		[SerializeField] int m_Index;

		public int Index
			=> m_Index;
	}
}
