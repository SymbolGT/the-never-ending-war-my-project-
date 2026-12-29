using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000400")]
public struct GetConnectStringOptions
{
	[Token(Token = "0x17000402")]
	[field: Token(Token = "0x4000B6F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60011CF")]
		[Address(RVA = "0x1B851F4", Offset = "0x1B811F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011D0")]
		[Address(RVA = "0x1B851FC", Offset = "0x1B811FC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000403")]
	[field: Token(Token = "0x4000B70")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x60011D1")]
		[Address(RVA = "0x1B85204", Offset = "0x1B81204", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011D2")]
		[Address(RVA = "0x1B8520C", Offset = "0x1B8120C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
