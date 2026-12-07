#nullable enable
using System.Collections.Generic;
using Aria.UI;
using UnityEditor;
using UnityEngine;

namespace AriaEditor.UI
{
	class AriaUISettingsProvider : SettingsProvider
	{
		const string SettingsPath = "Project/Aria/UI Setting";
		const string SettingsFolder = "Assets/Resources";
		const float ButtonWidth = 60.0f;

		SerializedObject? m_Settings;
		string m_NewName = string.Empty;

		AriaUISettingsProvider(string path, SettingsScope scopes, IEnumerable<string>? keywords)
			: base(path, scopes, keywords)
		{
		}

		[SettingsProvider]
		public static SettingsProvider CreateProvider()
			=> new AriaUISettingsProvider(SettingsPath, SettingsScope.Project, null);

		public override void OnGUI(string searchContext)
		{
			DrawSettings();
			EditorGUILayout.Space();
			DrawStyles(ColorStyleSettings.instance);
		}

		void DrawSettings()
		{
			if (!AriaUISettings.TryGetInstance(out var settings))
				settings = CreateSettings();
			if (m_Settings == null || m_Settings.targetObject != settings)
				m_Settings = new SerializedObject(settings);

			m_Settings.Update();
			EditorGUILayout.PropertyField(m_Settings.FindProperty("m_DefaultColorStyle"), new GUIContent("Defaul Style"));
			m_Settings.ApplyModifiedProperties();
		}

		void DrawStyles(ColorStyleSettings styles)
		{
			EditorGUILayout.LabelField("Color Styles", EditorStyles.boldLabel);

			using (new EditorGUILayout.HorizontalScope())
			{
				m_NewName = EditorGUILayout.TextField("新規追加", m_NewName);
				using (new EditorGUI.DisabledScope(m_NewName.Length == 0))
				{
					if (GUILayout.Button("追加", GUILayout.Width(ButtonWidth)))
					{
						styles.Add(m_NewName);
						m_NewName = string.Empty;
						GUI.FocusControl(null);
					}
				}
			}

			EditorGUILayout.Space();

			for (int i = 0; i < styles.Count; ++i)
				DrawStyle(styles, i);
		}

		static void DrawStyle(ColorStyleSettings styles, int index)
		{
			using var horizontal = new EditorGUILayout.HorizontalScope();
			string label = index.ToString();
			if (!styles.Exists(index))
			{
				using (new EditorGUI.DisabledScope(true))
					EditorGUILayout.LabelField(label, "（削除済み）");
				return;
			}

			using (new EditorGUI.DisabledScope(index == 0))
			{
				string name = styles.GetName(index);
				string newName = EditorGUILayout.DelayedTextField(label, name);
				if (newName != name)
					styles.Rename(index, newName);
				if (GUILayout.Button("削除", GUILayout.Width(ButtonWidth))
					&& EditorUtility.DisplayDialog("スタイルの削除", $"「{name}」を削除しますか？", "削除", "キャンセル"))
					styles.Remove(index);
			}
		}

		static AriaUISettings CreateSettings()
		{
			var settings = ScriptableObject.CreateInstance<AriaUISettings>();
			if (!AssetDatabase.IsValidFolder(SettingsFolder))
				AssetDatabase.CreateFolder("Assets", "Resources");
			AssetDatabase.CreateAsset(settings, $"{SettingsFolder}/{nameof(AriaUISettings)}.asset");
			return settings;
		}
	}
}
