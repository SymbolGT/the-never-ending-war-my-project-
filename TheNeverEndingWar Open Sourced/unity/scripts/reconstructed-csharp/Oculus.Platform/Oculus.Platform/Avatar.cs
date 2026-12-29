using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000096")]
public static class Avatar
{
	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x2F70354", Offset = "0x2F6C354", Length = "0x260")]
	public static Request<AvatarEditorResult> LaunchAvatarEditor(AvatarEditorOptions options = null)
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
					// not recovered: Unmanaged memory load: [3D2B268]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E508]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7F0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AvatarEditorResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AvatarEditorResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x2F705B4", Offset = "0x2F6C5B4", Length = "0x28C")]
	public static Request<AvatarEditorResult> UpdateMetaData(string avatarMetaData, string imageFilePath)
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
				// not recovered: Unmanaged memory load: [3D2B270]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2DC38]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)avatarMetaData);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)imageFilePath);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B268]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31A40]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7F0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AvatarEditorResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AvatarEditorResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}
}
