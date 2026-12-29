using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002B")]
public struct CopyBestDisplayNameOptions
{
	[Token(Token = "0x17000013")]
	[field: Token(Token = "0x4000175")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x1B47D28", Offset = "0x1B43D28", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x1B47D30", Offset = "0x1B43D30", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000014")]
	[field: Token(Token = "0x4000176")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x1B47D38", Offset = "0x1B43D38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x1B47D40", Offset = "0x1B43D40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
