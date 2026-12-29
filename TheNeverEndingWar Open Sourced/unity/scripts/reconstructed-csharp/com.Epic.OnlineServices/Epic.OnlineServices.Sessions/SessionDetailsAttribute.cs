using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200017C")]
public struct SessionDetailsAttribute
{
	[Token(Token = "0x17000152")]
	public unsafe AttributeData? Data
	{
		[CompilerGenerated]
		[Token(Token = "0x600082C")]
		[Address(RVA = "0x1B5B9B0", Offset = "0x1B579B0", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			AttributeData? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x600082D")]
		[Address(RVA = "0x1B5B9C0", Offset = "0x1B579C0", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000153")]
	[field: Token(Token = "0x40004DA")]
	[field: FieldOffset(Offset = "0x48")]
	public SessionAttributeAdvertisementType AdvertisementType
	{
		[Token(Token = "0x600082E")]
		[Address(RVA = "0x1B5B9E0", Offset = "0x1B579E0", Length = "0x8")]
		get;
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x1B5B9E8", Offset = "0x1B579E8", Length = "0x8")]
		set;
	}
}
