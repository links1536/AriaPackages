#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;

namespace Aria.UI.Buttons
{
	public class UIButton : UIButtonBase
	{
		readonly Subject<Unit> m_Clicked = new Subject<Unit>();
		readonly List<Func<CancellationToken, UniTask>> m_AsyncHandlers = new List<Func<CancellationToken, UniTask>>();

		public Observable<Unit> OnClickAsObservable()
			=> m_Clicked;

		public IDisposable SubscribeClickAsync(Func<CancellationToken, UniTask> handler)
		{
			m_AsyncHandlers.Add(handler);
			return Disposable.Create(() => m_AsyncHandlers.Remove(handler));
		}

		protected override void OnPress()
		{
			m_Clicked.OnNext(Unit.Default);

			// foreach中に要素を変更できるようにToArrayしておく
			var handlers = m_AsyncHandlers.ToArray();
			foreach (var handler in handlers)
			{
				ButtonGate.Hold();
				RunAsync(handler).Forget();
			}
		}

		protected override void OnDestroy()
		{
			m_Clicked.Dispose();
			base.OnDestroy();
		}

		async UniTaskVoid RunAsync(Func<CancellationToken, UniTask> handler)
		{
			try
			{
				await handler(destroyCancellationToken);
			}
			finally
			{
				ButtonGate.Release();
			}
		}
	}
}
