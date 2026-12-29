using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000BB")]
public static class Leaderboards
{
	[Token(Token = "0x600029A")]
	[Address(RVA = "0x2F7D1B0", Offset = "0x2F791B0", Length = "0x260")]
	public static Request<LeaderboardList> Get(string leaderboardName)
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
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3CD4FB0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE890]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LeaderboardList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LeaderboardList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0x2F7D410", Offset = "0x2F79410", Length = "0x364")]
	public static Request<LeaderboardEntryList> GetEntries(string leaderboardName, int limit, LeaderboardFilterType filter, LeaderboardStartAt startAt)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CF3578]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CE6410]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CF3580]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D30B68]
				object key4 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				// not recovered: Method not found @1833988
				Enum value2 = default;
				string description = value2.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				// not recovered: Method not found @1833988
				Enum value3 = default;
				string description2 = value3.GetDescription();
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)description2);
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj9 = 0;
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3E0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE888]
					object obj10 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LeaderboardEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LeaderboardEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x2F7D774", Offset = "0x2F79774", Length = "0x2F8")]
	public static Request<LeaderboardEntryList> GetEntriesAfterRank(string leaderboardName, int limit, ulong afterRank)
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
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2AD88]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj7 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				// not recovered: Unmanaged memory load: [3CD9288]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3E8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE888]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LeaderboardEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LeaderboardEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x2F7DA6C", Offset = "0x2F79A6C", Length = "0x3FC")]
	public static Request<LeaderboardEntryList> GetEntriesByIds(string leaderboardName, int limit, LeaderboardStartAt startAt, ulong[] userIDs)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CF3580]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30B68]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CF8660]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D31B78]
				object key4 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				// not recovered: Method not found @1833988
				Enum value2 = default;
				string description = value2.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				object obj9 = obj7;
				// not recovered: Unmanaged memory load: [v296 @ X0_v26+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v298 @ X8_v17+8]
				Converter<ulong, System.__Canon> converter = (Converter<ulong, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v298 @ X8_v17+8]
				bool flag = (nint)0 == 0;
				object obj12 = !flag;
				if (obj12 == null)
				{
					// not recovered: Unmanaged memory load: [3CEB1D0]
					object obj13 = 0;
					object obj14 = default;
					Converter<ulong, System.__Canon> converter2 = new Converter<ulong, System.__Canon>(obj10, (IntPtr)obj14);
					// not recovered: Unmanaged memory load: [3D145E8]
					obj14 = 0;
					object obj15 = obj7;
					// not recovered: Unmanaged memory load: [v338 @ X8_v24+98]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [v338 @ X8_v24+98]
					object obj17 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					converter = converter2;
				}
				System.__Canon[] value3 = Array.ConvertAll(userIDs, converter);
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)value3);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3F0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE888]
					object obj18 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<LeaderboardEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<LeaderboardEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0x2F7DE68", Offset = "0x2F79E68", Length = "0x338")]
	public static Request<bool> WriteEntry(string leaderboardName, long score, byte[] extraData = null, bool? forceUpdate = null)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D30410]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2CD98]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CEE358]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2D120]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				// not recovered: Unmanaged memory load: [3CD8310]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)extraData);
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key4, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31F70]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE808]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<bool>(requestID);
				}
			}
			return (Request<bool>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x2F7E1A0", Offset = "0x2F7A1A0", Length = "0x374")]
	public static Request<bool> WriteEntryWithSupplementaryMetric(string leaderboardName, long score, long supplementaryMetric, byte[] extraData = null, bool? forceUpdate = null)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v89 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D30410]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D30DC0]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2CD98]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3CEE358]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				// not recovered: Unmanaged memory load: [3CD8310]
				object obj7 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)extraData);
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3D2D120]
				object key5 = 0;
				System.__Canon value3 = default;
				dictionary.Add((System.__Canon)key5, value3);
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31F78]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE808]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<bool>(requestID);
				}
			}
			return (Request<bool>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v91 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x2F7E514", Offset = "0x2F7A514", Length = "0x24C")]
	public static Request ResetEntries(string leaderboardName)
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
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D300D8]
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

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x2F7E760", Offset = "0x2F7A760", Length = "0x224")]
	public static Request<LeaderboardList> GetNextLeaderboardListPage(LeaderboardList list)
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
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D440]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE890]
					object obj7 = 0;
					return (Request<LeaderboardList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C50]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LeaderboardList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x2F7E984", Offset = "0x2F7A984", Length = "0x224")]
	public static Request<LeaderboardEntryList> GetNextEntries(LeaderboardEntryList list)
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
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D438]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE888]
					object obj7 = 0;
					return (Request<LeaderboardEntryList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C40]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LeaderboardEntryList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x2F7EBA8", Offset = "0x2F7ABA8", Length = "0x224")]
	public static Request<LeaderboardList> GetPreviousLeaderboardListPage(LeaderboardList list)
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
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D440]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE890]
					object obj7 = 0;
					return (Request<LeaderboardList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CF0]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LeaderboardList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x2F7EDCC", Offset = "0x2F7ADCC", Length = "0x224")]
	public static Request<LeaderboardEntryList> GetPreviousEntries(LeaderboardEntryList list)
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
					// not recovered: Unmanaged memory load: [3D2E5D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D438]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE888]
					object obj7 = 0;
					return (Request<LeaderboardEntryList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CE0]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<LeaderboardEntryList>)(object)new NullReferenceException();
	}
}
