#nullable enable
using System.Diagnostics.CodeAnalysis;
using Aria.UI.Colors;
using UnityEngine;

namespace Aria.UI
{
	public class AriaUISettings : ScriptableObject
	{
		static AriaUISettings? m_Instance;

		[SerializeField] ColorStylePreset? m_DefaultColorStyle;

		public ColorStylePreset? DefaultColorStylePreset
			=> m_DefaultColorStyle;

		public static bool TryGetInstance([NotNullWhen(true)] out AriaUISettings? instance)
		{
			if (m_Instance == null)
				m_Instance = Resources.Load<AriaUISettings>(nameof(AriaUISettings));
			instance = m_Instance;
			return instance != null;
		}
	}
}
