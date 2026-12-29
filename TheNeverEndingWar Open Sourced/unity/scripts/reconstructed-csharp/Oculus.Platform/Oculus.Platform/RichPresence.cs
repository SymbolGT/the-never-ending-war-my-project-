using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000D6")]
public static class RichPresence
{
	[Token(Token = "0x6000308")]
	[Address(RVA = "0x2F88290", Offset = "0x2F84290", Length = "0x204")]
	public static Request Clear()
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
				// not recovered: Unmanaged memory load: [3D2D6A8]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2BB80]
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

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x2F88494", Offset = "0x2F84494", Length = "0x218")]
	public static Request<DestinationList> GetDestinations()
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
				// not recovered: Unmanaged memory load: [3D2D6A8]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D3D8]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE830]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<DestinationList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<DestinationList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x2F886AC", Offset = "0x2F846AC", Length = "0x2F8")]
	public static Request Set(RichPresenceOptions richPresenceOptions)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
			if (richPresenceOptions != null && dictionary2 != null)
			{
				// not recovered: Unmanaged memory load: [3D2C540]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2C3E0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2E010]
				object key3 = 0;
				dictionary2.Add((System.__Canon)key, (System.__Canon)(object)richPresenceOptions.ApiName);
				dictionary2.Add((System.__Canon)key2, (System.__Canon)(object)richPresenceOptions.DeeplinkMessageOverride);
				// not recovered: Unmanaged memory load: [3CDA688]
				object obj6 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary2.Add((System.__Canon)key3, value);
				if (dictionary != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6B0]
					object key4 = 0;
					// not recovered: Unmanaged memory load: [3CE1E78]
					object obj7 = 0;
					dictionary.Add((System.__Canon)key4, (System.__Canon)(object)dictionary2);
					JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
					if (jsonSerializerSettings != null)
					{
						// not recovered: Unmanaged memory load: [3D2D6A8]
						object module = 0;
						// not recovered: Unmanaged memory load: [3CE7050]
						object requestName = 0;
						// not recovered: Unmanaged memory load: [3CF4980]
						object obj8 = 0;
						jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
						string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
						ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
						return (Request)new object();
					}
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x2F889A4", Offset = "0x2F849A4", Length = "0x248")]
	public static Request SetDestination(string apiName)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2AF60]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)apiName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30688]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x2F88BEC", Offset = "0x2F84BEC", Length = "0x264")]
	public static Request SetIsJoinable(bool isJoinable)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CDA688]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E010]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30690]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x2F88E50", Offset = "0x2F84E50", Length = "0x248")]
	public static Request SetLobbySession(string id)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2DB90]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)id);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306A0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x2F89098", Offset = "0x2F85098", Length = "0x248")]
	public static Request SetMatchSession(string id)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2DB90]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)id);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306A8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x2F892E0", Offset = "0x2F852E0", Length = "0x220")]
	public static Request<DestinationList> GetNextDestinationListPage(DestinationList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F8F4
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3D0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE830]
					object obj7 = 0;
					return (Request<DestinationList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C38]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<DestinationList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x2F89500", Offset = "0x2F85500", Length = "0x220")]
	public static Request<DestinationList> GetPreviousDestinationListPage(DestinationList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F924
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3D0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE830]
					object obj7 = 0;
					return (Request<DestinationList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CD8]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<DestinationList>)(object)new NullReferenceException();
	}
}
