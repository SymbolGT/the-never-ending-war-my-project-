using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200028C")]
public struct SetOutputDeviceSettingsOptions
{
	[Token(Token = "0x17000259")]
	[field: Token(Token = "0x400077C")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C26")]
		[Address(RVA = "0x1B6E614", Offset = "0x1B6A614", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x1B6E61C", Offset = "0x1B6A61C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700025A")]
	[field: Token(Token = "0x400077D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RealDeviceId
	{
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x1B6E624", Offset = "0x1B6A624", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C29")]
		[Address(RVA = "0x1B6E62C", Offset = "0x1B6A62C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
