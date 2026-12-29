using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021F")]
public struct AudioOutputDeviceInfo
{
	[Token(Token = "0x1700020A")]
	[field: Token(Token = "0x40006B9")]
	[field: FieldOffset(Offset = "0x0")]
	public bool DefaultDevice
	{
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x1B65F68", Offset = "0x1B61F68", Length = "0x8")]
		get;
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x1B65F70", Offset = "0x1B61F70", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700020B")]
	[field: Token(Token = "0x40006BA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x1B65F78", Offset = "0x1B61F78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x1B65F80", Offset = "0x1B61F80", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700020C")]
	[field: Token(Token = "0x40006BB")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DeviceName
	{
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x1B65F88", Offset = "0x1B61F88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AAC")]
		[Address(RVA = "0x1B65F90", Offset = "0x1B61F90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
