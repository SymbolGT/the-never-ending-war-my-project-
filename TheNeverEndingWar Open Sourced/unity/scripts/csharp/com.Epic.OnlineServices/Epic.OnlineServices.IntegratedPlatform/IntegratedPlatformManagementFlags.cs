using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Flags]
[Token(Token = "0x2000553")]
public enum IntegratedPlatformManagementFlags
{
	[Token(Token = "0x4000E83")]
	Disabled = 1,
	[Token(Token = "0x4000E84")]
	LibraryManagedByApplication = 2,
	[Token(Token = "0x4000E85")]
	LibraryManagedBySDK = 4,
	[Token(Token = "0x4000E86")]
	DisablePresenceMirroring = 8,
	[Token(Token = "0x4000E87")]
	DisableSDKManagedSessions = 0x10,
	[Token(Token = "0x4000E88")]
	PreferEOSIdentity = 0x20,
	[Token(Token = "0x4000E89")]
	PreferIntegratedIdentity = 0x40,
	[Token(Token = "0x4000E8A")]
	ApplicationManagedIdentityLogin = 0x80
}
