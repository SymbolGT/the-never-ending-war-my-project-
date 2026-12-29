using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002D")]
public struct CopyBestDisplayNameWithPlatformOptions
{
	[Token(Token = "0x17000015")]
	[field: Token(Token = "0x400017A")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x1B47E28", Offset = "0x1B43E28", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x1B47E30", Offset = "0x1B43E30", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000016")]
	[field: Token(Token = "0x400017B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x1B47E38", Offset = "0x1B43E38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x1B47E40", Offset = "0x1B43E40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000017")]
	[field: Token(Token = "0x400017C")]
	[field: FieldOffset(Offset = "0x10")]
	public uint TargetPlatformType
	{
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x1B47E48", Offset = "0x1B43E48", Length = "0x8")]
		get;
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x1B47E50", Offset = "0x1B43E50", Length = "0x8")]
		set;
	}
}
