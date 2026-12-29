using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000771")]
internal struct OnClientIntegrityViolatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientIntegrityViolatedCallbackInfo>
{
	[Token(Token = "0x4001479")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400147A")]
	[FieldOffset(Offset = "0x8")]
	private AntiCheatClientViolationType m_ViolationType;

	[Token(Token = "0x400147B")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ViolationMessage;

	[Token(Token = "0x17000793")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001EDE")]
		[Address(RVA = "0x1BBDCF4", Offset = "0x1BB9CF4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001EDF")]
	[Address(RVA = "0x1BBDCFC", Offset = "0x1BB9CFC", Length = "0xC0")]
	public unsafe void Get(out OnClientIntegrityViolatedCallbackInfo other)
	{
		other.ViolationType__BackingField = AntiCheatClientViolationType.Invalid;
		other.ViolationMessage__BackingField = null;
		other.ClientData__BackingField = null;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.ViolationType__BackingField = m_ViolationType;
		Helper.Get(m_ViolationMessage, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
