using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices.Achievements;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200006E")]
public class UIAchievementsMenu : SampleMenu
{
	[Token(Token = "0x200006F")]
	private class AchievementData
	{
		[Token(Token = "0x40001EB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public DefinitionV2 Definition;

		[Token(Token = "0x40001EC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
		public PlayerAchievement? PlayerData;

		[Token(Token = "0x40001ED")]
		[Cpp2ILInjected.FieldOffset(Offset = "0xB8")]
		public Texture2D UnlockedIcon;

		[Token(Token = "0x40001EE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0xC0")]
		public Texture2D LockedIcon;

		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x1C2D974", Offset = "0x1C29974", Length = "0x8")]
		public AchievementData()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private struct _003CAddAchievementButton_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x40001F0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001F1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001F2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public AchievementData achievement;

		[Token(Token = "0x40001F3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x40001F4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private string _003CachievementId_003E5__2;

		[Token(Token = "0x40001F5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private UIAchievementButton _003Cbutton_003E5__3;

		[Token(Token = "0x40001F6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private bool _003Cunlocked_003E5__4;

		[Token(Token = "0x40001F7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private AchievementData _003C_003E7__wrap4;

		[Token(Token = "0x40001F8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<Texture2D> _003C_003Eu__1;

		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x1C2D9F4", Offset = "0x1C299F4", Length = "0x694")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x1C2E088", Offset = "0x1C2A088", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000072")]
	private struct _003CIncrementLoginStat_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x40001F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001FA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001FB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1C2E0F0", Offset = "0x1C2A0F0", Length = "0x1F4")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x1C2E2E4", Offset = "0x1C2A2E4", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000073")]
	private struct _003COnAchievementDataUpdated_003Ed__20 : IAsyncStateMachine
	{
		[Token(Token = "0x40001FC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40001FD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40001FE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x40001FF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private List<AchievementData>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x4000200")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1C2E2F0", Offset = "0x1C2A2F0", Length = "0xF74")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1C2F264", Offset = "0x1C2B264", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000074")]
	private struct _003COnRefreshDataClicked_003Ed__19 : IAsyncStateMachine
	{
		[Token(Token = "0x4000201")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000202")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000203")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60002F5")]
		[Address(RVA = "0x1C2F270", Offset = "0x1C2B270", Length = "0x1D8")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x1C2F448", Offset = "0x1C2B448", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000075")]
	private struct _003CUnlockAchievement_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x4000204")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000205")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000206")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIAchievementsMenu _003C_003E4__this;

		[Token(Token = "0x4000207")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private DefinitionV2 _003Cdefinition_003E5__2;

		[Token(Token = "0x4000208")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
		private TaskAwaiter<PlayerAchievement> _003C_003Eu__1;

		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x1C2F454", Offset = "0x1C2B454", Length = "0x484")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x1C2F8D8", Offset = "0x1C2B8D8", Length = "0xC")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Header("Achievements UI")]
	[Token(Token = "0x40001DD")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public Button refreshDataButton;

	[Token(Token = "0x40001DE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public Button loginIncreaseButton;

	[Token(Token = "0x40001DF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Toggle showDefinitionToggle;

	[Token(Token = "0x40001E0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public Button unlockAchievementButton;

	[Token(Token = "0x40001E1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public Text definitionsDescription;

	[Token(Token = "0x40001E2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	public ScrollRect scrollRect;

	[Token(Token = "0x40001E3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	public Transform achievementListContainer;

	[Token(Token = "0x40001E4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	public UIAchievementButton itemTemplate;

	[Token(Token = "0x40001E5")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	public RawImage achievementUnlockedIcon;

	[Token(Token = "0x40001E6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	public RawImage achievementLockedIcon;

	[Token(Token = "0x40001E7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	private List<UIAchievementButton> achievementListItems;

	[Token(Token = "0x40001E8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	private bool displayDefinition;

	[Token(Token = "0x40001E9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x94")]
	private int displayIndex;

	[Token(Token = "0x40001EA")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x98")]
	private List<AchievementData> achievementDataList;

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1C2C450", Offset = "0x1C28450", Length = "0x108")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1C2C610", Offset = "0x1C28610", Length = "0xCC")]
	protected override void OnDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CIncrementLoginStat_003Ed__17))]
	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1C2C794", Offset = "0x1C28794", Length = "0x60")]
	public void IncrementLoginStat()
	{
	}

	[AsyncStateMachine(typeof(_003CUnlockAchievement_003Ed__18))]
	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1C2C7F4", Offset = "0x1C287F4", Length = "0x80")]
	public void UnlockAchievement()
	{
	}

	[AsyncStateMachine(typeof(_003COnRefreshDataClicked_003Ed__19))]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1C2C874", Offset = "0x1C28874", Length = "0x60")]
	public void OnRefreshDataClicked()
	{
	}

	[AsyncStateMachine(typeof(_003COnAchievementDataUpdated_003Ed__20))]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1C2C8D4", Offset = "0x1C288D4", Length = "0x80")]
	private void OnAchievementDataUpdated()
	{
	}

	[AsyncStateMachine(typeof(_003CAddAchievementButton_003Ed__21))]
	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1C2C954", Offset = "0x1C28954", Length = "0xE8")]
	private Task AddAchievementButton(AchievementData achievement)
	{
		return null;
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1C2CA3C", Offset = "0x1C28A3C", Length = "0x18")]
	public void OnShowDefinitionChanged(bool value)
	{
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x1C2CC0C", Offset = "0x1C28C0C", Length = "0x14")]
	public void RefreshDisplayingDefinition()
	{
	}

	[Token(Token = "0x60002E8")]
	[Address(RVA = "0x1C2CA54", Offset = "0x1C28A54", Length = "0x1B8")]
	public void OnDefinitionIdButtonClicked(int i)
	{
	}

	[Token(Token = "0x60002E9")]
	[Address(RVA = "0x1C2CF48", Offset = "0x1C28F48", Length = "0x90C")]
	private void DisplayPlayerAchievement(DefinitionV2 definition)
	{
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x1C2CC20", Offset = "0x1C28C20", Length = "0x328")]
	private void DisplayAchievementDefinition(DefinitionV2 definition)
	{
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x1C2D854", Offset = "0x1C29854", Length = "0xF0")]
	public UIAchievementsMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
