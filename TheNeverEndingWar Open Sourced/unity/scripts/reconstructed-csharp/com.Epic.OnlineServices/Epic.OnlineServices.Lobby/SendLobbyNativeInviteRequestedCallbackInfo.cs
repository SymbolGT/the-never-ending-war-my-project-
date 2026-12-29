using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DD")]
public struct SendLobbyNativeInviteRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D66")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004D5")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600151A")]
		[Address(RVA = "0x1B9509C", Offset = "0x1B9109C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600151B")]
		[Address(RVA = "0x1B950A4", Offset = "0x1B910A4", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D6")]
	[field: Token(Token = "0x4000D67")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong UiEventId
	{
		[Token(Token = "0x600151C")]
		[Address(RVA = "0x1B950AC", Offset = "0x1B910AC", Length = "0x8")]
		get;
		[Token(Token = "0x600151D")]
		[Address(RVA = "0x1B950B4", Offset = "0x1B910B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004D7")]
	[field: Token(Token = "0x4000D68")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600151E")]
		[Address(RVA = "0x1B950BC", Offset = "0x1B910BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600151F")]
		[Address(RVA = "0x1B950C4", Offset = "0x1B910C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D8")]
	[field: Token(Token = "0x4000D69")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TargetNativeAccountType
	{
		[Token(Token = "0x6001520")]
		[Address(RVA = "0x1B950CC", Offset = "0x1B910CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001521")]
		[Address(RVA = "0x1B950D4", Offset = "0x1B910D4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D9")]
	[field: Token(Token = "0x4000D6A")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String TargetUserNativeAccountId
	{
		[Token(Token = "0x6001522")]
		[Address(RVA = "0x1B950DC", Offset = "0x1B910DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001523")]
		[Address(RVA = "0x1B950E4", Offset = "0x1B910E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004DA")]
	[field: Token(Token = "0x4000D6B")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001524")]
		[Address(RVA = "0x1B950EC", Offset = "0x1B910EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001525")]
		[Address(RVA = "0x1B950F4", Offset = "0x1B910F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001526")]
	[Address(RVA = "0x1B950FC", Offset = "0x1B910FC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001527")]
	[Address(RVA = "0x1B95104", Offset = "0x1B91104", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
