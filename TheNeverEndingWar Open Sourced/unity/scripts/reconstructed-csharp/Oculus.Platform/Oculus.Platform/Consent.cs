using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x200009E")]
public static class Consent
{
	[Token(Token = "0x600021B")]
	[Address(RVA = "0x2F7355C", Offset = "0x2F6F55C", Length = "0x2C0")]
	public static Request<ConsentStatusResult[]> GetConsentStatus(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDC0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D31CE0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2CDA0]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)consentFlowName);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)version);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)extraParams);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2BDB8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3B0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE770]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ConsentStatusResult[]>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ConsentStatusResult[]>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x2F7381C", Offset = "0x2F6F81C", Length = "0x2C0")]
	public static Request<ConsentLaunchResult> LaunchConsentIfRequired(string consentFlowName, string version = null, Dictionary<string, string> extraParams = null)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDC0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D31CE0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2CDA0]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)consentFlowName);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)version);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)extraParams);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2BDB8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E520]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE828]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ConsentLaunchResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ConsentLaunchResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}
}
