using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000082")]
internal struct OnScreenKeyboardRequestedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnScreenKeyboardRequestedCallbackInfo>
{
	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x8")]
	private OnScreenKeyboardType m_Type;

	[Token(Token = "0x17000063")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x1B4C0B8", Offset = "0x1B480B8", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000492")]
	[Address(RVA = "0x1B4C0C0", Offset = "0x1B480C0", Length = "0x8C")]
	public void Get(out OnScreenKeyboardRequestedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.Type__BackingField = OnScreenKeyboardType.None;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.Type__BackingField = m_Type;
	}
}
