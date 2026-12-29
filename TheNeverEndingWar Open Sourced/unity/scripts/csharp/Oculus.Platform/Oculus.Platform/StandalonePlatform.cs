using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Obsolete("StandalonePlatform is deprecated. Use Core.Initialize() or Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
[Token(Token = "0x20000F5")]
public sealed class StandalonePlatform
{
	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	[Token(Token = "0x6000394")]
	[Address(RVA = "0x2F927EC", Offset = "0x2F8E7EC", Length = "0xCC")]
	public Request<PlatformInitialize> InitializeInEditor()
	{
		return null;
	}

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	[Token(Token = "0x6000395")]
	[Address(RVA = "0x2F928B8", Offset = "0x2F8E8B8", Length = "0x88")]
	public Request<PlatformInitialize> AsyncInitialize(ulong appID, string accessToken)
	{
		return null;
	}

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	[Token(Token = "0x6000396")]
	[Address(RVA = "0x2F92944", Offset = "0x2F8E944", Length = "0x88")]
	public Request<PlatformInitialize> AsyncInitializeWithAccessTokenAndOptions(string appId, string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions)
	{
		return null;
	}

	[Token(Token = "0x6000397")]
	[Address(RVA = "0x2F929CC", Offset = "0x2F8E9CC", Length = "0x8")]
	public StandalonePlatform()
	{
	}
}
