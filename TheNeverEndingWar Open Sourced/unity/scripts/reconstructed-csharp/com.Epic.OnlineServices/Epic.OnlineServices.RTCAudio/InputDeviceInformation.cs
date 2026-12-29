using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000233")]
public struct InputDeviceInformation
{
	[Token(Token = "0x17000216")]
	[field: Token(Token = "0x40006D8")]
	[field: FieldOffset(Offset = "0x0")]
	public bool DefaultDevice
	{
		[Token(Token = "0x6000AD2")]
		[Address(RVA = "0x1B66294", Offset = "0x1B62294", Length = "0x8")]
		get;
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0x1B6629C", Offset = "0x1B6229C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000217")]
	[field: Token(Token = "0x40006D9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000AD4")]
		[Address(RVA = "0x1B662A4", Offset = "0x1B622A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AD5")]
		[Address(RVA = "0x1B662AC", Offset = "0x1B622AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000218")]
	[field: Token(Token = "0x40006DA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DeviceName
	{
		[Token(Token = "0x6000AD6")]
		[Address(RVA = "0x1B662B4", Offset = "0x1B622B4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AD7")]
		[Address(RVA = "0x1B662BC", Offset = "0x1B622BC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
