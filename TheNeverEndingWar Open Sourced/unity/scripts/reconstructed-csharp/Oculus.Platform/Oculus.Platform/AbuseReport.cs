using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x200007D")]
public static class AbuseReport
{
	[Token(Token = "0x6000184")]
	[Address(RVA = "0x2F69064", Offset = "0x2F65064", Length = "0x28C")]
	public static Request<LaunchReportFlowResult> LaunchAdvancedReportFlow(string contentId, AdvancedAbuseReportOptions abuseReportOptions = null)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BE20]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2AC98]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)contentId);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)abuseReportOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2AC90]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E500]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE878]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LaunchReportFlowResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LaunchReportFlowResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x2F692F0", Offset = "0x2F652F0", Length = "0x274")]
	public static Request ReportRequestHandled(ReportRequestResponse response)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CF4978]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D300F8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2AC90]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30068]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x2F69564", Offset = "0x2F65564", Length = "0x1D0")]
	public static void SetReportButtonPressedNotificationCallback(Message<string>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2AC90]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D30060]
			object requestName = 0;
			object value = new object();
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
