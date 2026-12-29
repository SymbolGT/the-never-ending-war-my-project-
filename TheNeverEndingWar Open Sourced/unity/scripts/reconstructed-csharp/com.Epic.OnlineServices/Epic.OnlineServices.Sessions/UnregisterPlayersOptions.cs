using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C0")]
public struct UnregisterPlayersOptions
{
	[Token(Token = "0x17000193")]
	[field: Token(Token = "0x40005AF")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x600092C")]
		[Address(RVA = "0x1B60A78", Offset = "0x1B5CA78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600092D")]
		[Address(RVA = "0x1B60A80", Offset = "0x1B5CA80", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000194")]
	[field: Token(Token = "0x40005B0")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId[] PlayersToUnregister
	{
		[Token(Token = "0x600092E")]
		[Address(RVA = "0x1B60A88", Offset = "0x1B5CA88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600092F")]
		[Address(RVA = "0x1B60A90", Offset = "0x1B5CA90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
