using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000DD")]
public static class UserAgeCategory
{
	[Token(Token = "0x600031B")]
	[Address(RVA = "0x2F8A5B4", Offset = "0x2F865B4", Length = "0x218")]
	public static Request<UserAccountAgeCategory> Get()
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
				// not recovered: Unmanaged memory load: [3D31B68]
				object module = 0;
				// not recovered: Unmanaged memory load: [3CD4FB0]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE980]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<UserAccountAgeCategory>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<UserAccountAgeCategory>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0x2F8A7CC", Offset = "0x2F867CC", Length = "0x274")]
	public static Request Report(AppAgeCategory age_category)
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
			// not recovered: Unmanaged memory load: [3CF0590]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Method not found @1833988
			Enum value = default;
			string description = value.GetDescription();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2AD90]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D31B68]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30058]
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
}
