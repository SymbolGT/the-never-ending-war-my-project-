using System;
using System.Collections.Generic;
using Oculus.Platform.Models;
using UnityEngine;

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
		PlatformSettings instance = PlatformSettings.Instance;
		if ((object)instance != null)
		{
			bool flag = string.IsNullOrEmpty(instance.ovrMobileAppID);
			bool flag2 = !flag;
			object obj = !flag2;
			nint num = unchecked((nint)null);
			UnityException ex2;
			if (obj == null)
			{
				PlatformSettings instance2 = PlatformSettings.Instance;
				bool flag3 = (object)instance2 == null;
				num = unchecked((nint)null);
				if (flag3)
				{
					goto IL_011e;
				}
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v48 @ X8_v4+98]
				object value = 0;
				bool flag4 = string.IsNullOrEmpty((string)value);
				bool flag5 = !flag4;
				object obj4 = !flag5;
				if (obj4 == null)
				{
					ulong num2 = ulong.Parse(instance2.ovrMobileAppID);
					string accessToken = default;
					return ((StandalonePlatform)num2).AsyncInitialize(num2, accessToken);
				}
				// not recovered: Method not found @18338E0
				UnityException ex = null;
				// not recovered: Unmanaged memory load: [3D29518]
				object obj5 = 0;
				ex2 = ex;
				num = unchecked((nint)null);
			}
			else
			{
				// not recovered: Method not found @18338E0
				UnityException ex3 = null;
				// not recovered: Unmanaged memory load: [3D29508]
				object obj5 = 0;
				ex2 = ex3;
			}
			// not recovered: Method not found @18338E0
			string message = default;
			ex2._002Ector(message);
			// not recovered: Method not found @18338E0
			return (Request<PlatformInitialize>)(object)new ArgumentNullException();
		}
		goto IL_011e;
		IL_011e:
		throw new NullReferenceException();
	}

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	[Token(Token = "0x6000395")]
	[Address(RVA = "0x2F928B8", Offset = "0x2F8E8B8", Length = "0x88")]
	public Request<PlatformInitialize> AsyncInitialize(ulong appID, string accessToken)
	{
		PlatformSettings instance = PlatformSettings.Instance;
		if ((object)instance != null)
		{
			instance.ovrUseStandalonePlatform = true;
			ulong num = default;
			string appId = num.ToString();
			return Core.AsyncInitialize(appId);
		}
		return (Request<PlatformInitialize>)(object)new NullReferenceException();
	}

	[Obsolete("Use Core.AsyncInitialize() with UseStandalonePlatform enabled in Platform Settings instead.")]
	[Token(Token = "0x6000396")]
	[Address(RVA = "0x2F92944", Offset = "0x2F8E944", Length = "0x88")]
	public Request<PlatformInitialize> AsyncInitializeWithAccessTokenAndOptions(string appId, string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions)
	{
		PlatformSettings instance = PlatformSettings.Instance;
		if ((object)instance != null)
		{
			instance.ovrUseStandalonePlatform = true;
			return Core.AsyncInitialize(accessToken, initConfigOptions, appId);
		}
		return (Request<PlatformInitialize>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000397")]
	[Address(RVA = "0x2F929CC", Offset = "0x2F8E9CC", Length = "0x8")]
	public StandalonePlatform()
	{
	}
}
