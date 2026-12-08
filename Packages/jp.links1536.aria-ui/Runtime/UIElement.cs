#nullable enable
using System;
using System.Threading;
using Aria.UI.Transitions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Aria.UI
{
	[RequireComponent(typeof(CanvasGroup))]
	public abstract class UIElement : MonoBehaviour
	{
		static readonly CancellationToken m_Canceled = new CancellationToken(true);

		CanvasGroup? m_CanvasGroup;
		CancellationTokenSource? m_CloseSource;

		public CanvasGroup CanvasGroup
			=> m_CanvasGroup != null
			? m_CanvasGroup
			: m_CanvasGroup = GetComponent<CanvasGroup>();

		public CancellationToken CloseCancellationToken
			=> m_CloseSource != null
			? m_CloseSource.Token
			: m_Canceled;

		public TransitionBase Transition { get; internal set; }

		public UIElementContainer? Container { get; internal set; }

		public string AssetPath { get; internal set; }

		internal bool IsInitialized { get; set; }

		protected internal virtual UniTask OnInitializeAsync(CancellationToken cancellationToken)
			=> UniTask.CompletedTask;

		protected internal virtual UniTask OnEnterAsync(CancellationToken cancellationToken)
			=> UniTask.CompletedTask;

		protected internal virtual void OnEntered()
		{
		}

		protected internal virtual void OnPause()
		{
		}

		protected internal virtual void OnResume()
		{
		}

		protected internal virtual UniTask OnExitAsync(CancellationToken cancellationToken)
			=> UniTask.CompletedTask;

		protected internal virtual void OnExited()
		{
		}

		protected internal virtual void OnRelease()
		{
		}

		protected internal virtual bool OnBackRequested()
			=> false;

		protected UniTask CloseAsync()
		{
			if (Container == null)
				throw new InvalidOperationException($"[{name}] コンテナに登録されていません");
			return Container.PopAsync(this);
		}

		internal virtual void OnClosed()
		{
		}

		internal void BeginOpen()
			=> m_CloseSource = new CancellationTokenSource();

		internal void EndOpen()
		{
			if (m_CloseSource == null)
				return;
			m_CloseSource.Cancel();
			m_CloseSource.Dispose();
			m_CloseSource = null;
		}

		internal void HandleClosed()
		{
			EndOpen();
			OnClosed();
		}
	}

	public abstract class UIElement<TArgs> : UIElement
	{
		protected internal abstract void OnSetup(TArgs args);
	}
}
