using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000211")]
public struct AddNotifyParticipantUpdatedOptions
{
	[Token(Token = "0x170001F0")]
	[field: Token(Token = "0x4000689")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A65")]
		[Address(RVA = "0x1B655C0", Offset = "0x1B615C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A66")]
		[Address(RVA = "0x1B655C8", Offset = "0x1B615C8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001F1")]
	[field: Token(Token = "0x400068A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A67")]
		[Address(RVA = "0x1B655D0", Offset = "0x1B615D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A68")]
		[Address(RVA = "0x1B655D8", Offset = "0x1B615D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
