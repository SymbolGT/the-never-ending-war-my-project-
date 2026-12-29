using System.Runtime.CompilerServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000077")]
public abstract class SampleMenuWithFriends : SampleMenu
{
	[Token(Token = "0x2000078")]
	public enum FriendInteractionState
	{
		[Token(Token = "0x400020C")]
		Hidden,
		[Token(Token = "0x400020D")]
		Disabled,
		[Token(Token = "0x400020E")]
		Enabled
	}

	[CompilerGenerated]
	[Token(Token = "0x400020A")]
	[FieldOffset(Offset = "0x34")]
	private bool IsDirty__BackingField = true;

	[Token(Token = "0x17000019")]
	protected bool IsDirty
	{
		[CompilerGenerated]
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x1C2F908", Offset = "0x1C2B908", Length = "0x8")]
		get
		{
			return IsDirty__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x1C2F910", Offset = "0x1C2B910", Length = "0x8")]
		private set
		{
			IsDirty__BackingField = value;
		}
	}

	[Token(Token = "0x60002FD")]
	[Address(RVA = "0x1C2F918", Offset = "0x1C2B918", Length = "0x34")]
	protected SampleMenuWithFriends(bool startsHidden = true)
	{
		base.StartsHidden__BackingField = startsHidden;
		base.RequiresAuthentication__BackingField = true;
	}

	[Token(Token = "0x60002FE")]
	[Address(RVA = "0x1C2F94C", Offset = "0x1C2B94C", Length = "0x8")]
	public virtual FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x1C2F954", Offset = "0x1C2B954", Length = "0x18")]
	public virtual string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v2 @ X8_v3+98]
		return (string)0;
	}

	[Token(Token = "0x6000300")]
	[Address(RVA = "0x1C2F96C", Offset = "0x1C2B96C", Length = "0x4")]
	public virtual void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0x1C2F970", Offset = "0x1C2B970", Length = "0x8")]
	public virtual bool IsFriendsUIDirty()
	{
		return IsDirty__BackingField;
	}

	[Token(Token = "0x6000302")]
	[Address(RVA = "0x1C2F978", Offset = "0x1C2B978", Length = "0x8")]
	public virtual void SetDirtyFlag(bool isDirty = true)
	{
		IsDirty__BackingField = isDirty;
	}

	[Token(Token = "0x6000303")]
	[Address(RVA = "0x1C2F980", Offset = "0x1C2B980", Length = "0x4")]
	public virtual void OnFriendStateChanged()
	{
	}
}
