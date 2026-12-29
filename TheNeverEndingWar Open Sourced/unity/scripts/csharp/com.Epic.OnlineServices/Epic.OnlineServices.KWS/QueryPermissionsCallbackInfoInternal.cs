using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053F")]
internal struct QueryPermissionsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryPermissionsCallbackInfo>
{
	[Token(Token = "0x4000E4F")]
	[FieldOffset(Offset = "0x0")]
	private Result m_ResultCode;

	[Token(Token = "0x4000E50")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E51")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E52")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_KWSUserId;

	[Token(Token = "0x4000E53")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_DateOfBirth;

	[Token(Token = "0x4000E54")]
	[FieldOffset(Offset = "0x28")]
	private int m_IsMinor;

	[Token(Token = "0x4000E55")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x17000539")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001684")]
		[Address(RVA = "0x1B9AFE0", Offset = "0x1B96FE0", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001685")]
	[Address(RVA = "0x1B9AFE8", Offset = "0x1B96FE8", Length = "0x160")]
	public void Get(out QueryPermissionsCallbackInfo other)
	{
		other = default;
	}
}
