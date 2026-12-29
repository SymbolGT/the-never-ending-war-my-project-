using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200074F")]
public struct AddExternalIntegrityCatalogOptions
{
	[Token(Token = "0x17000787")]
	[field: Token(Token = "0x4001424")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String PathToBinFile
	{
		[Token(Token = "0x6001E84")]
		[Address(RVA = "0x1BBB7D0", Offset = "0x1BB77D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001E85")]
		[Address(RVA = "0x1BBB7D8", Offset = "0x1BB77D8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
