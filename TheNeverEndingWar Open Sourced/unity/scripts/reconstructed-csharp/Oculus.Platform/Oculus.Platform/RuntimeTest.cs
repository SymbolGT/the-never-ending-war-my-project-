using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000D7")]
public static class RuntimeTest
{
	[Token(Token = "0x6000311")]
	[Address(RVA = "0x2F89720", Offset = "0x2F85720", Length = "0x218")]
	public static Request<string> GetMakeRequestResponse()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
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
				// not recovered: Unmanaged memory load: [3D30320]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D488]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE950]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<string>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x2F89938", Offset = "0x2F85938", Length = "0x218")]
	public static Request<string> MakeRequestThrowsError()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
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
				// not recovered: Unmanaged memory load: [3D30320]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2EA30]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE950]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<string>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000313")]
	[Address(RVA = "0x2F89B50", Offset = "0x2F85B50", Length = "0x1CC")]
	public static void SetGetMakeSessionResponseNotificationCallback(Message<string>.Callback callback)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CF02F0]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3D30320]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2D490]
			object requestName = 0;
			var value = new { };
			// not recovered: Unmanaged memory load: [3D04938]
			object obj5 = 0;
			string requestData = JsonConvert.SerializeObject(value);
			ulong num = PlatformClient.MakeSession((string)module, (string)requestName, 1, requestData, 0);
			// not recovered: Method not found @1E3E3CC
		}
		else
		{
			// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
			Debug.LogError(0);
		}
	}
}
