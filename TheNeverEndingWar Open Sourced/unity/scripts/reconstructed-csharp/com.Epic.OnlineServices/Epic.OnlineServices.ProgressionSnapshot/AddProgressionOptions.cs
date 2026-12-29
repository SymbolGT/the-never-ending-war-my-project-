using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x20002FE")]
public struct AddProgressionOptions
{
	[Token(Token = "0x170002FB")]
	[field: Token(Token = "0x40008D3")]
	[field: FieldOffset(Offset = "0x0")]
	public uint SnapshotId
	{
		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x1B75AB4", Offset = "0x1B71AB4", Length = "0x8")]
		get;
		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x1B75ABC", Offset = "0x1B71ABC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170002FC")]
	[field: Token(Token = "0x40008D4")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Key
	{
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0x1B75AC4", Offset = "0x1B71AC4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E22")]
		[Address(RVA = "0x1B75ACC", Offset = "0x1B71ACC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002FD")]
	[field: Token(Token = "0x40008D5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Value
	{
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0x1B75AD4", Offset = "0x1B71AD4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0x1B75ADC", Offset = "0x1B71ADC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
