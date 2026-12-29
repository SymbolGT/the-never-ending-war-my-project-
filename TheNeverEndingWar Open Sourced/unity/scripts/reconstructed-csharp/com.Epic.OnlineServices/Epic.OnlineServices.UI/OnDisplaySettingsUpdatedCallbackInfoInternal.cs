using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000076")]
internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>
{
	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x8")]
	private int m_IsVisible;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0xC")]
	private int m_IsExclusiveInput;

	[Token(Token = "0x1700005D")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x1B4B23C", Offset = "0x1B4723C", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x600046C")]
	[Address(RVA = "0x1B4B244", Offset = "0x1B47244", Length = "0xBC")]
	public void Get(out OnDisplaySettingsUpdatedCallbackInfo other)
	{
		other.ClientData__BackingField = null;
		other.IsVisible__BackingField = false;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_IsVisible, out bool to2);
		other.IsVisible__BackingField = to2;
		Helper.Get(m_IsExclusiveInput, out bool to3);
		other.IsExclusiveInput__BackingField = to3;
	}
}
