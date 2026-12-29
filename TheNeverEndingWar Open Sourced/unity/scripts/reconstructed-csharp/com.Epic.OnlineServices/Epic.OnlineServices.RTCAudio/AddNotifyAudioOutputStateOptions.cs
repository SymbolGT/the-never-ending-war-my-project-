using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200020F")]
public struct AddNotifyAudioOutputStateOptions
{
	[Token(Token = "0x170001EE")]
	[field: Token(Token = "0x4000684")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A5F")]
		[Address(RVA = "0x1B654B0", Offset = "0x1B614B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A60")]
		[Address(RVA = "0x1B654B8", Offset = "0x1B614B8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001EF")]
	[field: Token(Token = "0x4000685")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A61")]
		[Address(RVA = "0x1B654C0", Offset = "0x1B614C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x1B654C8", Offset = "0x1B614C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
