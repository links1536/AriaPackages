#nullable enable
using System.Collections.Generic;
using Aria.UI.Colors;
using UnityEditor;
using UnityEngine;

namespace AriaEditor.UI
{
	[CustomPropertyDrawer(typeof(OverrideColorStyle))]
	class OverrideColorStyleDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			var indexProperty = property.FindPropertyRelative("m_Index");
			var settings = ColorStyleSettings.instance;
			int current = indexProperty.intValue;

			var values = new List<int>();
			var names = new List<GUIContent>();
			for (int i = 0; i < settings.Count; ++i)
			{
				if (!settings.Exists(i))
					continue;
				values.Add(i);
				names.Add(new GUIContent(settings.GetName(i)));
			}

			// 削除したスタイルや、一覧に無い番号を指しているとき
			if (!values.Contains(current))
			{
				values.Add(current);
				names.Add(new GUIContent($"削除済み（{current}）"));
			}

			label = EditorGUI.BeginProperty(position, label, property);
			EditorGUI.BeginChangeCheck();
			EditorGUI.showMixedValue = indexProperty.hasMultipleDifferentValues;
			int selected = EditorGUI.Popup(position, label, values.IndexOf(current), names.ToArray());
			EditorGUI.showMixedValue = false;
			if (EditorGUI.EndChangeCheck())
				indexProperty.intValue = values[selected];
			EditorGUI.EndProperty();
		}
	}
}
