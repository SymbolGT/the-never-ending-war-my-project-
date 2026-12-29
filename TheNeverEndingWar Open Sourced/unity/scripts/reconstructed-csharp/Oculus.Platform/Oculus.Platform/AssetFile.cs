using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000094")]
public static class AssetFile
{
	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x2F6D7F8", Offset = "0x2F697F8", Length = "0x274")]
	public static Request<AssetFileDeleteResult> Delete(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C470]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7D8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDeleteResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDeleteResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x2F6DA6C", Offset = "0x2F69A6C", Length = "0x274")]
	public static Request<AssetFileDeleteResult> DeleteById(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C478]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7D8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDeleteResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDeleteResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x2F6DCE0", Offset = "0x2F69CE0", Length = "0x260")]
	public static Request<AssetFileDeleteResult> DeleteByName(string assetFileName)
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
				// not recovered: Unmanaged memory load: [3D2B1B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)assetFileName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C480]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7D8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDeleteResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDeleteResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x2F6DF40", Offset = "0x2F69F40", Length = "0x274")]
	public static Request<AssetFileDownloadResult> Download(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C710]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x2F6E1B4", Offset = "0x2F6A1B4", Length = "0x274")]
	public static Request<AssetFileDownloadResult> DownloadById(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C718]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x2F6E428", Offset = "0x2F6A428", Length = "0x320")]
	public static Request<int> DownloadByIdList(ulong[] assetFileIdList)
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
			// not recovered: Unmanaged memory load: [3CF7058]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3D2B1B0]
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
				// not recovered: Unmanaged memory load: [3D13620]
				obj10 = 0;
				object obj11 = obj5;
				// not recovered: Unmanaged memory load: [v233 @ X8_v22+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v233 @ X8_v22+98]
				object obj13 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				converter = converter2;
			}
			System.__Canon[] value = Array.ConvertAll(assetFileIdList, converter);
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj14 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C720]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE848]
					object obj15 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<int>(requestID);
				}
			}
			return (Request<int>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x2F6E748", Offset = "0x2F6A748", Length = "0x260")]
	public static Request<AssetFileDownloadResult> DownloadByName(string assetFileName)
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
				// not recovered: Unmanaged memory load: [3D2B1B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)assetFileName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C728]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x2F6E9A8", Offset = "0x2F6A9A8", Length = "0x260")]
	public static Request<int> DownloadByNameList(string[] assetFileNameList)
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
				// not recovered: Unmanaged memory load: [3D2B1C0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)assetFileNameList);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C730]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE848]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request<int>(requestID);
				}
			}
			return (Request<int>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x2F6EC08", Offset = "0x2F6AC08", Length = "0x274")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancel(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C738]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadCancelResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadCancelResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x2F6EE7C", Offset = "0x2F6AE7C", Length = "0x274")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancelById(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C740]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadCancelResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadCancelResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x2F6F0F0", Offset = "0x2F6B0F0", Length = "0x260")]
	public static Request<AssetFileDownloadCancelResult> DownloadCancelByName(string assetFileName)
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
				// not recovered: Unmanaged memory load: [3D2B1B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)assetFileName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2C748]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7E0]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetFileDownloadCancelResult>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetFileDownloadCancelResult>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x2F6F350", Offset = "0x2F6B350", Length = "0x21C")]
	public static Request<AssetDetailsList> GetList()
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
				// not recovered: Unmanaged memory load: [3D2B1A0]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D458]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE7D0]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<AssetDetailsList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<AssetDetailsList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x2F6F56C", Offset = "0x2F6B56C", Length = "0x274")]
	public static Request<AssetDetails> Status(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30BD8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7C8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetDetails>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetDetails>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x2F6F7E0", Offset = "0x2F6B7E0", Length = "0x274")]
	public static Request<AssetDetails> StatusById(ulong assetFileID)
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
				// not recovered: Unmanaged memory load: [3D2B1A8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)value);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30BF8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7C8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetDetails>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetDetails>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x2F6FA54", Offset = "0x2F6BA54", Length = "0x260")]
	public static Request<AssetDetails> StatusByName(string assetFileName)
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
				// not recovered: Unmanaged memory load: [3D2B1B8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)assetFileName);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D30C00]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE7C8]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<AssetDetails>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<AssetDetails>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x2F6FCB4", Offset = "0x2F6BCB4", Length = "0x1D0")]
	public static void SetDownloadUpdateNotificationCallback(Message<AssetFileDownloadUpdate>.Callback callback)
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
			// not recovered: Unmanaged memory load: [3D2B1A0]
			object module = 0;
			// not recovered: Unmanaged memory load: [3D2C750]
			object requestName = 0;
			object value = new object();
			// not recovered: Unmanaged memory load: [3D048F0]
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

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x2F6FE84", Offset = "0x2F6BE84", Length = "0x224")]
	public static Request<AssetDetailsList> GetNextAssetDetailsListPage(AssetDetailsList list)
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
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D378]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7D0]
					object obj7 = 0;
					return (Request<AssetDetailsList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C18]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<AssetDetailsList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x2F700A8", Offset = "0x2F6C0A8", Length = "0x224")]
	public static Request<AssetDetailsList> GetPreviousAssetDetailsListPage(AssetDetailsList list)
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
					// not recovered: Unmanaged memory load: [3D2B1A0]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D378]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7D0]
					object obj7 = 0;
					return (Request<AssetDetailsList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CB8]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<AssetDetailsList>)(object)new NullReferenceException();
	}
}
