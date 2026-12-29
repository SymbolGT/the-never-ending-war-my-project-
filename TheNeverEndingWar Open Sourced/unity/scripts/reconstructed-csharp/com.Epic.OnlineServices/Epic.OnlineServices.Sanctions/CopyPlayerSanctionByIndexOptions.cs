using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001C8")]
public struct CopyPlayerSanctionByIndexOptions
{
	[Token(Token = "0x1700019C")]
	[field: Token(Token = "0x40005C3")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6000946")]
		[Address(RVA = "0x1B60D1C", Offset = "0x1B5CD1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000947")]
		[Address(RVA = "0x1B60D24", Offset = "0x1B5CD24", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700019D")]
	[field: Token(Token = "0x40005C4")]
	[field: FieldOffset(Offset = "0x8")]
	public uint SanctionIndex
	{
		[Token(Token = "0x6000948")]
		[Address(RVA = "0x1B60D2C", Offset = "0x1B5CD2C", Length = "0x8")]
		get;
		[Token(Token = "0x6000949")]
		[Address(RVA = "0x1B60D34", Offset = "0x1B5CD34", Length = "0x8")]
		set;
	}
}
