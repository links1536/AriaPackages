#nullable enable
using UnityEngine;

namespace Aria.UI.Colors
{
	[DisallowMultipleComponent]
	public class ColorStylePresetScope : MonoBehaviour
	{
		[SerializeField] ColorStylePreset m_Preset;

		public ColorStylePreset Preset
			=> m_Preset;
	}
}
