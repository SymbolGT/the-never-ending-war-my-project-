using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000CE")]
public static class Notifications
{
	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x2F852C4", Offset = "0x2F812C4", Length = "0x354")]
	public static Request TriggerNotification(ulong request_id, ulong[] userIDs)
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
				// not recovered: Unmanaged memory load: [3D300A0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CF8B98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D31B78]
				object key2 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v240 @ X0_v21+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v242 @ X8_v15+8]
				Converter<ulong, System.__Canon> converter = (Converter<ulong, System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v242 @ X8_v15+8]
				bool flag = (nint)0 == 0;
				object obj9 = !flag;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CEB1D0]
					object obj10 = 0;
					object obj11 = default;
					Converter<ulong, System.__Canon> converter2 = new Converter<ulong, System.__Canon>(obj7, (IntPtr)obj11);
					// not recovered: Unmanaged memory load: [3D14870]
					obj11 = 0;
					object obj12 = obj5;
					// not recovered: Unmanaged memory load: [v282 @ X8_v22+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v282 @ X8_v22+98]
					object obj14 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					converter = converter2;
				}
				System.__Canon[] value2 = Array.ConvertAll(userIDs, converter);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F378]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D315B8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj15 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v84 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x2F85618", Offset = "0x2F81618", Length = "0x24C")]
	public static Request DeviceNotification(DeviceNotificationConfig deviceNotificationConfig)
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
				// not recovered: Unmanaged memory load: [3D2C5B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)deviceNotificationConfig);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2F378]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C5B0]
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
}
