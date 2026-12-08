#nullable enable
using UnityEngine;

namespace Aria.UI.Transitions
{
	public abstract class TransitionBase : MonoBehaviour
	{
		public abstract void Apply(TransitionKind kind, float progress);
	}
}
