using System.Collections.Generic;
using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200009E")]
public static class Consent
{
	[Token(Token = "0x600021B")]
	[Address(RVA = "0x2F7355C", Offset = "0x2F6F55C", Length = "0x2C0")]
	public static Request<ConsentStatusResult[]> GetConsentStatus(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null)
	{
		return null;
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x2F7381C", Offset = "0x2F6F81C", Length = "0x2C0")]
	public static Request<ConsentLaunchResult> LaunchConsentIfRequired(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null)
	{
		return null;
	}
}
