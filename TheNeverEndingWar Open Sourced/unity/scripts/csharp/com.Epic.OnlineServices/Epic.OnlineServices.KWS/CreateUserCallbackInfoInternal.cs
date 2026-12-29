using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051B")]
internal struct CreateUserCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreateUserCallbackInfo>
{
	[Token(Token = "0x4000E04")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E05")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E06")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E07")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_KWSUserId;

	[Token(Token = "0x4000E08")]
	[FieldOffset(Offset = "0x20")]
	private int m_IsMinor;

	[Token(Token = "0x17000517")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x60015F5")]
		[Address(RVA = "0x1B98034", Offset = "0x1B94034", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x60015F6")]
	[Address(RVA = "0x1B9803C", Offset = "0x1B9403C", Length = "0x114")]
	public void Get(out CreateUserCallbackInfo other)
	{
		other = default;
	}
}
