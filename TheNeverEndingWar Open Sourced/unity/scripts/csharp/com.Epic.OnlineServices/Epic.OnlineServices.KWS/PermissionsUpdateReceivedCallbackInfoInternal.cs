using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000539")]
internal struct PermissionsUpdateReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PermissionsUpdateReceivedCallbackInfo>
{
	[Token(Token = "0x4000E39")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000E3A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000E3B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_KWSUserId;

	[Token(Token = "0x4000E3C")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DateOfBirth;

	[Token(Token = "0x4000E3D")]
	[FieldOffset(Offset = "0x20")]
	private int m_IsMinor;

	[Token(Token = "0x4000E3E")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ParentEmail;

	[Token(Token = "0x1700052C")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001664")]
		[Address(RVA = "0x1B9ACA4", Offset = "0x1B96CA4", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001665")]
	[Address(RVA = "0x1B9ACAC", Offset = "0x1B96CAC", Length = "0x154")]
	public void Get(out PermissionsUpdateReceivedCallbackInfo other)
	{
		other = default;
	}
}
