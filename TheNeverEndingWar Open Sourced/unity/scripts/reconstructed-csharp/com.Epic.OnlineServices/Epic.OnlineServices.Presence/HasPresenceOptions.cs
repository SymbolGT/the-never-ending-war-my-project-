using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000321")]
public struct HasPresenceOptions
{
	[Token(Token = "0x17000314")]
	[field: Token(Token = "0x4000911")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000E85")]
		[Address(RVA = "0x1B773E0", Offset = "0x1B733E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E86")]
		[Address(RVA = "0x1B773E8", Offset = "0x1B733E8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000315")]
	[field: Token(Token = "0x4000912")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000E87")]
		[Address(RVA = "0x1B773F0", Offset = "0x1B733F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E88")]
		[Address(RVA = "0x1B773F8", Offset = "0x1B733F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
