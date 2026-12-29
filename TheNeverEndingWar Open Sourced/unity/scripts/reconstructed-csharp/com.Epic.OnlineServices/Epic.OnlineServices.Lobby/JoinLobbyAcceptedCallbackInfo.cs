using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200040E")]
public struct JoinLobbyAcceptedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000B97")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000414")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001201")]
		[Address(RVA = "0x1B859C8", Offset = "0x1B819C8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001202")]
		[Address(RVA = "0x1B859D0", Offset = "0x1B819D0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000415")]
	[field: Token(Token = "0x4000B98")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001203")]
		[Address(RVA = "0x1B859D8", Offset = "0x1B819D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001204")]
		[Address(RVA = "0x1B859E0", Offset = "0x1B819E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000416")]
	[field: Token(Token = "0x4000B99")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong UiEventId
	{
		[Token(Token = "0x6001205")]
		[Address(RVA = "0x1B859E8", Offset = "0x1B819E8", Length = "0x8")]
		get;
		[Token(Token = "0x6001206")]
		[Address(RVA = "0x1B859F0", Offset = "0x1B819F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001207")]
	[Address(RVA = "0x1B859F8", Offset = "0x1B819F8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001208")]
	[Address(RVA = "0x1B85A00", Offset = "0x1B81A00", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
