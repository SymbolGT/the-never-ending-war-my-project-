using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200031D")]
public struct GetJoinInfoOptions
{
	[Token(Token = "0x17000311")]
	[field: Token(Token = "0x4000909")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000E7B")]
		[Address(RVA = "0x1B771EC", Offset = "0x1B731EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E7C")]
		[Address(RVA = "0x1B771F4", Offset = "0x1B731F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000312")]
	[field: Token(Token = "0x400090A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000E7D")]
		[Address(RVA = "0x1B771FC", Offset = "0x1B731FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E7E")]
		[Address(RVA = "0x1B77204", Offset = "0x1B73204", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
