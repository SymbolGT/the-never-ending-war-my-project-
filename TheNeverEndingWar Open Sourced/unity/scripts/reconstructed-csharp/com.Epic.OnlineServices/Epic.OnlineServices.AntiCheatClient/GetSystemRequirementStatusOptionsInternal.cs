using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200076C")]
internal struct GetSystemRequirementStatusOptionsInternal : ISettable<GetSystemRequirementStatusOptions>, IDisposable
{
	[Token(Token = "0x4001472")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001473")]
	[FieldOffset(Offset = "0x4")]
	private AntiCheatCommonClientSystemConfig m_ClientSystemConfig;

	[Token(Token = "0x4001474")]
	[FieldOffset(Offset = "0x8")]
	private uint m_OutReasonLength;

	[Token(Token = "0x6001ECA")]
	[Address(RVA = "0x1BBCA98", Offset = "0x1BB8A98", Length = "0x1C")]
	public void Set(ref GetSystemRequirementStatusOptions other)
	{
		m_ApiVersion = 1;
		m_ClientSystemConfig = other.ClientSystemConfig__BackingField;
		m_OutReasonLength = other.OutReasonLength__BackingField;
	}

	[Token(Token = "0x6001ECB")]
	[Address(RVA = "0x1BBD8DC", Offset = "0x1BB98DC", Length = "0x4")]
	public void Dispose()
	{
	}
}
