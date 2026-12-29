using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000740")]
internal struct OnClientAuthStatusChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientAuthStatusChangedCallbackInfo>
{
	[Token(Token = "0x40013F4")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x40013F5")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_ClientHandle;

	[Token(Token = "0x40013F6")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonClientAuthStatus m_ClientAuthStatus;

	[Token(Token = "0x17000771")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6001E4A")]
		[Address(RVA = "0x1BBB324", Offset = "0x1BB7324", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6001E4B")]
	[Address(RVA = "0x1BBB32C", Offset = "0x1BB732C", Length = "0x9C")]
	public void Get(out OnClientAuthStatusChangedCallbackInfo other)
	{
		other.ClientHandle__BackingField = (IntPtr)0;
		other.ClientAuthStatus__BackingField = AntiCheatCommonClientAuthStatus.Invalid;
		other.ClientData__BackingField = null;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		other.ClientHandle__BackingField = m_ClientHandle;
		other.ClientAuthStatus__BackingField = m_ClientAuthStatus;
	}
}
