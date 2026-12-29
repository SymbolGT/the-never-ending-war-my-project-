using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000544")]
public struct RequestPermissionsOptions
{
	[Token(Token = "0x1700053F")]
	[field: Token(Token = "0x4000E5F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001694")]
		[Address(RVA = "0x1B9B360", Offset = "0x1B97360", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001695")]
		[Address(RVA = "0x1B9B368", Offset = "0x1B97368", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000540")]
	[field: Token(Token = "0x4000E60")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String[] PermissionKeys
	{
		[Token(Token = "0x6001696")]
		[Address(RVA = "0x1B9B370", Offset = "0x1B97370", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001697")]
		[Address(RVA = "0x1B9B378", Offset = "0x1B97378", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
