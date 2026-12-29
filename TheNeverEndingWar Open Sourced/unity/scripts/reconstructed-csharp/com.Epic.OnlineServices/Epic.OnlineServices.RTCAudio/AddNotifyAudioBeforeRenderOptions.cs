using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000207")]
public struct AddNotifyAudioBeforeRenderOptions
{
	[Token(Token = "0x170001E7")]
	[field: Token(Token = "0x4000672")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A49")]
		[Address(RVA = "0x1B65150", Offset = "0x1B61150", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A4A")]
		[Address(RVA = "0x1B65158", Offset = "0x1B61158", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001E8")]
	[field: Token(Token = "0x4000673")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A4B")]
		[Address(RVA = "0x1B65160", Offset = "0x1B61160", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A4C")]
		[Address(RVA = "0x1B65168", Offset = "0x1B61168", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001E9")]
	[field: Token(Token = "0x4000674")]
	[field: FieldOffset(Offset = "0x10")]
	public bool UnmixedAudio
	{
		[Token(Token = "0x6000A4D")]
		[Address(RVA = "0x1B65170", Offset = "0x1B61170", Length = "0x8")]
		get;
		[Token(Token = "0x6000A4E")]
		[Address(RVA = "0x1B65178", Offset = "0x1B61178", Length = "0x8")]
		set;
	}
}
