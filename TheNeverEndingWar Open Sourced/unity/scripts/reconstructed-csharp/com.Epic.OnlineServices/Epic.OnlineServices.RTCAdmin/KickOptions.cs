using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AC")]
public struct KickOptions
{
	[Token(Token = "0x17000295")]
	[field: Token(Token = "0x40007F2")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String RoomName
	{
		[Token(Token = "0x6000CBE")]
		[Address(RVA = "0x1B6F940", Offset = "0x1B6B940", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CBF")]
		[Address(RVA = "0x1B6F948", Offset = "0x1B6B948", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000296")]
	[field: Token(Token = "0x40007F3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6000CC0")]
		[Address(RVA = "0x1B6F950", Offset = "0x1B6B950", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x1B6F958", Offset = "0x1B6B958", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
