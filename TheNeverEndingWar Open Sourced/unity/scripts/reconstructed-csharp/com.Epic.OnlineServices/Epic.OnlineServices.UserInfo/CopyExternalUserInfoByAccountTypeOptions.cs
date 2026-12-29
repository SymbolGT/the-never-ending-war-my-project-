using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000031")]
public struct CopyExternalUserInfoByAccountTypeOptions
{
	[Token(Token = "0x1700001B")]
	[field: Token(Token = "0x4000188")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x1B48068", Offset = "0x1B44068", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000387")]
		[Address(RVA = "0x1B48070", Offset = "0x1B44070", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001C")]
	[field: Token(Token = "0x4000189")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x1B48078", Offset = "0x1B44078", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x1B48080", Offset = "0x1B44080", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001D")]
	[field: Token(Token = "0x400018A")]
	[field: FieldOffset(Offset = "0x10")]
	public ExternalAccountType AccountType
	{
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x1B48088", Offset = "0x1B44088", Length = "0x8")]
		get;
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x1B48090", Offset = "0x1B44090", Length = "0x8")]
		set;
	}
}
