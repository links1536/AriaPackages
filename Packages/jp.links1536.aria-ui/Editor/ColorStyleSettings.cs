#nullable enable
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AriaEditor.UI
{
	[FilePath("ProjectSettings/AriaUIColorStyleSettings.asset", FilePathAttribute.Location.ProjectFolder)]
	public class ColorStyleSettings : ScriptableSingleton<ColorStyleSettings>
	{
		[SerializeField] List<string> m_Names = new List<string>()
		{
			"Default"
		};

		public int Count
			=> m_Names.Count;

		public string GetName(int index)
			=> index >= 0 && index < m_Names.Count
			? m_Names[index]
			: string.Empty;

		public bool Exists(int index)
			=> GetName(index).Length > 0;

		public void Add(string name)
		{
			if (name.Length == 0)
				return;
			m_Names.Add(name);
			Save(true);

			// 追加したスタイルに設定をつけておく
			ColorStylePresetEditor.EnsureAllPresets(m_Names.Count);
		}

		public void Rename(int index, string name)
		{
			if (index == 0 || !Exists(index) || name.Length == 0)
				return;
			m_Names[index] = name;
			Save(true);
		}

		internal void Remove(int index)
		{
			if (index == 0 || !Exists(index))
				return;
			m_Names[index] = string.Empty;
			Save(true);
		}
	}
}
