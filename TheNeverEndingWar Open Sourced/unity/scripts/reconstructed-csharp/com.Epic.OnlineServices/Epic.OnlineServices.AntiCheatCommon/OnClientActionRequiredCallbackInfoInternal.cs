using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073E")]
internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>
{
	[Token(Token = "0x40013EC")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40013ED")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40013EE")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientAction m_ClientAction;

	[Token(Token = "0x40013EF")]
	[FieldOffset(Offset = "0x14")]
	private AntiCheatCommonClientActionReason m_ActionReasonCode;

	[Token(Token = "0x40013F0")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ActionReasonDetailsString;

	[Token(Token = "0x1700076D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001E40")]
		[Address(RVA = "0x1BBB20C", Offset = "0x1BB720C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001E41")]
	[Address(RVA = "0x1BBB214", Offset = "0x1BB7214", Length = "0xD0")]
	public unsafe void Get(out OnClientActionRequiredCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.ClientAction__BackingField = AntiCheatCommonClientAction.Invalid;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.ClientHandle__BackingField = m_ClientHandle;
		other.ClientAction__BackingField = m_ClientAction;
		other.ActionReasonCode__BackingField = m_ActionReasonCode;
		Helper.Get(m_ActionReasonDetailsString, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
