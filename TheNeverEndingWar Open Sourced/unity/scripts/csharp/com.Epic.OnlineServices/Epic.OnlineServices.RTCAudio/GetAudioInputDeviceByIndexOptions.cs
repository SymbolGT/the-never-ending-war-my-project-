using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000227")]
public struct GetAudioInputDeviceByIndexOptions
{
	[Token(Token = "0x17000214")]
	[field: Token(Token = "0x40006CE")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DeviceInfoIndex
	{
		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x1B66204", Offset = "0x1B62204", Length = "0x8")]
		get;
		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x1B6620C", Offset = "0x1B6220C", Length = "0x8")]
		set;
	}
}
