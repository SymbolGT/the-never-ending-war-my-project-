using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000E3")]
public static class Users
{
	[Token(Token = "0x6000325")]
	[Address(RVA = "0x2F8AC30", Offset = "0x2F86C30", Length = "0x270")]
	public static Request<User> Get(ulong userID)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D31B70]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3CD4FB0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE978]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<User>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<User>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x2F8AEA0", Offset = "0x2F86EA0", Length = "0x218")]
	public static Request<string> GetAccessToken()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D318]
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

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x2F8B0B8", Offset = "0x2F870B8", Length = "0x218")]
	public static Request<BlockedUserList> GetBlockedUsers()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D398]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE800]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<BlockedUserList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<BlockedUserList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x2F8B2D0", Offset = "0x2F872D0", Length = "0x25C")]
	public static Request<LinkedAccountList> GetLinkedAccounts(UserOptions userOptions)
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
				// not recovered: Unmanaged memory load: [3D31B80]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)userOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D450]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE898]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LinkedAccountList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LinkedAccountList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000329")]
	[Address(RVA = "0x2F8B52C", Offset = "0x2F8752C", Length = "0x218")]
	public static Request<User> GetLoggedInUser()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D470]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE978]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<User>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<User>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x2F8B744", Offset = "0x2F87744", Length = "0x218")]
	public static Request<UserList> GetLoggedInUserFriends()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D478]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE990]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<UserList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<UserList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032B")]
	[Address(RVA = "0x2F8B95C", Offset = "0x2F8795C", Length = "0x218")]
	public static Request<User> GetLoggedInUserManagedInfo()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D480]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE978]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<User>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<User>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032C")]
	[Address(RVA = "0x2F8BB74", Offset = "0x2F87B74", Length = "0x270")]
	public static Request<OrgScopedID> GetOrgScopedID(ulong userID)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D31B70]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4C0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE8E8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<OrgScopedID>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<OrgScopedID>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032D")]
	[Address(RVA = "0x2F8BDE4", Offset = "0x2F87DE4", Length = "0x218")]
	public static Request<SdkAccountList> GetSdkAccounts()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D510]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE930]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<SdkAccountList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<SdkAccountList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032E")]
	[Address(RVA = "0x2F8BFFC", Offset = "0x2F87FFC", Length = "0x218")]
	public static Request<UserCapabilityList> GetUserCapabilities()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D560]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE988]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<UserCapabilityList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<UserCapabilityList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600032F")]
	[Address(RVA = "0x2F8C214", Offset = "0x2F88214", Length = "0x218")]
	public static Request<UserProof> GetUserProof()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D578]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE998]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<UserProof>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<UserProof>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000330")]
	[Address(RVA = "0x2F8C42C", Offset = "0x2F8842C", Length = "0x270")]
	public static Request<LaunchBlockFlowResult> LaunchBlockFlow(ulong userID)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D31B70]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E510]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE860]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LaunchBlockFlowResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LaunchBlockFlowResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x2F8C69C", Offset = "0x2F8869C", Length = "0x270")]
	public static Request<LaunchFriendRequestFlowResult> LaunchFriendRequestFlow(ulong userID)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D31B70]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E528]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE870]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LaunchFriendRequestFlowResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LaunchFriendRequestFlowResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x2F8C90C", Offset = "0x2F8890C", Length = "0x270")]
	public static Request<LaunchUnblockFlowResult> LaunchUnblockFlow(ulong userID)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D31B70]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E560]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE880]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LaunchUnblockFlowResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LaunchUnblockFlowResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x2F8CB7C", Offset = "0x2F88B7C", Length = "0x25C")]
	public static Request<AndroidJavaObject> SendAuthUrl(string authUrl)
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
				// not recovered: Unmanaged memory load: [3D2B240]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)authUrl);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D305A8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE798]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AndroidJavaObject>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AndroidJavaObject>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x2F8CDD8", Offset = "0x2F88DD8", Length = "0x218")]
	public static Request<string> NewTestUser()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2F1C8]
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

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x2F8CFF0", Offset = "0x2F88FF0", Length = "0x218")]
	public static Request<string> NewTestUserFriends()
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
				// not recovered: Unmanaged memory load: [3D31B88]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2F1D0]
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

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x2F8D208", Offset = "0x2F89208", Length = "0x220")]
	public static Request<BlockedUserList> GetNextBlockedUserListPage(BlockedUserList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D390]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE800]
					object obj7 = 0;
					return (Request<BlockedUserList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C28]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<BlockedUserList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x2F8D428", Offset = "0x2F89428", Length = "0x220")]
	public static Request<LinkedAccountList> GetNextLinkedAccountListPage(LinkedAccountList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D448]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE898]
					object obj7 = 0;
					return (Request<LinkedAccountList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C58]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LinkedAccountList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x2F8D648", Offset = "0x2F89648", Length = "0x220")]
	public static Request<SdkAccountList> GetNextSdkAccountListPage(SdkAccountList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D508]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE930]
					object obj7 = 0;
					return (Request<SdkAccountList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C80]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<SdkAccountList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x2F8D868", Offset = "0x2F89868", Length = "0x220")]
	public static Request<UserList> GetNextUserListPage(UserList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D570]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE990]
					object obj7 = 0;
					return (Request<UserList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C98]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<UserList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x2F8DA88", Offset = "0x2F89A88", Length = "0x220")]
	public static Request<UserCapabilityList> GetNextUserCapabilityListPage(UserCapabilityList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D568]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE988]
					object obj7 = 0;
					return (Request<UserCapabilityList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C90]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<UserCapabilityList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x2F8DCA8", Offset = "0x2F89CA8", Length = "0x220")]
	public static Request<BlockedUserList> GetPreviousBlockedUserListPage(BlockedUserList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D390]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE800]
					object obj7 = 0;
					return (Request<BlockedUserList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CC8]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<BlockedUserList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x2F8DEC8", Offset = "0x2F89EC8", Length = "0x220")]
	public static Request<LinkedAccountList> GetPreviousLinkedAccountListPage(LinkedAccountList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D448]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE898]
					object obj7 = 0;
					return (Request<LinkedAccountList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CF8]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LinkedAccountList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x2F8E0E8", Offset = "0x2F8A0E8", Length = "0x220")]
	public static Request<SdkAccountList> GetPreviousSdkAccountListPage(SdkAccountList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D508]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE930]
					object obj7 = 0;
					return (Request<SdkAccountList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D20]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<SdkAccountList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x2F8E308", Offset = "0x2F8A308", Length = "0x220")]
	public static Request<UserList> GetPreviousUserListPage(UserList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D570]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE990]
					object obj7 = 0;
					return (Request<UserList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D38]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<UserList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x2F8E528", Offset = "0x2F8A528", Length = "0x220")]
	public static Request<UserCapabilityList> GetPreviousUserCapabilityListPage(UserCapabilityList list)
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
					// not recovered: Unmanaged memory load: [3D31B88]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D568]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE988]
					object obj7 = 0;
					return (Request<UserCapabilityList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v124 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D30]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<UserCapabilityList>)(object)new NullReferenceException();
	}

	[Obsolete("Deprecated: This function is no longer supported")]
	[Token(Token = "0x6000340")]
	[Address(RVA = "0x2F8E748", Offset = "0x2F8A748", Length = "0x40")]
	public static string GetLoggedInUserLocale()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		return (string)0;
	}
}
