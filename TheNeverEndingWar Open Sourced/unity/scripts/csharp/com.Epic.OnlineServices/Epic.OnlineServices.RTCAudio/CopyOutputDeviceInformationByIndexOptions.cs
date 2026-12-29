using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000225")]
public struct CopyOutputDeviceInformationByIndexOptions
{
	[Token(Token = "0x17000213")]
	[field: Token(Token = "0x40006CB")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DeviceIndex
	{
		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x1B661DC", Offset = "0x1B621DC", Length = "0x8")]
		get;
		[Token(Token = "0x6000ABF")]
		[Address(RVA = "0x1B661E4", Offset = "0x1B621E4", Length = "0x8")]
		set;
	}
}
