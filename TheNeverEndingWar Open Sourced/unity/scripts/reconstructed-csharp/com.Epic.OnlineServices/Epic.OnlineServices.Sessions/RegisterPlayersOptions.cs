using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200016E")]
public struct RegisterPlayersOptions
{
	[Token(Token = "0x1700013E")]
	[field: Token(Token = "0x40004B0")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x60007F1")]
		[Address(RVA = "0x1B5AECC", Offset = "0x1B56ECC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007F2")]
		[Address(RVA = "0x1B5AED4", Offset = "0x1B56ED4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700013F")]
	[field: Token(Token = "0x40004B1")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId[] PlayersToRegister
	{
		[Token(Token = "0x60007F3")]
		[Address(RVA = "0x1B5AEDC", Offset = "0x1B56EDC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007F4")]
		[Address(RVA = "0x1B5AEE4", Offset = "0x1B56EE4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
