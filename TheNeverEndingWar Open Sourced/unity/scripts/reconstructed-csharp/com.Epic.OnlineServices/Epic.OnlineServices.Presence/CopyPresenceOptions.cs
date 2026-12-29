using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000317")]
public struct CopyPresenceOptions
{
	[Token(Token = "0x1700030C")]
	[field: Token(Token = "0x40008FC")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000E6A")]
		[Address(RVA = "0x1B76E34", Offset = "0x1B72E34", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E6B")]
		[Address(RVA = "0x1B76E3C", Offset = "0x1B72E3C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700030D")]
	[field: Token(Token = "0x40008FD")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000E6C")]
		[Address(RVA = "0x1B76E44", Offset = "0x1B72E44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E6D")]
		[Address(RVA = "0x1B76E4C", Offset = "0x1B72E4C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
