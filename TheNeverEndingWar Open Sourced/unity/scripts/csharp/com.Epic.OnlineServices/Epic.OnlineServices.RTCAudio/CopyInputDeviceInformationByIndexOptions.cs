using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000223")]
public struct CopyInputDeviceInformationByIndexOptions
{
	[Token(Token = "0x17000212")]
	[field: Token(Token = "0x40006C8")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DeviceIndex
	{
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x1B661B4", Offset = "0x1B621B4", Length = "0x8")]
		get;
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x1B661BC", Offset = "0x1B621BC", Length = "0x8")]
		set;
	}
}
