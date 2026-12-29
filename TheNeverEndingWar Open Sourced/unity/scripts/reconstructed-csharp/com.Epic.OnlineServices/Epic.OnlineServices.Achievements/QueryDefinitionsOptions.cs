using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000848")]
public struct QueryDefinitionsOptions
{
	[Token(Token = "0x170008A1")]
	[field: Token(Token = "0x400171D")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x600227F")]
		[Address(RVA = "0x1BCC640", Offset = "0x1BC8640", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002280")]
		[Address(RVA = "0x1BCC648", Offset = "0x1BC8648", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008A2")]
	[field: Token(Token = "0x400171E")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId EpicUserId_DEPRECATED
	{
		[Token(Token = "0x6002281")]
		[Address(RVA = "0x1BCC650", Offset = "0x1BC8650", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002282")]
		[Address(RVA = "0x1BCC658", Offset = "0x1BC8658", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008A3")]
	[field: Token(Token = "0x400171F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String[] HiddenAchievementIds_DEPRECATED
	{
		[Token(Token = "0x6002283")]
		[Address(RVA = "0x1BCC660", Offset = "0x1BC8660", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002284")]
		[Address(RVA = "0x1BCC668", Offset = "0x1BC8668", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
