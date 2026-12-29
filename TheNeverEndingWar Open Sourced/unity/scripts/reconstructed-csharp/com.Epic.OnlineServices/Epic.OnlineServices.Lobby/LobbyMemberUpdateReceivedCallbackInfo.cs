using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000450")]
public struct LobbyMemberUpdateReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000CB8")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000479")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001345")]
		[Address(RVA = "0x1B8CB00", Offset = "0x1B88B00", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001346")]
		[Address(RVA = "0x1B8CB08", Offset = "0x1B88B08", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700047A")]
	[field: Token(Token = "0x4000CB9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001347")]
		[Address(RVA = "0x1B8CB10", Offset = "0x1B88B10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001348")]
		[Address(RVA = "0x1B8CB18", Offset = "0x1B88B18", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700047B")]
	[field: Token(Token = "0x4000CBA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001349")]
		[Address(RVA = "0x1B8CB20", Offset = "0x1B88B20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600134A")]
		[Address(RVA = "0x1B8CB28", Offset = "0x1B88B28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600134B")]
	[Address(RVA = "0x1B8CB30", Offset = "0x1B88B30", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600134C")]
	[Address(RVA = "0x1B8CB38", Offset = "0x1B88B38", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
