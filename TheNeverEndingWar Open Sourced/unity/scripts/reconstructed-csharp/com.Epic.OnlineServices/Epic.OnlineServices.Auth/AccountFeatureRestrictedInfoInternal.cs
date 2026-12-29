using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007BB")]
internal struct AccountFeatureRestrictedInfoInternal : IGettable<AccountFeatureRestrictedInfo>
{
	[Token(Token = "0x400159A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400159B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_VerificationURI;

	[Token(Token = "0x6002050")]
	[Address(RVA = "0x1BC41A0", Offset = "0x1BC01A0", Length = "0x88")]
	public void Get(out AccountFeatureRestrictedInfo other)
	{
		other.VerificationURI__BackingField = null;
		Helper.Get(m_VerificationURI, out Utf8String to);
		other.VerificationURI__BackingField = to;
		// not recovered: Method not found @1833880
	}
}
