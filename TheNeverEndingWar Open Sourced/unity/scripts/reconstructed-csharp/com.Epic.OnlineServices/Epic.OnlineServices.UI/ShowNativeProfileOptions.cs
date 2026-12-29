using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000AA")]
public struct ShowNativeProfileOptions
{
	[Token(Token = "0x17000093")]
	[field: Token(Token = "0x400031A")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600052B")]
		[Address(RVA = "0x1B4DE28", Offset = "0x1B49E28", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x1B4DE30", Offset = "0x1B49E30", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000094")]
	[field: Token(Token = "0x400031B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x1B4DE38", Offset = "0x1B49E38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x1B4DE40", Offset = "0x1B49E40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
