using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000EA")]
public static class Voip
{
	[Token(Token = "0x6000346")]
	[Address(RVA = "0x2F8E81C", Offset = "0x2F8A81C", Length = "0x218")]
	public static Request<MicrophoneAvailabilityState> GetMicrophoneAvailability()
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
				// not recovered: Unmanaged memory load: [3D31E00]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D498]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE8C0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<MicrophoneAvailabilityState>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<MicrophoneAvailabilityState>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x2F8EA34", Offset = "0x2F8AA34", Length = "0x1CC")]
	public static void SetMicrophoneAvailabilityStateUpdateNotificationCallback(Message<string>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D31E00]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2ED10]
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

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x2F8EC00", Offset = "0x2F8AC00", Length = "0x1CC")]
	public static void SetSystemVoipStateNotificationCallback(Message<SystemVoipState>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D31E00]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D31000]
			object requestName = 0;
			var value = new { };
			// not recovered: Unmanaged memory load: [3D04940]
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

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x2F8EDCC", Offset = "0x2F8ADCC", Length = "0x254")]
	public static Request AcceptRequest(ulong userId)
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
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2ACA8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num2 = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x2F8F020", Offset = "0x2F8B020", Length = "0x270")]
	public static Request<VoipDtxState> GetIsConnectionUsingDtxRequest(ulong peerId)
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
				// not recovered: Unmanaged memory load: [3D2FA78]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D420]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE9A8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<VoipDtxState>)(object)new Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(requestID);
				}
			}
			return (Request<VoipDtxState>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x2F8F290", Offset = "0x2F8B290", Length = "0x270")]
	public static Request<VoipBitrate> GetLocalBitrateRequest(ulong peerId)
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
				// not recovered: Unmanaged memory load: [3D2FA78]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D468]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE9A0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<VoipBitrate>)(object)new Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(requestID);
				}
			}
			return (Request<VoipBitrate>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x2F8F500", Offset = "0x2F8B500", Length = "0x218")]
	public static Request<UIntPtr> GetOutputBufferMaxSize()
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
				// not recovered: Unmanaged memory load: [3D31E00]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D4C8]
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

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x2F8F718", Offset = "0x2F8B718", Length = "0x270")]
	public static Request<UIntPtr> GetPcmSize(ulong senderId)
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
				// not recovered: Unmanaged memory load: [3D305D8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4D8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE970]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<UIntPtr>(requestID);
				}
			}
			return (Request<UIntPtr>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x2F8F988", Offset = "0x2F8B988", Length = "0x270")]
	public static Request<VoipBitrate> GetRemoteBitrateRequest(ulong peerId)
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
				// not recovered: Unmanaged memory load: [3D2FA78]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D500]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE9A0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<VoipBitrate>)(object)new Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(requestID);
				}
			}
			return (Request<VoipBitrate>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x2F8FBF8", Offset = "0x2F8BBF8", Length = "0x270")]
	public static Request<uint> GetSyncTimestamp(ulong userId)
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
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D528]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE968]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<uint>(requestID);
				}
			}
			return (Request<uint>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x2F8FE68", Offset = "0x2F8BE68", Length = "0x2B8")]
	public static Request<long> GetSyncTimestampDifference(uint lhs, uint rhs)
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
			// not recovered: Unmanaged memory load: [3CDC968]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E710]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30170]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key2, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D530]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE850]
					object obj8 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<long>(requestID);
				}
			}
			return (Request<long>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x2F90120", Offset = "0x2F8C120", Length = "0x218")]
	public static Request<VoipMuteState> GetSystemVoipMicrophoneMutedRequest()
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
				// not recovered: Unmanaged memory load: [3D31E00]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D538]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE9B0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<VoipMuteState>)(object)new Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(requestID);
			}
			return (Request<VoipMuteState>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x2F90338", Offset = "0x2F8C338", Length = "0x218")]
	public static Request<SystemVoipStatus> GetSystemVoipStatusRequest()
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
				// not recovered: Unmanaged memory load: [3D31E00]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D540]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE958]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<SystemVoipStatus>)(object)new Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(requestID);
			}
			return (Request<SystemVoipStatus>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x2F90550", Offset = "0x2F8C550", Length = "0x274")]
	public static Request SetMicrophoneMutedRequest(VoipMuteState state)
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
			// not recovered: Unmanaged memory load: [3CF60E8]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3CE6110]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306B0]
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

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x2F907C4", Offset = "0x2F8C7C4", Length = "0x248")]
	public static Request SetNewConnectionOptionsRequest(VoipOptions voipOptions)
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
				// not recovered: Unmanaged memory load: [3D31E08]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)voipOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306B8]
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

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x2F90A0C", Offset = "0x2F8CA0C", Length = "0x274")]
	public static Request SetOutputSampleRate(VoipSampleRate rate)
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
			// not recovered: Unmanaged memory load: [3CF60F0]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2FEC8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D306C0]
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

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x2F90C80", Offset = "0x2F8CC80", Length = "0x254")]
	public static Request StartRequest(ulong userId)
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
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30B10]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num2 = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x2F90ED4", Offset = "0x2F8CED4", Length = "0x254")]
	public static Request StopRequest(ulong userId)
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
					// not recovered: Unmanaged memory load: [3D31E00]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30C58]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong num2 = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request)new object();
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x2F91128", Offset = "0x2F8D128", Length = "0x90")]
	public static void Start(ulong userID)
	{
		// not recovered: Unmanaged memory load: [3D29A18]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D29A10]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = StartRequest(userID);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x2F913D0", Offset = "0x2F8D3D0", Length = "0x90")]
	public static void Accept(ulong userID)
	{
		// not recovered: Unmanaged memory load: [3D299C0]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D299B8]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = AcceptRequest(userID);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x2F91460", Offset = "0x2F8D460", Length = "0x90")]
	public static void Stop(ulong userID)
	{
		// not recovered: Unmanaged memory load: [3D29A28]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D29A20]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = StopRequest(userID);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x2F914F0", Offset = "0x2F8D4F0", Length = "0x90")]
	public static void SetMicrophoneMuted(VoipMuteState state)
	{
		// not recovered: Unmanaged memory load: [3D299F8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D299F0]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = SetMicrophoneMutedRequest(state);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x2F91580", Offset = "0x2F8D580", Length = "0x90")]
	public static void SetNewConnectionOptions(VoipOptions voipOptions)
	{
		// not recovered: Unmanaged memory load: [3D29A08]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D29A00]
		object methodName = 0;
		Debug.LogWarning(message);
		Request request = SetNewConnectionOptionsRequest(voipOptions);
		ClientExtensionUtils.ExecuteAndWait(request, (string)methodName);
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x2F91610", Offset = "0x2F8D610", Length = "0xA0")]
	public static VoipMuteState GetSystemVoipMicrophoneMuted()
	{
		// not recovered: Unmanaged memory load: [3D299E0]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D20050]
		object methodName = 0;
		Debug.LogWarning(message);
		Request<VoipMuteState> systemVoipMicrophoneMutedRequest = GetSystemVoipMicrophoneMutedRequest();
		return (VoipMuteState)ClientExtensionUtils.ExecuteAndWait((Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)systemVoipMicrophoneMutedRequest, (string)methodName);
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x2F916B0", Offset = "0x2F8D6B0", Length = "0xA0")]
	public static SystemVoipStatus GetSystemVoipStatus()
	{
		// not recovered: Unmanaged memory load: [3D299E8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D20058]
		object methodName = 0;
		Debug.LogWarning(message);
		Request<SystemVoipStatus> systemVoipStatusRequest = GetSystemVoipStatusRequest();
		return (SystemVoipStatus)ClientExtensionUtils.ExecuteAndWait((Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)systemVoipStatusRequest, (string)methodName);
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x2F91750", Offset = "0x2F8D750", Length = "0xB0")]
	public static VoipDtxState GetIsConnectionUsingDtx(ulong peerID)
	{
		// not recovered: Unmanaged memory load: [3D299C8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D1FFC0]
		object methodName = 0;
		Debug.LogWarning(message);
		Request<VoipDtxState> isConnectionUsingDtxRequest = GetIsConnectionUsingDtxRequest(peerID);
		return (VoipDtxState)ClientExtensionUtils.ExecuteAndWait((Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)isConnectionUsingDtxRequest, (string)methodName);
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x2F91800", Offset = "0x2F8D800", Length = "0xB0")]
	public static VoipBitrate GetLocalBitrate(ulong peerID)
	{
		// not recovered: Unmanaged memory load: [3D299D0]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D1FFC8]
		object methodName = 0;
		Debug.LogWarning(message);
		Request<VoipBitrate> localBitrateRequest = GetLocalBitrateRequest(peerID);
		return (VoipBitrate)ClientExtensionUtils.ExecuteAndWait((Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)localBitrateRequest, (string)methodName);
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x2F918B0", Offset = "0x2F8D8B0", Length = "0xB0")]
	public static VoipBitrate GetRemoteBitrate(ulong peerID)
	{
		// not recovered: Unmanaged memory load: [3D299D8]
		object message = 0;
		// not recovered: Unmanaged memory load: [3D20018]
		object methodName = 0;
		Debug.LogWarning(message);
		Request<VoipBitrate> remoteBitrateRequest = GetRemoteBitrateRequest(peerID);
		return (VoipBitrate)ClientExtensionUtils.ExecuteAndWait((Request<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)remoteBitrateRequest, (string)methodName);
	}
}
