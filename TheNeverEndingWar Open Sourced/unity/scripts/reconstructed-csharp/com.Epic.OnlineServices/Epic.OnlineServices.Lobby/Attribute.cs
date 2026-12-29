using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EA")]
public struct Attribute
{
	[Token(Token = "0x170003DB")]
	public unsafe AttributeData? Data
	{
		[CompilerGenerated]
		[Token(Token = "0x6001166")]
		[Address(RVA = "0x1B8401C", Offset = "0x1B8001C", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001167")]
		[Address(RVA = "0x1B8402C", Offset = "0x1B8002C", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003DC")]
	[field: Token(Token = "0x4000B1D")]
	[field: FieldOffset(Offset = "0x48")]
	public LobbyAttributeVisibility Visibility
	{
		[Token(Token = "0x6001168")]
		[Address(RVA = "0x1B8404C", Offset = "0x1B8004C", Length = "0x8")]
		get;
		[Token(Token = "0x6001169")]
		[Address(RVA = "0x1B84054", Offset = "0x1B80054", Length = "0x8")]
		set;
	}
}
