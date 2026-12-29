using System;
using Cpp2ILInjected;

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
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6001EDF")]
	[Address(RVA = "0x1BBDCFC", Offset = "0x1BB9CFC", Length = "0xC0")]
	public void Get(out OnClientIntegrityViolatedCallbackInfo other)
	{
		other = default;
	}
}
