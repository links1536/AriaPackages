#nullable enable

namespace Aria.UI.Buttons
{
	public class UIRadioButton : UIButtonBase
	{
		UIRadioGroup? m_Group;

		public UIRadioGroup? Group
			=> m_Group;

		protected override bool Checked
			=> m_Group != null && m_Group.IsSelected(this);

		internal void SetGroup(UIRadioGroup group)
			=> m_Group = group;

		internal void RefreshChecked()
			=> RefreshColors();

		protected override void OnPress()
		{
			if (m_Group != null)
				m_Group.Select(this);
		}
	}
}
