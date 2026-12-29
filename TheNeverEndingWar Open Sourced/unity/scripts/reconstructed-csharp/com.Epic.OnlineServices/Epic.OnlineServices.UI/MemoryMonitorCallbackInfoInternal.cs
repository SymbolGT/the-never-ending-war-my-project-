using System;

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
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1B4ACF0", Offset = "0x1B46CF0", Length = "0x8C")]
	public void Get(out MemoryMonitorCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.SystemMemoryMonitorReport__BackingField = (IntPtr)0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.SystemMemoryMonitorReport__BackingField = m_SystemMemoryMonitorReport;
	}
}
