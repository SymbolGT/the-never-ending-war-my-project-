using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000D4")]
public static class RateAndReview
{
	[Token(Token = "0x6000300")]
	[Address(RVA = "0x2F87D5C", Offset = "0x2F83D5C", Length = "0x218")]
	public static Request<ApplicationCanViewerRateAndReview> CanLaunchRateAndReview()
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
				// not recovered: Unmanaged memory load: [3D2FED0]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2B8C8]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE7B0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<ApplicationCanViewerRateAndReview>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<ApplicationCanViewerRateAndReview>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0x2F87F74", Offset = "0x2F83F74", Length = "0x204")]
	public static Request RateAndReviewLauncher()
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
				// not recovered: Unmanaged memory load: [3D2FED0]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2FED8]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CF4980]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request)new object();
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v76 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}
}
