using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047D")]
public struct LobbyUpdateReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D04")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000495")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60013C2")]
		[Address(RVA = "0x1B8E9F4", Offset = "0x1B8A9F4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x1B8E9FC", Offset = "0x1B8A9FC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000496")]
	[field: Token(Token = "0x4000D05")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x60013C4")]
		[Address(RVA = "0x1B8EA04", Offset = "0x1B8AA04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60013C5")]
		[Address(RVA = "0x1B8EA0C", Offset = "0x1B8AA0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60013C6")]
	[Address(RVA = "0x1B8EA14", Offset = "0x1B8AA14", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60013C7")]
	[Address(RVA = "0x1B8EA1C", Offset = "0x1B8AA1C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
