using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200022B")]
public struct GetAudioOutputDeviceByIndexOptions
{
	[Token(Token = "0x17000215")]
	[field: Token(Token = "0x40006D2")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DeviceInfoIndex
	{
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x1B6623C", Offset = "0x1B6223C", Length = "0x8")]
		get;
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x1B66244", Offset = "0x1B62244", Length = "0x8")]
		set;
	}
}
