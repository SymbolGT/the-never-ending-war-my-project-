using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000070")]
internal struct MemoryMonitorCallbackInfoInternal : ICallbackInfoInternal, IGettable<MemoryMonitorCallbackInfo>
{
	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_SystemMemoryMonitorReport;

	[Token(Token = "0x17000058")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x1B4ACE8", Offset = "0x1B46CE8", Length = "0x8")]
		get
		{
			return (IntPtr)0;
		}
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1B4ACF0", Offset = "0x1B46CF0", Length = "0x8C")]
	public void Get(out MemoryMonitorCallbackInfo other)
	{
		other = default;
	}
}
