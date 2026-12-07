#nullable enable
using System.Collections.Generic;
using Aria.UI.Buttons;
using UnityEditor;
using UnityEditor.UI;

namespace AriaEditor.UI
{
	[CustomEditor(typeof(UIButtonBase), true)]
	[CanEditMultipleObjects]
	class UIButtonBaseEditor : SelectableEditor
	{
		static readonly HashSet<string> m_SelectableFields = new HashSet<string>()
		{
			"m_Script",
			"m_Navigation",
			"m_Transition",
			"m_Colors",
			"m_SpriteState",
			"m_AnimationTriggers",
			"m_Interactable",
			"m_TargetGraphic",
		};

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update();
			var property = serializedObject.GetIterator();
			bool enterChildren = true;
			while (property.NextVisible(enterChildren))
			{
				enterChildren = false;
				if (!m_SelectableFields.Contains(property.name))
					EditorGUILayout.PropertyField(property, true);
			}
			serializedObject.ApplyModifiedProperties();
		}
	}
}
