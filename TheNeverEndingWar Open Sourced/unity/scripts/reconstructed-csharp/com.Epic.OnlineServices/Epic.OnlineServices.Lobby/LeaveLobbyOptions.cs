using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000422")]
public struct LeaveLobbyOptions
{
	[Token(Token = "0x1700043E")]
	[field: Token(Token = "0x4000BE3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001269")]
		[Address(RVA = "0x1B866FC", Offset = "0x1B826FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600126A")]
		[Address(RVA = "0x1B86704", Offset = "0x1B82704", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700043F")]
	[field: Token(Token = "0x4000BE4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600126B")]
		[Address(RVA = "0x1B8670C", Offset = "0x1B8270C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600126C")]
		[Address(RVA = "0x1B86714", Offset = "0x1B82714", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
