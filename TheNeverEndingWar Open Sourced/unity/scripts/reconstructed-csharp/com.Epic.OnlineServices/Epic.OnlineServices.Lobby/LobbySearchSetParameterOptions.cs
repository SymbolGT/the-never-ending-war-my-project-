using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000479")]
public struct LobbySearchSetParameterOptions
{
	[Token(Token = "0x17000492")]
	public unsafe AttributeData? Parameter
	{
		[CompilerGenerated]
		[Token(Token = "0x60013B8")]
		[Address(RVA = "0x1B8E8F4", Offset = "0x1B8A8F4", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x60013B9")]
		[Address(RVA = "0x1B8E904", Offset = "0x1B8A904", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000493")]
	[field: Token(Token = "0x4000CFD")]
	[field: FieldOffset(Offset = "0x48")]
	public ComparisonOp ComparisonOp
	{
		[Token(Token = "0x60013BA")]
		[Address(RVA = "0x1B8E924", Offset = "0x1B8A924", Length = "0x8")]
		get;
		[Token(Token = "0x60013BB")]
		[Address(RVA = "0x1B8E92C", Offset = "0x1B8A92C", Length = "0x8")]
		set;
	}
}
