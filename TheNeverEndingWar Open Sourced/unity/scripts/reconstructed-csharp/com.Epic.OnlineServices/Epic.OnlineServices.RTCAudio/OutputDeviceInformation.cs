using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000274")]
public struct OutputDeviceInformation
{
	[Token(Token = "0x17000240")]
	[field: Token(Token = "0x4000710")]
	[field: FieldOffset(Offset = "0x0")]
	public bool DefaultDevice
	{
		[Token(Token = "0x6000BBB")]
		[Address(RVA = "0x1B6B6A8", Offset = "0x1B676A8", Length = "0x8")]
		get;
		[Token(Token = "0x6000BBC")]
		[Address(RVA = "0x1B6B6B0", Offset = "0x1B676B0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000241")]
	[field: Token(Token = "0x4000711")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DeviceId
	{
		[Token(Token = "0x6000BBD")]
		[Address(RVA = "0x1B6B6B8", Offset = "0x1B676B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BBE")]
		[Address(RVA = "0x1B6B6C0", Offset = "0x1B676C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000242")]
	[field: Token(Token = "0x4000712")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DeviceName
	{
		[Token(Token = "0x6000BBF")]
		[Address(RVA = "0x1B6B6C8", Offset = "0x1B676C8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000BC0")]
		[Address(RVA = "0x1B6B6D0", Offset = "0x1B676D0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
