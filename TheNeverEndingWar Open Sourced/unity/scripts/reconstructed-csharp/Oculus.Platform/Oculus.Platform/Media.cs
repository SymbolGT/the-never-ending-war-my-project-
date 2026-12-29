using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000C3")]
public static class Media
{
	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x2F80040", Offset = "0x2F7C040", Length = "0x2F0")]
	public static Request<ShareMediaResult> ShareToFacebook(string postTextSuggestion, string filePath, MediaContentType contentType)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2FC20]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3D2CF50]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CF3960]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3D2BE28]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)postTextSuggestion);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)filePath);
				// not recovered: Method not found @1833988
				Enum value = default;
				string description = value.GetDescription();
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)description);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2EBE8]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D307C8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE948]
					object obj8 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ShareMediaResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ShareMediaResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v85 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}
}
