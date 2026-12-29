using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000C8")]
public static class NetSync
{
	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x2F80330", Offset = "0x2F7C330", Length = "0x260")]
	public static Request<NetSyncConnection> Connect(NetSyncOptions connectOptions)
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
				// not recovered: Unmanaged memory load: [3D2BD90]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)connectOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2BD88]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8C8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncConnection>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncConnection>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x2F80590", Offset = "0x2F7C590", Length = "0x280")]
	public static Request<NetSyncConnection> Disconnect(long connectionId)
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
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C650]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8C8]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncConnection>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncConnection>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x2F80810", Offset = "0x2F7C810", Length = "0x280")]
	public static Request<NetSyncSessionList> GetSessions(long connectionId)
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
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D520]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8D0]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncSessionList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncSessionList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x2F80A90", Offset = "0x2F7CA90", Length = "0x280")]
	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuation(long connectionId)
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
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D5A0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8E0]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncVoipAttenuationValueList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncVoipAttenuationValueList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x2F80D10", Offset = "0x2F7CD10", Length = "0x21C")]
	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuationDefault()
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
				// not recovered: Unmanaged memory load: [3D2F150]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D5A8]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE8E0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<NetSyncVoipAttenuationValueList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<NetSyncVoipAttenuationValueList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x2F80F2C", Offset = "0x2F7CF2C", Length = "0x2C4")]
	public static Request SetVoipAttenuation(long connectionId, float[] distances, float[] decibels)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2C690]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2C3B0]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)distances);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)decibels);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306C8]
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
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x2F811F0", Offset = "0x2F7D1F0", Length = "0x2F8")]
	public static Request SetVoipAttenuationModel(long connectionId, string name, float[] distances, float[] decibels)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2EFE8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2C690]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2C3B0]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)name);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)distances);
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)decibels);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306D0]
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
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x2F814E8", Offset = "0x2F7D4E8", Length = "0x314")]
	public static Request SetVoipChannelCfg(long connectionId, string channelName, string attnmodel, bool disableSpatialization)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2BA08]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2B1E8]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2C640]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)channelName);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)attnmodel);
				// not recovered: Unmanaged memory load: [3CDA688]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key4, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306D8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x2F817FC", Offset = "0x2F7D7FC", Length = "0x290")]
	public static Request SetVoipGroup(long connectionId, string groupId)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2D6A0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)groupId);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306E0]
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
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x2F81A8C", Offset = "0x2F7DA8C", Length = "0x290")]
	public static Request SetVoipListentoChannels(long connectionId, string[] listentoChannels)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2E818]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)listentoChannels);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306E8]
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
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x2F81D1C", Offset = "0x2F7DD1C", Length = "0x2C0")]
	public static Request SetVoipMicSource(long connectionId, NetSyncVoipMicSource micSource)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CF3DF0]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D2ECF8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				// not recovered: Method not found @1833988
				Enum value2 = default;
				string description = value2.GetDescription();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306F0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x2F81FDC", Offset = "0x2F7DFDC", Length = "0x300")]
	public static Request<NetSyncSetSessionPropertyResult> SetVoipSessionMuted(long connectionId, ulong sessionId, bool muted)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2EFD8]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				// not recovered: Unmanaged memory load: [3CDA688]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value3 = default;
				dictionary.Add((System.__Canon)key3, value3);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306F8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8D8]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncSetSessionPropertyResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncSetSessionPropertyResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x2F822DC", Offset = "0x2F7E2DC", Length = "0x290")]
	public static Request SetVoipSpeaktoChannels(long connectionId, string[] speaktoChannels)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D30A30]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)speaktoChannels);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30700]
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
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x2F8256C", Offset = "0x2F7E56C", Length = "0x30C")]
	public static Request<NetSyncSetSessionPropertyResult> SetVoipStreamMode(long connectionId, ulong sessionId, NetSyncVoipStreamMode streamMode)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CF3DF8]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D30CB0]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				// not recovered: Method not found @1833988
				Enum value3 = default;
				string description = value3.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30708]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8D8]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<NetSyncSetSessionPropertyResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<NetSyncSetSessionPropertyResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x2F82878", Offset = "0x2F7E878", Length = "0x1D0")]
	public static void SetConnectionStatusChangedNotificationCallback(Message<NetSyncConnection>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2F150]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2BDB0]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04920]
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

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x2F82A48", Offset = "0x2F7EA48", Length = "0x1D0")]
	public static void SetSessionsChangedNotificationCallback(Message<NetSyncSessionsChangedNotification>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2F150]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D30668]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04928]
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

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x2F82C18", Offset = "0x2F7EC18", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicFloatPcm(long connectionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D350]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x2F82F08", Offset = "0x2F7EF08", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInt16Pcm(long connectionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D358]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x2F831F8", Offset = "0x2F7F1F8", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInterleavedFloatPcm(long connectionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D360]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x2F834E8", Offset = "0x2F7F4E8", Length = "0x2F0")]
	public static Request<UIntPtr> GetAmbisonicInterleavedInt16Pcm(long connectionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D368]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x2F837D8", Offset = "0x2F7F7D8", Length = "0x2E4")]
	public static Request<bool> GetListenerPosition(long connectionId, ulong sessionId, NetSyncVector3 position)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2FBE8]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)position);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D460]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE808]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<bool>(requestID);
				}
			}
			return (Request<bool>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x2F83ABC", Offset = "0x2F7FABC", Length = "0x330")]
	public static Request<UIntPtr> GetMonostreamFloatPcm(long connectionId, ulong sessionId, float[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value3 = default;
				dictionary.Add((System.__Canon)key4, value3);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4A0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x2F83DEC", Offset = "0x2F7FDEC", Length = "0x330")]
	public static Request<UIntPtr> GetMonostreamInt16Pcm(long connectionId, ulong sessionId, short[] outputBuffer, UIntPtr outputBufferNumElements)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v82 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2F828]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2F830]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)outputBuffer);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value3 = default;
				dictionary.Add((System.__Canon)key4, value3);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4A8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C7")]
	[Address(RVA = "0x2F8411C", Offset = "0x2F8011C", Length = "0x21C")]
	public static Request<UIntPtr> GetPcmBufferMaxSamples()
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
				// not recovered: Unmanaged memory load: [3D2F150]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D4D0]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE970]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return new Request<UIntPtr>(requestID);
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C8")]
	[Address(RVA = "0x2F84338", Offset = "0x2F80338", Length = "0x2E4")]
	public static Request<bool> GetVoipAmplitude(long connectionId, ulong sessionId, NetSyncVector3 amplitude)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D30660]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2AE58]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				ulong num = default;
				string value2 = num.ToString();
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)amplitude);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D598]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE808]
					object obj7 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<bool>(requestID);
				}
			}
			return (Request<bool>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002C9")]
	[Address(RVA = "0x2F8461C", Offset = "0x2F8061C", Length = "0x290")]
	public static Request SetListenerPosition(long connectionId, NetSyncVector3 position)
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
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2BDA8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2FBE8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)position);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30698]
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
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002CA")]
	[Address(RVA = "0x2F848AC", Offset = "0x2F808AC", Length = "0x224")]
	public static Request<NetSyncSessionList> GetNextNetSyncSessionListPage(NetSyncSessionList list)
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
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4B0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE8D0]
					object obj7 = 0;
					return (Request<NetSyncSessionList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C60]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<NetSyncSessionList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002CB")]
	[Address(RVA = "0x2F84AD0", Offset = "0x2F80AD0", Length = "0x224")]
	public static Request<NetSyncVoipAttenuationValueList> GetNextNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list)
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
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4B8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE8E0]
					object obj7 = 0;
					return (Request<NetSyncVoipAttenuationValueList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C68]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<NetSyncVoipAttenuationValueList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002CC")]
	[Address(RVA = "0x2F84CF4", Offset = "0x2F80CF4", Length = "0x224")]
	public static Request<NetSyncSessionList> GetPreviousNetSyncSessionListPage(NetSyncSessionList list)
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
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4B0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE8D0]
					object obj7 = 0;
					return (Request<NetSyncSessionList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D00]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<NetSyncSessionList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002CD")]
	[Address(RVA = "0x2F84F18", Offset = "0x2F80F18", Length = "0x224")]
	public static Request<NetSyncVoipAttenuationValueList> GetPreviousNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list)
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
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2F150]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4B8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE8E0]
					object obj7 = 0;
					return (Request<NetSyncVoipAttenuationValueList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D08]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<NetSyncVoipAttenuationValueList>)(object)new NullReferenceException();
	}
}
