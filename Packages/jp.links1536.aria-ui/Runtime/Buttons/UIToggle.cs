#nullable enable
using System;
using R3;
using UnityEngine;

namespace Aria.UI.Buttons
{
	public class UIToggle : UIButtonBase
	{
		[SerializeField] SerializableReactiveProperty<bool> m_IsOn = new SerializableReactiveProperty<bool>();

		IDisposable? m_Subscription;

		public ReactiveProperty<bool> IsOn
			=> m_IsOn;

		protected override bool Checked
			=> m_IsOn.Value;

		protected override void OnPress()
			=> m_IsOn.Value = !m_IsOn.Value;

		protected override void OnEnable()
		{
			base.OnEnable();
			// 外から切り替えられたときも、色を合わせる
			m_Subscription = m_IsOn
				.Skip(1)
				.Subscribe(_ => RefreshColors());
		}

		protected override void OnDisable()
		{
			m_Subscription?.Dispose();
			m_Subscription = null;
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			m_IsOn.Dispose();
			base.OnDestroy();
		}
	}
}
