using System.Threading;
using Aria.UI.Buttons;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Aria.UI.Dialogs
{
	public struct ConfirmDialogRequest
	{
		public string Title;
		public string Text;
		/// <summary>
		/// nullの場合は肯定ボタンを表示しない
		/// </summary>
		public string PositiveText;
		/// <summary>
		/// nullの場合は否定ボタンを表示しない
		/// </summary>
		public string NegativeText;
	}

	/// <summary>
	/// ボタンが1つか2つの汎用ダイアログ
	/// 肯定ボタンで閉じた場合のみtrueを返す
	/// </summary>
	public class ConfirmDialog : DialogElement<ConfirmDialogRequest, bool>
	{
		[System.Serializable]
		class ButtonSet
		{
			public UIButton Button;
			public GameObject Object;
			public TMPro.TextMeshProUGUI Text;
		}

		[SerializeField] TMPro.TextMeshProUGUI m_Title;
		[SerializeField] TMPro.TextMeshProUGUI m_Body;
		[SerializeField] UnityEngine.UI.ScrollRect m_BodyArea;
		[SerializeField] UnityEngine.UI.HorizontalLayoutGroup m_FooterButtons;

		[SerializeField] ButtonSet m_PositiveButton;
		[SerializeField] ButtonSet m_NegativeButton;

		protected internal override UniTask OnInitializeAsync(CancellationToken cancellationToken)
		{
			m_PositiveButton.Button.SubscribeClickAsync(_ => CloseAsync(true));
			m_NegativeButton.Button.SubscribeClickAsync(_ => CloseAsync(false));
			return UniTask.CompletedTask;
		}

		protected internal override void OnSetup(ConfirmDialogRequest request)
		{
			m_Title.text = request.Title;
			m_Body.text = request.Text;

			SetupButton(m_PositiveButton, request.PositiveText);
			SetupButton(m_NegativeButton, request.NegativeText);

			m_FooterButtons.reverseArrangement = Application.isMobilePlatform;
			m_BodyArea.verticalNormalizedPosition = 0;
		}

		static void SetupButton(ButtonSet button, string text)
		{
			button.Object.SetActive(text != null);
			if (text != null)
				button.Text.text = text;
		}
	}
}
