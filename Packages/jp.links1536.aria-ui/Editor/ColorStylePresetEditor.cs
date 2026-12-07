#nullable enable
using Aria.UI.Colors;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AriaEditor.UI
{
	[CustomEditor(typeof(ColorStylePreset))]
	class ColorStylePresetEditor : Editor
	{
		class Column
		{
			public readonly string PropertyPath;
			public readonly string Label;

			public Column(string propertyPath, string label)
			{
				PropertyPath = propertyPath;
				Label = label;
			}
		}

		static readonly Column[] m_States =
		{
			new Column("m_Normal", "通常"),
			new Column("m_Highlighted", "ハイライト"),
			new Column("m_Pressed", "押下"),
			new Column("m_Disabled", "無効"),
			new Column("m_On", "ON")
		};

		static readonly Column[] m_Targets =
		{
			new Column("m_Image", "Image"),
			new Column("m_Label", "Text"),
			new Column("m_Outline", "Outline")
		};

		SerializedProperty m_Styles = null!;

		public override VisualElement CreateInspectorGUI()
		{
			// 新規追加などでスタイルの実態が作られていないものは自動で作っておく
			EnsureStyles(serializedObject, ColorStyleSettings.instance.Count);

			m_Styles = serializedObject.FindProperty("m_Styles");
			var root = new VisualElement();
			root.Add(new PropertyField(serializedObject.FindProperty("m_FadeDuration"), "フェード時間(s)"));
			root.Add(new PropertyField(serializedObject.FindProperty("m_FrameColor"), "アウトラインの色"));
			root.Add(new PropertyField(serializedObject.FindProperty("m_FrameWidth"), "アウトラインの太さ"));

			var stylesContainer = new VisualElement();
			root.Add(stylesContainer);
			BuildStyles(stylesContainer);
			return root;
		}

		void BuildStyles(VisualElement container)
		{
			container.Clear();
			var settings = ColorStyleSettings.instance;
			int settingCount = settings.Count;
			for (int i = 0; i < settingCount; ++i)
			{
				if (!settings.Exists(i))
					continue;
				container.Add(CreateStyle(i, settings.GetName(i)));
			}
			container.Bind(serializedObject);
		}

		VisualElement CreateStyle(int index, string name)
		{
			var element = new VisualElement();
			element.style.marginTop = 8;
			var title = new Label(name);
			title.style.unityFontStyleAndWeight = FontStyle.Bold;
			element.Add(title);

			element.Add(CreateHeaderRow());
			using var style = m_Styles.GetArrayElementAtIndex(index);
			string stylePath = style.propertyPath;
			foreach (var state in m_States)
				element.Add(CreateStateRow(state, stylePath));
			return element;
		}

		static VisualElement CreateHeaderRow()
		{
			var row = CreateRowContainer("State");
			foreach (var target in m_Targets)
				row.Add(Cell(new Label(target.Label), 1));
			return row;
		}

		VisualElement CreateStateRow(Column state, string stylePath)
		{
			var row = CreateRowContainer(state.Label);
			foreach (var target in m_Targets)
			{
				using var property = serializedObject.FindProperty($"{stylePath}.{target.PropertyPath}.{state.PropertyPath}");
				row.Add(Cell(new PropertyField(property, string.Empty), 1));
			}
			return row;
		}

		static VisualElement CreateRowContainer(string title)
		{
			var row = new VisualElement();
			row.style.flexDirection = FlexDirection.Row;
			row.style.alignItems = Align.Center;
			row.Add(Cell(new Label(title), 0.6f));
			return row;
		}

		static VisualElement Cell(VisualElement element, float grow)
		{
			element.style.flexGrow = grow;
			element.style.flexBasis = 0;
			element.style.flexShrink = 1;
			element.style.minWidth = 0;
			return element;
		}

		public static void EnsureAllPresets(int count)
		{
			foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(ColorStylePreset)}"))
			{
				var preset = AssetDatabase.LoadAssetAtPath<ColorStylePreset>(AssetDatabase.GUIDToAssetPath(guid));
				if (preset == null)
					continue;
				using var serializedPreset = new SerializedObject(preset);
				EnsureStyles(serializedPreset, count);
				AssetDatabase.SaveAssetIfDirty(preset);
			}
		}

		public static void EnsureStyles(SerializedObject preset, int count)
		{
			preset.Update();
			using var styles = preset.FindProperty("m_Styles");
			int size = styles.arraySize;
			if (size == 0 || size >= count)
				return;
			styles.arraySize = count;
			using var normal = styles.GetArrayElementAtIndex(0);
			for (int i = size; i < count; ++i)
			{
				using var style = styles.GetArrayElementAtIndex(i);
				foreach (var target in m_Targets)
					CopyColors(normal, style, target);
			}
			preset.ApplyModifiedProperties();
		}

		static void CopyColors(SerializedProperty source, SerializedProperty destination, Column target)
		{
			using var sourceProperty = source.FindPropertyRelative(target.PropertyPath);
			using var destinationProperty = destination.FindPropertyRelative(target.PropertyPath);
			foreach (var state in m_States)
			{
				using var sourceColor = sourceProperty.FindPropertyRelative(state.PropertyPath);
				using var destinationColor = destinationProperty.FindPropertyRelative(state.PropertyPath);
				destinationColor.colorValue = sourceColor.colorValue;
			}
		}
	}
}
