using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000587")]
public struct OnFriendsUpdateInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000EF9")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000578")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001778")]
		[Address(RVA = "0x1B9F688", Offset = "0x1B9B688", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001779")]
		[Address(RVA = "0x1B9F690", Offset = "0x1B9B690", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000579")]
	[field: Token(Token = "0x4000EFA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x600177A")]
		[Address(RVA = "0x1B9F698", Offset = "0x1B9B698", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600177B")]
		[Address(RVA = "0x1B9F6A0", Offset = "0x1B9B6A0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700057A")]
	[field: Token(Token = "0x4000EFB")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x600177C")]
		[Address(RVA = "0x1B9F6A8", Offset = "0x1B9B6A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600177D")]
		[Address(RVA = "0x1B9F6B0", Offset = "0x1B9B6B0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700057B")]
	[field: Token(Token = "0x4000EFC")]
	[field: FieldOffset(Offset = "0x18")]
	public FriendsStatus PreviousStatus
	{
		[Token(Token = "0x600177E")]
		[Address(RVA = "0x1B9F6B8", Offset = "0x1B9B6B8", Length = "0x8")]
		get;
		[Token(Token = "0x600177F")]
		[Address(RVA = "0x1B9F6C0", Offset = "0x1B9B6C0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700057C")]
	[field: Token(Token = "0x4000EFD")]
	[field: FieldOffset(Offset = "0x1C")]
	public FriendsStatus CurrentStatus
	{
		[Token(Token = "0x6001780")]
		[Address(RVA = "0x1B9F6C8", Offset = "0x1B9B6C8", Length = "0x8")]
		get;
		[Token(Token = "0x6001781")]
		[Address(RVA = "0x1B9F6D0", Offset = "0x1B9B6D0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001782")]
	[Address(RVA = "0x1B9F6D8", Offset = "0x1B9B6D8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001783")]
	[Address(RVA = "0x1B9F6E0", Offset = "0x1B9B6E0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
