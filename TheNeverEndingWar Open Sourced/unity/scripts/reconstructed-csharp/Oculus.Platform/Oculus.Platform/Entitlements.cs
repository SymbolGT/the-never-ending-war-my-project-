using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000A2")]
public static class Entitlements
{
	[Token(Token = "0x600021F")]
	[Address(RVA = "0x2F73F9C", Offset = "0x2F6FF9C", Length = "0x208")]
	public static Request GetIsViewerEntitled()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE1E78]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> value = new Dictionary<System.__Canon, System.__Canon>();
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			if (jsonSerializerSettings != null)
			{
				// not recovered: Unmanaged memory load: [3D2CB78]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D428]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CF4980]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return new Request(requestID);
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v76 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000220")]
	[Address(RVA = "0x2F741A4", Offset = "0x2F701A4", Length = "0x4")]
	public static Request IsUserEntitledToApplication()
	{
		return GetIsViewerEntitled();
	}
}
