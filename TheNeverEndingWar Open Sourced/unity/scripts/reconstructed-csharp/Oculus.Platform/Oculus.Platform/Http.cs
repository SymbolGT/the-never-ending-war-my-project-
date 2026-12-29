using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000AB")]
public static class Http
{
	[Token(Token = "0x6000254")]
	[Address(RVA = "0x2F77DAC", Offset = "0x2F73DAC", Length = "0x260")]
	public static Request<string> Get(string url)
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
				// not recovered: Unmanaged memory load: [3D31AB8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)url);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3CD4FB0]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE950]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<string>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x2F7800C", Offset = "0x2F7400C", Length = "0x28C")]
	public static Request<string> GetToFile(string url, string diskFile)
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
				// not recovered: Unmanaged memory load: [3D31AB8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2C658]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)url);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)diskFile);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D550]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE950]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<string>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x2F78298", Offset = "0x2F74298", Length = "0x320")]
	public static Request<string> MultiPartPost(string url, string filepathParamName, string filepath, string accessToken, Dictionary<string, string> postParams)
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
				// not recovered: Unmanaged memory load: [3D31AB8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2CF68]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3D2CF60]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3D2ACC0]
				object key4 = 0;
				// not recovered: Unmanaged memory load: [3D2FC18]
				object key5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)url);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)filepathParamName);
				dictionary.Add((System.__Canon)key3, (System.__Canon)(object)filepath);
				dictionary.Add((System.__Canon)key4, (System.__Canon)(object)accessToken);
				dictionary.Add((System.__Canon)key5, (System.__Canon)(object)postParams);
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2EFB8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE950]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<string>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v91 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x2F785B8", Offset = "0x2F745B8", Length = "0x260")]
	public static Request<string> Post(string url)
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
				// not recovered: Unmanaged memory load: [3D31AB8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)url);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2FC10]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE950]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<string>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<string>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x2F78818", Offset = "0x2F74818", Length = "0x1D0")]
	public static void SetTransferNotificationCallback(Message<Oculus.Platform.Models.HttpTransferUpdate>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2D998]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D314D0]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D04908]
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

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x2F789E8", Offset = "0x2F749E8", Length = "0x28C")]
	public static Request<long> StartTransfer(string url, Dictionary<string, string> headers)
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
				// not recovered: Unmanaged memory load: [3D31AB8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2D7C8]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)url);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)headers);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30B80]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE850]
					object obj6 = 0;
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

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x2F78C74", Offset = "0x2F74C74", Length = "0x2F0")]
	public static Request<bool> Write(long transferId, byte[] bytes, UIntPtr length)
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
				// not recovered: Unmanaged memory load: [3D314D8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CFCD18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CDBB38]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE5840]
				object key3 = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj7 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				dictionary.Add((System.__Canon)key2, (System.__Canon)(object)bytes);
				// not recovered: Unmanaged memory load: [3CE04D8]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				System.__Canon value2 = default;
				dictionary.Add((System.__Canon)key3, value2);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31F68]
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
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x2F78F64", Offset = "0x2F74F64", Length = "0x264")]
	public static Request WriteEom(long transferId)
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
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D314D8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj6 = 0;
				System.__Canon value = default;
				dictionary.Add((System.__Canon)key, value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2D998]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D31F80]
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
}
