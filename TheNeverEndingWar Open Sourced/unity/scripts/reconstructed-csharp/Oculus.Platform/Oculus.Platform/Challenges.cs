using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000098")]
public static class Challenges
{
	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x2F70910", Offset = "0x2F6C910", Length = "0x28C")]
	public static Request<Challenge> Create(string leaderboardName, ChallengeOptions challengeOptions)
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
				// not recovered: Unmanaged memory load: [3D2E5C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2B9C8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)leaderboardName);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)challengeOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2BFD0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x2F70B9C", Offset = "0x2F6CB9C", Length = "0x274")]
	public static Request<Challenge> DeclineInvite(ulong challengeID)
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C3C8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x2F70E10", Offset = "0x2F6CE10", Length = "0x258")]
	public static Request Delete(ulong challengeID)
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C470]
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

	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x2F71068", Offset = "0x2F6D068", Length = "0x274")]
	public static Request<Challenge> Get(ulong challengeID)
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3CD4FB0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x2F712DC", Offset = "0x2F6D2DC", Length = "0x370")]
	public static Request<ChallengeEntryList> GetEntries(ulong challengeID, int limit, LeaderboardFilterType filter, LeaderboardStartAt startAt)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2B9B8]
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
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj9 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key2, value2);
				// not recovered: Method not found @1833988
				Enum value3 = default;
				string description = value3.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				// not recovered: Method not found @1833988
				Enum value4 = default;
				string description2 = value4.GetDescription();
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)description2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3E0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE818]
					object obj10 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ChallengeEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ChallengeEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x2F7164C", Offset = "0x2F6D64C", Length = "0x2FC")]
	public static Request<ChallengeEntryList> GetEntriesAfterRank(ulong challengeID, int limit, ulong afterRank)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2AD88]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj7 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key2, value2);
				// not recovered: Unmanaged memory load: [3CD9288]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value3 = default;
				dictionary.Add((System.__Canon)key3, value3);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3E8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE818]
					object obj9 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ChallengeEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ChallengeEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000200")]
	[Address(RVA = "0x2F71948", Offset = "0x2F6D948", Length = "0x408")]
	public static Request<ChallengeEntryList> GetEntriesByIds(ulong challengeID, int limit, LeaderboardStartAt startAt, ulong[] userIDs)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X0_v6+98]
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CF3580]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D30B68]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CF7460]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3D31B78]
				object key4 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key2, value2);
				// not recovered: Method not found @1833988
				Enum value3 = default;
				string description = value3.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				object obj9 = obj7;
				// not recovered: Unmanaged memory load: [v296 @ X0_v28+98]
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
					// not recovered: Unmanaged memory load: [3D137B0]
					obj14 = 0;
					object obj15 = obj7;
					// not recovered: Unmanaged memory load: [v338 @ X8_v24+98]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [v338 @ X8_v24+98]
					object obj17 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					converter = converter2;
				}
				System.__Canon[] value4 = Array.ConvertAll(userIDs, converter);
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)value4);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3F0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE818]
					object obj18 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ChallengeEntryList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ChallengeEntryList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v88 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000201")]
	[Address(RVA = "0x2F71D50", Offset = "0x2F6DD50", Length = "0x2AC")]
	public static Request<ChallengeList> GetList(ChallengeOptions challengeOptions, int limit)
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
				// not recovered: Unmanaged memory load: [3D2B9C8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2E7C0]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)challengeOptions);
				// not recovered: Unmanaged memory load: [3CD4FE0]
				object obj7 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key2, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D458]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE820]
					object obj8 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ChallengeList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ChallengeList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000202")]
	[Address(RVA = "0x2F71FFC", Offset = "0x2F6DFFC", Length = "0x368")]
	public static Request<Challenge> InviteUsers(ulong challengeID, ulong[] userIDs)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CF7460]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D31B78]
				object key2 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v241 @ X0_v21+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v243 @ X8_v15+10]
				Converter<ulong, System.__Canon> converter = (Converter<ulong, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v243 @ X8_v15+10]
				bool flag = (nint)0 == 0;
				object obj9 = !flag;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CEB1D0]
					object obj10 = 0;
					object obj11 = default;
					Converter<ulong, System.__Canon> converter2 = new Converter<ulong, System.__Canon>(obj7, (IntPtr)obj11);
					// not recovered: Unmanaged memory load: [3D137B8]
					obj11 = 0;
					object obj12 = obj5;
					// not recovered: Unmanaged memory load: [v283 @ X8_v22+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v283 @ X8_v22+98]
					object obj14 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
					converter = converter2;
				}
				System.__Canon[] value2 = Array.ConvertAll(userIDs, converter);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2DF68]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj15 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x2F72364", Offset = "0x2F6E364", Length = "0x274")]
	public static Request<Challenge> Join(ulong challengeID)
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E2B8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x2F725D8", Offset = "0x2F6E5D8", Length = "0x274")]
	public static Request<Challenge> Leave(ulong challengeID)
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
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E5E8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x2F7284C", Offset = "0x2F6E84C", Length = "0x2A0")]
	public static Request<Challenge> UpdateInfo(ulong challengeID, ChallengeOptions challengeOptions)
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
			ulong num = default;
			string value = num.ToString();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2B9B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2B9C8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)challengeOptions);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31A38]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE810]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Challenge>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Challenge>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000206")]
	[Address(RVA = "0x2F72AEC", Offset = "0x2F6EAEC", Length = "0x224")]
	public static Request<ChallengeList> GetNextChallenges(ChallengeList list)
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
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3A8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE820]
					object obj7 = 0;
					return (Request<ChallengeList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C30]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ChallengeList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000207")]
	[Address(RVA = "0x2F72D10", Offset = "0x2F6ED10", Length = "0x224")]
	public static Request<ChallengeEntryList> GetNextEntries(ChallengeEntryList list)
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
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3A0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE818]
					object obj7 = 0;
					return (Request<ChallengeEntryList>)(object)new Request<System.__Canon>(requestID);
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
		return (Request<ChallengeEntryList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000208")]
	[Address(RVA = "0x2F72F34", Offset = "0x2F6EF34", Length = "0x224")]
	public static Request<ChallengeList> GetPreviousChallenges(ChallengeList list)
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
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3A8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE820]
					object obj7 = 0;
					return (Request<ChallengeList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CD0]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ChallengeList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000209")]
	[Address(RVA = "0x2F73158", Offset = "0x2F6F158", Length = "0x224")]
	public static Request<ChallengeEntryList> GetPreviousEntries(ChallengeEntryList list)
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
					// not recovered: Unmanaged memory load: [3D2B9D0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D3A0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE818]
					object obj7 = 0;
					return (Request<ChallengeEntryList>)(object)new Request<System.__Canon>(requestID);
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
		return (Request<ChallengeEntryList>)(object)new NullReferenceException();
	}
}
