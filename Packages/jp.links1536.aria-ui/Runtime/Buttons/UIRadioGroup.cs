#nullable enable
using System;
using System.Collections.Generic;
using R3;
using UnityEngine;

namespace Aria.UI.Buttons
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class UIRadioGroup : MonoBehaviour
	{
		[SerializeField] UIRadioButton[] m_Buttons = Array.Empty<UIRadioButton>();
		[SerializeField] SerializableReactiveProperty<int> m_Selected = new SerializableReactiveProperty<int>(-1);

		IDisposable? m_Subscription;

		public IReadOnlyList<UIRadioButton> Buttons
			=> m_Buttons;

		public ReactiveProperty<int> Selected
			=> m_Selected;

		internal bool IsSelected(UIRadioButton button)
		{
			int selected = m_Selected.Value;
			return selected >= 0 && selected < m_Buttons.Length && m_Buttons[selected] == button;
		}

		internal void Select(UIRadioButton button)
		{
			int index = Array.IndexOf(m_Buttons, button);
			if (index >= 0)
				m_Selected.Value = index;
		}

		void AssignButtons()
		{
			foreach (var button in m_Buttons)
				if (button != null)
					button.SetGroup(this);
		}

		void RefreshButtons()
		{
			foreach (var button in m_Buttons)
				if (button != null)
					button.RefreshChecked();
		}

		void OnEnable()
		{
			AssignButtons();
			m_Subscription = m_Selected.Subscribe(_ => RefreshButtons());
		}

		void OnDisable()
		{
			m_Subscription?.Dispose();
			m_Subscription = null;
		}

		void OnDestroy()
			=> m_Selected.Dispose();

#if UNITY_EDITOR
		void OnValidate()
		{
			if (!isActiveAndEnabled)
				return;
			AssignButtons();
			RefreshButtons();
		}
#endif
	}
}
