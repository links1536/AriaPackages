#nullable enable
using UnityEngine;

namespace Aria.UI.Buttons
{
	public static class ButtonGate
	{
		static int m_HoldCount;
		static int m_ReleasedFrame = -1;

		public static bool IsOpen
			=> m_HoldCount == 0
			&& Time.frameCount != m_ReleasedFrame;

		internal static void Hold()
			=> ++m_HoldCount;

		internal static void Release()
		{
			if (--m_HoldCount == 0)
				m_ReleasedFrame = Time.frameCount;
		}

		// 確実にリセットしたいので、サブシステムを再登録する際に呼び出させる
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void ResetState()
		{
			m_HoldCount = 0;
			m_ReleasedFrame = -1;
		}
	}
}
