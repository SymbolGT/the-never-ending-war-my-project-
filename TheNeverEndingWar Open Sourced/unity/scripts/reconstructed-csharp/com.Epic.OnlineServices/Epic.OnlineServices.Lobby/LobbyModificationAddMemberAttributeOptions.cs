using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000455")]
public struct LobbyModificationAddMemberAttributeOptions
{
	[Token(Token = "0x1700047F")]
	public unsafe AttributeData? Attribute
	{
		[CompilerGenerated]
		[Token(Token = "0x6001361")]
		[Address(RVA = "0x1B8D6A8", Offset = "0x1B896A8", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001362")]
		[Address(RVA = "0x1B8D6B8", Offset = "0x1B896B8", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000480")]
	[field: Token(Token = "0x4000CC4")]
	[field: FieldOffset(Offset = "0x48")]
	public LobbyAttributeVisibility Visibility
	{
		[Token(Token = "0x6001363")]
		[Address(RVA = "0x1B8D6D8", Offset = "0x1B896D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001364")]
		[Address(RVA = "0x1B8D6E0", Offset = "0x1B896E0", Length = "0x8")]
		set;
	}
}
