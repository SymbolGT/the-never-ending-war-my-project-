using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000A1")]
public static class DeviceApplicationIntegrity
{
	[Token(Token = "0x600021D")]
	[Address(RVA = "0x2F73ADC", Offset = "0x2F6FADC", Length = "0x260")]
	public static Request<string> GetAttestationToken(string challengeNonce)
	{
		return null;
	}

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x2F73D3C", Offset = "0x2F6FD3C", Length = "0x260")]
	public static Request<string> GetIntegrityToken(string challenge_nonce)
	{
		return null;
	}
}
