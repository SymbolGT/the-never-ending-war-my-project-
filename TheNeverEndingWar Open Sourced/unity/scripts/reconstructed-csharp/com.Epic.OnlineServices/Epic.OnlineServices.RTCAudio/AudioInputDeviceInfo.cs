using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021B")]
public struct AudioInputDeviceInfo
{
	[Token(Token = "0x17000202")]
	[field: Token(Token = "0x40006AA")]
	[field: FieldOffset(Offset = "0x0")]
	public bool DefaultDevice
	{
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0x1B65D1C", Offset = "0x1B61D1C", Length = "0x8")]
		get;
		[Token(Token = "0x6000A95")]
		[Address(RVA = "0x1B65D24", Offset = "0x1B61D24", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000203")]
	[field: Token(Token = "0x40006AB")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000A96")]
		[Address(RVA = "0x1B65D2C", Offset = "0x1B61D2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A97")]
		[Address(RVA = "0x1B65D34", Offset = "0x1B61D34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000204")]
	[field: Token(Token = "0x40006AC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DeviceName
	{
		[Token(Token = "0x6000A98")]
		[Address(RVA = "0x1B65D3C", Offset = "0x1B61D3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A99")]
		[Address(RVA = "0x1B65D44", Offset = "0x1B61D44", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
