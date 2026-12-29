using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012C")]
public struct IsUserInSessionOptions
{
	[Token(Token = "0x17000113")]
	[field: Token(Token = "0x4000462")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionName
	{
		[Token(Token = "0x600070B")]
		[Address(RVA = "0x1B55DA4", Offset = "0x1B51DA4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600070C")]
		[Address(RVA = "0x1B55DAC", Offset = "0x1B51DAC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000114")]
	[field: Token(Token = "0x4000463")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x600070D")]
		[Address(RVA = "0x1B55DB4", Offset = "0x1B51DB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600070E")]
		[Address(RVA = "0x1B55DBC", Offset = "0x1B51DBC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
