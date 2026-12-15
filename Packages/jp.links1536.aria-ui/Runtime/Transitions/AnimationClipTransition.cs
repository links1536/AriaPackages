using UnityEngine;

namespace Aria.UI.Transitions
{
	/// <summary>
	/// AnimationClipで表示・非表示を演出する
	/// </summary>
	public class AnimationClipTransition : TransitionBase
	{
		[SerializeField] AnimationClip m_EnterAnimation;
		[SerializeField] AnimationClip m_ExitAnimation;

		public override void Apply(TransitionKind kind, float progress)
		{
			var clip = kind == TransitionKind.Enter
				? m_EnterAnimation
				: m_ExitAnimation;
			clip.SampleAnimation(gameObject, clip.length * progress);
		}
	}
}
