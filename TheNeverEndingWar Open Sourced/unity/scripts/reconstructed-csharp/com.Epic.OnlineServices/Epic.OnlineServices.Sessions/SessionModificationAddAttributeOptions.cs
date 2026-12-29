using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000191")]
public struct SessionModificationAddAttributeOptions
{
	[Token(Token = "0x17000174")]
	public unsafe AttributeData? SessionAttribute
	{
		[CompilerGenerated]
		[Token(Token = "0x600088D")]
		[Address(RVA = "0x1B5CD10", Offset = "0x1B58D10", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x600088E")]
		[Address(RVA = "0x1B5CD20", Offset = "0x1B58D20", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000175")]
	[field: Token(Token = "0x4000520")]
	[field: FieldOffset(Offset = "0x48")]
	public SessionAttributeAdvertisementType AdvertisementType
	{
		[Token(Token = "0x600088F")]
		[Address(RVA = "0x1B5CD40", Offset = "0x1B58D40", Length = "0x8")]
		get;
		[Token(Token = "0x6000890")]
		[Address(RVA = "0x1B5CD48", Offset = "0x1B58D48", Length = "0x8")]
		set;
	}
}
