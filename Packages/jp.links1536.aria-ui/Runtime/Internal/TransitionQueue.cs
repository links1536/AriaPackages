#nullable enable
using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Aria.UI.Internal
{
	class TransitionQueue
	{
		readonly SemaphoreSlim m_Semaphore = new SemaphoreSlim(1, 1);

		public bool IsBusy
			=> m_Semaphore.CurrentCount == 0;

		public async UniTask EnqueueAsync(Func<CancellationToken, UniTask> operation, CancellationToken cancellationToken)
		{
			await m_Semaphore.WaitAsync(cancellationToken);
			try
			{
				await operation(cancellationToken);
			}
			finally
			{
				m_Semaphore.Release();
			}
		}

		public async UniTask EnqueueAsync<TState>(Func<TState, CancellationToken, UniTask> operation, TState state, CancellationToken cancellationToken)
		{
			await m_Semaphore.WaitAsync(cancellationToken);
			try
			{
				await operation(state, cancellationToken);
			}
			finally
			{
				m_Semaphore.Release();
			}
		}


		public async UniTask<T> EnqueueAsync<T>(Func<CancellationToken, UniTask<T>> operation, CancellationToken cancellationToken)
		{
			await m_Semaphore.WaitAsync(cancellationToken);
			try
			{
				return await operation(cancellationToken);
			}
			finally
			{
				m_Semaphore.Release();
			}
		}

		public async UniTask<T> EnqueueAsync<T, TState>(Func<TState, CancellationToken, UniTask<T>> operation, TState state, CancellationToken cancellationToken)
		{
			await m_Semaphore.WaitAsync(cancellationToken);
			try
			{
				return await operation(state, cancellationToken);
			}
			finally
			{
				m_Semaphore.Release();
			}
		}
	}
}
