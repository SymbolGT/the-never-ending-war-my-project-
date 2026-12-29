using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000209")]
public struct AddNotifyAudioBeforeSendOptions
{
	[Token(Token = "0x170001EA")]
	[field: Token(Token = "0x4000679")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A51")]
		[Address(RVA = "0x1B65280", Offset = "0x1B61280", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A52")]
		[Address(RVA = "0x1B65288", Offset = "0x1B61288", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001EB")]
	[field: Token(Token = "0x400067A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A53")]
		[Address(RVA = "0x1B65290", Offset = "0x1B61290", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A54")]
		[Address(RVA = "0x1B65298", Offset = "0x1B61298", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
