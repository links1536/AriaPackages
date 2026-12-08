#nullable enable
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Aria.UI
{
	public interface IUIElementProvider
	{
		public UniTask<UIElement> LoadAsync(string assetPath, CancellationToken cancellationToken = default);

		public UniTask UnloadAsync(string assetPath);
	}
}
