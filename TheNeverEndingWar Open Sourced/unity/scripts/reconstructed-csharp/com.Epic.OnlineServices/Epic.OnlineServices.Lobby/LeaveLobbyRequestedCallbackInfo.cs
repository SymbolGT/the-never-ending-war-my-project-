using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000424")]
public struct LeaveLobbyRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BE8")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000440")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x1B8680C", Offset = "0x1B8280C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001270")]
		[Address(RVA = "0x1B86814", Offset = "0x1B82814", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000441")]
	[field: Token(Token = "0x4000BE9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001271")]
		[Address(RVA = "0x1B8681C", Offset = "0x1B8281C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001272")]
		[Address(RVA = "0x1B86824", Offset = "0x1B82824", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000442")]
	[field: Token(Token = "0x4000BEA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001273")]
		[Address(RVA = "0x1B8682C", Offset = "0x1B8282C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001274")]
		[Address(RVA = "0x1B86834", Offset = "0x1B82834", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001275")]
	[Address(RVA = "0x1B8683C", Offset = "0x1B8283C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001276")]
	[Address(RVA = "0x1B86844", Offset = "0x1B82844", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
