using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000091")]
public static class ApplicationLifecycle
{
	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x2F6D020", Offset = "0x2F69020", Length = "0x1D0")]
	public static void SetLaunchIntentChangedNotificationCallback(Message<string>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2AFB8]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2E530]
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

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x2F6D1F0", Offset = "0x2F691F0", Length = "0x21C")]
	public static Request<LaunchDetails> GetLaunchDetailsRequest()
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
				// not recovered: Unmanaged memory load: [3D2AFB8]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D430]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE868]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<LaunchDetails>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<LaunchDetails>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x2F6D40C", Offset = "0x2F6940C", Length = "0x2A8")]
	public static Request LogDeeplinkResultRequest(string trackingId, LaunchResult result)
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
				// not recovered: Unmanaged memory load: [3D31468]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CF3500]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CE7980]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)trackingId);
				// not recovered: Method not found @1833988
				Enum value = default;
				string description = value.GetDescription();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2AFB8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E880]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj8 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x2F6D6B4", Offset = "0x2F696B4", Length = "0xA0")]
	public static LaunchDetails GetLaunchDetails()
	{
		// not recovered: Unmanaged memory load: [3D1BAA8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D1BAA0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3D04E30]
		object obj2 = 0;
		Debug.LogWarning(message);
		Request<LaunchDetails> launchDetailsRequest = GetLaunchDetailsRequest();
		// not recovered: Method not found @1E3FC1C
		LaunchDetails result = default;
		return result;
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x2F6D754", Offset = "0x2F69754", Length = "0xA4")]
	public static void LogDeeplinkResult(string trackingId, LaunchResult result)
	{
		// not recovered: Unmanaged memory load: [3D1BAB8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D1BAB0]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = LogDeeplinkResultRequest(trackingId, result);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}
}
