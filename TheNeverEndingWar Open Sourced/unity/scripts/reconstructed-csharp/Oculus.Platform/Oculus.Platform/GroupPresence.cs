using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000A5")]
public static class GroupPresence
{
	[Token(Token = "0x6000223")]
	[Address(RVA = "0x2F74668", Offset = "0x2F70668", Length = "0x208")]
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
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return new Request(requestID);
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v76 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000224")]
	[Address(RVA = "0x2F74870", Offset = "0x2F70870", Length = "0x260")]
	public static Request<UserList> GetInvitableUsers(InviteOptions options)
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
				// not recovered: Unmanaged memory load: [3D2F790]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)options);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D418]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE990]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<UserList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<UserList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000225")]
	[Address(RVA = "0x2F74AD0", Offset = "0x2F70AD0", Length = "0x21C")]
	public static Request<ApplicationInviteList> GetSentInvites()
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
				// not recovered: Unmanaged memory load: [3D2D518]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE7B8]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<ApplicationInviteList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<ApplicationInviteList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000226")]
	[Address(RVA = "0x2F74CEC", Offset = "0x2F70CEC", Length = "0x260")]
	public static Request<InvitePanelResultInfo> LaunchInvitePanel(InviteOptions options)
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
				// not recovered: Unmanaged memory load: [3D2F790]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)options);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E538]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE858]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<InvitePanelResultInfo>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<InvitePanelResultInfo>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000227")]
	[Address(RVA = "0x2F74F4C", Offset = "0x2F70F4C", Length = "0x24C")]
	public static Request LaunchMultiplayerErrorDialog(MultiplayerErrorOptions options)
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
				// not recovered: Unmanaged memory load: [3D2F790]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)options);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E540]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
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

	[Token(Token = "0x6000228")]
	[Address(RVA = "0x2F75198", Offset = "0x2F71198", Length = "0x2C0")]
	public static Request<RejoinDialogResult> LaunchRejoinDialog(string lobby_session_id, string match_session_id, string destination_api_name)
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
				// not recovered: Unmanaged memory load: [3D2E840]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2EAE8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2C540]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)lobby_session_id);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)match_session_id);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)destination_api_name);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E550]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE928]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<RejoinDialogResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<RejoinDialogResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000229")]
	[Address(RVA = "0x2F75458", Offset = "0x2F71458", Length = "0x24C")]
	public static Request LaunchRosterPanel(RosterOptions options)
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
				// not recovered: Unmanaged memory load: [3D2F790]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)options);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E558]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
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

	[Token(Token = "0x600022A")]
	[Address(RVA = "0x2F756A4", Offset = "0x2F716A4", Length = "0x320")]
	public static Request<SendInvitesResult> SendInvites(ulong[] userIds)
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
			// not recovered: Unmanaged memory load: [3CF7E28]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3D31B78]
			object key = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v123 @ X0_v16+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v125 @ X8_v12+8]
			Converter<ulong, System.__Canon> converter = (Converter<ulong, System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v125 @ X8_v12+8]
			bool flag = (nint)0 == 0;
			object obj8 = !flag;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [3CEB1D0]
				object obj9 = 0;
				object obj10 = default;
				Converter<ulong, System.__Canon> converter2 = new Converter<ulong, System.__Canon>(obj7, (IntPtr)obj10);
				// not recovered: Unmanaged memory load: [3D13E68]
				obj10 = 0;
				object obj11 = obj5;
				// not recovered: Unmanaged memory load: [v233 @ X8_v22+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v233 @ X8_v22+98]
				object obj13 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				converter = converter2;
			}
			System.__Canon[] value = Array.ConvertAll(userIds, converter);
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj14 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D305C0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE940]
					object obj15 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<SendInvitesResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<SendInvitesResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600022B")]
	[Address(RVA = "0x2F759C4", Offset = "0x2F719C4", Length = "0x24C")]
	public static Request Set(GroupPresenceOptions groupPresenceOptions)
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
				// not recovered: Unmanaged memory load: [3D2D6B0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)groupPresenceOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3CE7050]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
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

	[Token(Token = "0x600022C")]
	[Address(RVA = "0x2F75C10", Offset = "0x2F71C10", Length = "0x24C")]
	public static Request SetDeeplinkMessageOverride(string deeplinkMessage)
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
				// not recovered: Unmanaged memory load: [3D2C3D8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)deeplinkMessage);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30680]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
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

	[Token(Token = "0x600022D")]
	[Address(RVA = "0x2F75E5C", Offset = "0x2F71E5C", Length = "0x24C")]
	public static Request SetDestination(string api_name)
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
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)api_name);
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

	[Token(Token = "0x600022E")]
	[Address(RVA = "0x2F760A8", Offset = "0x2F720A8", Length = "0x268")]
	public static Request SetIsJoinable(bool is_joinable)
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

	[Token(Token = "0x600022F")]
	[Address(RVA = "0x2F76310", Offset = "0x2F72310", Length = "0x24C")]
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

	[Token(Token = "0x6000230")]
	[Address(RVA = "0x2F7655C", Offset = "0x2F7255C", Length = "0x24C")]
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

	[Token(Token = "0x6000231")]
	[Address(RVA = "0x2F767A8", Offset = "0x2F727A8", Length = "0x1D0")]
	public static void SetInvitationsSentNotificationCallback(Message<LaunchInvitePanelFlowResult>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2D6A8]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2DF58]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04910]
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

	[Token(Token = "0x6000232")]
	[Address(RVA = "0x2F76978", Offset = "0x2F72978", Length = "0x1D0")]
	public static void SetJoinIntentReceivedNotificationCallback(Message<GroupPresenceJoinIntent>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2D6A8]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2E2C0]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D048F8]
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

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x2F76B48", Offset = "0x2F72B48", Length = "0x1D0")]
	public static void SetLeaveIntentReceivedNotificationCallback(Message<GroupPresenceLeaveIntent>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2D6A8]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2E5F0]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04900]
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

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x2F76D18", Offset = "0x2F72D18", Length = "0x21C")]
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

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x2F76F34", Offset = "0x2F72F34", Length = "0x224")]
	public static Request<ApplicationInviteList> GetNextApplicationInviteListPage(ApplicationInviteList list)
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
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D370]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7B8]
					object obj7 = 0;
					return (Request<ApplicationInviteList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C10]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ApplicationInviteList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000236")]
	[Address(RVA = "0x2F77158", Offset = "0x2F73158", Length = "0x224")]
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
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3D0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE830]
					object obj7 = 0;
					return (Request<DestinationList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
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

	[Token(Token = "0x6000237")]
	[Address(RVA = "0x2F7737C", Offset = "0x2F7337C", Length = "0x224")]
	public static Request<ApplicationInviteList> GetPreviousApplicationInviteListPage(ApplicationInviteList list)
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
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D370]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7B8]
					object obj7 = 0;
					return (Request<ApplicationInviteList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CB0]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ApplicationInviteList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000238")]
	[Address(RVA = "0x2F775A0", Offset = "0x2F735A0", Length = "0x224")]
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
					// not recovered: Unmanaged memory load: [3D2D6A8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3D0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE830]
					object obj7 = 0;
					return (Request<DestinationList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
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
