using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000C0")]
public static class Livestreaming
{
	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x2F7F078", Offset = "0x2F7B078", Length = "0x260")]
	public static Request<LivestreamingApplicationStatus> IsAllowedForApplication(string packageName)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2F880]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)packageName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E820]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E008]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8A0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LivestreamingApplicationStatus>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LivestreamingApplicationStatus>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x2F7F2D8", Offset = "0x2F7B2D8", Length = "0x21C")]
	public static Request<LivestreamingStartResult> StartPartyStream()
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
				// not recovered: Unmanaged memory load: [3D2E820]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D30B70]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE8A8]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<LivestreamingStartResult>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<LivestreamingStartResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x2F7F4F4", Offset = "0x2F7B4F4", Length = "0x2E4")]
	public static Request<LivestreamingStartResult> StartStream(LivestreamingAudience audience, LivestreamingMicrophoneStatus micStatus)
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
			// not recovered: Unmanaged memory load: [3CF3720]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2B230]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CF3728]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D2ED00]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				// not recovered: Method not found @1833988
				Enum value2 = default;
				string description2 = value2.GetDescription();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)description2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E820]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30B78]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8A8]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LivestreamingStartResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LivestreamingStartResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x2F7F7D8", Offset = "0x2F7B7D8", Length = "0x208")]
	public static Request StopPartyStream()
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
				// not recovered: Unmanaged memory load: [3D2E820]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D30C68]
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

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x2F7F9E0", Offset = "0x2F7B9E0", Length = "0x21C")]
	public static Request<LivestreamingVideoStats> StopStream()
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
				// not recovered: Unmanaged memory load: [3D2E820]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D30C70]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE8B0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<LivestreamingVideoStats>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<LivestreamingVideoStats>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x2F7FBFC", Offset = "0x2F7BBFC", Length = "0x274")]
	public static Request UpdateMicStatus(LivestreamingMicrophoneStatus micStatus)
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
			// not recovered: Unmanaged memory load: [3CF3728]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2ED00]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E820]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31A48]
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

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x2F7FE70", Offset = "0x2F7BE70", Length = "0x1D0")]
	public static void SetStatusChangeNotificationCallback(Message<LivestreamingStatus>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2E820]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D30C08]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04918]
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
