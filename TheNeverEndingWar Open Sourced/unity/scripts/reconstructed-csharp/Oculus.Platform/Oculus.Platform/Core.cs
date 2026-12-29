using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x200001A")]
public sealed class Core
{
	[Token(Token = "0x400001C")]
	private static bool IsPlatformInitialized;

	[Token(Token = "0x400001D")]
	public static bool LogMessages;

	[Token(Token = "0x400001E")]
	public static string PlatformUninitializedError;

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x2F63568", Offset = "0x2F5F568", Length = "0x1B0")]
	public static HorizonStatus Initialize(string appId = null, string runtimeMode = null)
	{
		// not recovered: Unmanaged memory load: [3CEB6B8]
		object obj = 0;
		string runtimeMode2 = GetRuntimeMode();
		string appId2 = GetAppId(appId, runtimeMode);
		string accessToken = GetAccessToken(runtimeMode2);
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		if (dictionary != null)
		{
			// not recovered: Unmanaged memory load: [3D2AF78]
			object key = 0;
			// not recovered: Unmanaged memory load: [3D2FB08]
			object key2 = 0;
			dictionary.Add((System.__Canon)key, (System.__Canon)(object)appId2);
			// not recovered: Unmanaged memory load: [3CE1A00]
			object value = 0;
			dictionary.Add((System.__Canon)key2, (System.__Canon)value);
			HorizonStatus horizonStatus = PlatformClient.Initialize(appId2, runtimeMode2, accessToken);
			if (horizonStatus != null)
			{
				bool flag = horizonStatus.code == 0;
				object obj2 = !flag;
				if (obj2 == null)
				{
					CreateCallbackRunner();
					OnInitializationSuccess();
				}
				return horizonStatus;
			}
		}
		return (HorizonStatus)(object)new NullReferenceException();
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x2F63B6C", Offset = "0x2F5FB6C", Length = "0x2C0")]
	public static Request<PlatformInitialize> AsyncInitialize(string appId = null, string runtimeMode = null)
	{
		// not recovered: Unmanaged memory load: [3CF7638]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CEE900]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3D01E10]
		object obj3 = 0;
		object obj4 = new object();
		Request<System.__Canon> request = new Request<System.__Canon>(0uL);
		request._002Ector(0uL);
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj5 = 0;
			object obj6 = obj4 + 40;
			obj6 = request;
			// not recovered: Method not found @1833880
			SynchronizationContext current = SynchronizationContext.Current;
			object obj7 = obj4 + 48;
			obj7 = current;
			// not recovered: Method not found @1833880
			string runtimeMode2 = GetRuntimeMode();
			object obj8 = obj4 + 24;
			obj8 = runtimeMode2;
			// not recovered: Method not found @1833880
			string appId2 = GetAppId(appId, runtimeMode2);
			object obj9 = obj4 + 16;
			obj9 = appId2;
			// not recovered: Method not found @1833880
			string accessToken = GetAccessToken((string)obj8);
			object obj10 = obj4 + 32;
			obj10 = accessToken;
			// not recovered: Method not found @1833880
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2AF78]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2FB08]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1DB8]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [3D13938]
				object obj12 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)obj9);
				// not recovered: Unmanaged memory load: [3CE1A00]
				object value = 0;
				dictionary.Add((System.__Canon)key2, (System.__Canon)value);
				Func<System.__Canon> function = new Func<System.__Canon>(obj4, (IntPtr)obj12);
				Task task = Task.Run((Func<Task>)(object)function);
				return (Request<PlatformInitialize>)obj6;
			}
		}
		return (Request<PlatformInitialize>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x2F63E34", Offset = "0x2F5FE34", Length = "0x2B8")]
	public static Request<PlatformInitialize> AsyncInitialize(string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions, string appId = null)
	{
		// not recovered: Unmanaged memory load: [3CF7648]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CEE900]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3D01E10]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj5 = 0;
			object obj6 = obj2 + 32;
			obj6 = accessToken;
			// not recovered: Method not found @1833880
			Request<System.__Canon> request = new Request<System.__Canon>(0uL);
			object obj7 = obj2 + 40;
			obj7 = request;
			// not recovered: Method not found @1833880
			SynchronizationContext current = SynchronizationContext.Current;
			object obj8 = obj2 + 48;
			obj8 = current;
			// not recovered: Method not found @1833880
			string runtimeMode = GetRuntimeMode();
			object obj9 = obj2 + 24;
			obj9 = runtimeMode;
			// not recovered: Method not found @1833880
			string appId2 = GetAppId(appId, runtimeMode);
			object obj10 = obj2 + 16;
			obj10 = appId2;
			// not recovered: Method not found @1833880
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D2AF78]
				object key = 0;
				// not recovered: Unmanaged memory load: [3D2FB08]
				object key2 = 0;
				// not recovered: Unmanaged memory load: [3CE1DB8]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [3D13948]
				object obj12 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)obj10);
				// not recovered: Unmanaged memory load: [3CE1A00]
				object value = 0;
				dictionary.Add((System.__Canon)key2, (System.__Canon)value);
				Func<System.__Canon> function = new Func<System.__Canon>(obj2, (IntPtr)obj12);
				Task task = Task.Run((Func<Task>)(object)function);
				return (Request<PlatformInitialize>)obj7;
			}
		}
		return (Request<PlatformInitialize>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x2F640F4", Offset = "0x2F600F4", Length = "0x58")]
	public static bool IsInitialized()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		return (byte)(int)obj3 != 0;
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x2F63718", Offset = "0x2F5F718", Length = "0x64")]
	private static string GetRuntimeMode()
	{
		bool useStandalonePlatform = PlatformSettings.UseStandalonePlatform;
		bool flag = !useStandalonePlatform;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3D30AF8]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3D31ED0]
		return (string)0;
	}

	[Token(Token = "0x600006E")]
	[Address(RVA = "0x2F6377C", Offset = "0x2F5F77C", Length = "0x214")]
	private static string GetAppId(string appId, string runtimeMode)
	{
		string mobileAppID = PlatformSettings.MobileAppID;
		bool flag = string.IsNullOrEmpty(appId);
		bool flag2 = string.IsNullOrEmpty(mobileAppID);
		bool flag3 = !flag;
		ArgumentNullException ex = (ArgumentNullException)flag2;
		string text = appId;
		string result;
		if (!flag3)
		{
			bool flag4 = !flag2;
			result = mobileAppID;
			if (flag4)
			{
				goto IL_03e7;
			}
			// not recovered: Method not found @18338E0
			string message = default;
			string text2 = (string)(object)new UnityException(message);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			ex = new ArgumentNullException();
			text = text2;
		}
		object obj = ex & 1;
		bool flag5 = obj == null;
		object obj2 = !flag5;
		if (obj2 == null && text != mobileAppID)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj3 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string[] array = default;
			if (array != null)
			{
				if (array.Length != 0)
				{
					// not recovered: Unmanaged memory load: [3D26B30]
					object obj4 = 0;
					object obj5 = array + 32;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v230 @ X22_v7-8]
					object obj6 = 0 & 0xFFFFFFFEL;
					if (obj6 != null)
					{
						object obj7 = array + 40;
						obj7 = mobileAppID;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v146 @ X22_v9-10]
						bool flag6 = (nint)0 < (nint)2;
						object obj8 = !flag6;
						// not recovered: Unmanaged memory load: [v146 @ X22_v9-10]
						object obj9 = -2;
						bool flag7 = obj9 == null;
						object obj10 = ~obj8;
						object obj11 = obj10 | flag7;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [3D193C0]
							object obj12 = 0;
							object obj13 = array + 48;
							obj13 = obj12;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v263 @ X20_v10-18]
							object obj14 = 0 & 0xFFFFFFFCL;
							if (obj14 != null)
							{
								object obj15 = array + 56;
								obj15 = text;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v264 @ X20_v12-20]
								bool flag8 = (nint)0 < (nint)4;
								object obj16 = !flag8;
								// not recovered: Unmanaged memory load: [v264 @ X20_v12-20]
								object obj17 = -4;
								bool flag9 = obj17 == null;
								object obj18 = ~obj16;
								object obj19 = obj18 | flag9;
								if (obj19 == null)
								{
									// not recovered: Unmanaged memory load: [3D193E8]
									object obj20 = 0;
									object obj21 = array + 64;
									obj21 = obj20;
									// not recovered: Method not found @1833880
									string message2 = string.Concat(array);
									Debug.LogWarning(message2);
									goto IL_0396;
								}
							}
						}
					}
				}
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			}
			return (string)(object)new NullReferenceException();
		}
		goto IL_0396;
		IL_03e7:
		return result;
		IL_0396:
		result = text;
		goto IL_03e7;
	}

	[Token(Token = "0x600006F")]
	[Address(RVA = "0x2F63990", Offset = "0x2F5F990", Length = "0x70")]
	private static string GetAccessToken(string runtimeMode)
	{
		// not recovered: Unmanaged memory load: [3D30AF8]
		object obj = 0;
		bool flag = runtimeMode == (string)obj;
		bool flag2 = !flag;
		string result = null;
		if (!flag2)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
			object obj4 = 0;
			result = (string)obj4;
		}
		return result;
	}

	[Token(Token = "0x6000070")]
	[Address(RVA = "0x2F63A00", Offset = "0x2F5FA00", Length = "0x40")]
	private static string GetPlatformName(string runtimeMode)
	{
		// not recovered: Unmanaged memory load: [3CE1A00]
		return (string)0;
	}

	[Token(Token = "0x6000071")]
	[Address(RVA = "0x2F63A44", Offset = "0x2F5FA44", Length = "0x8C")]
	private static void CreateCallbackRunner()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3D23BF8]
		object name = 0;
		GameObject gameObject = new GameObject((string)name);
		// not recovered: Unmanaged memory load: [3D08510]
		object obj2 = 0;
		// not recovered: Method not found @1E8AC94
	}

	[Token(Token = "0x6000072")]
	[Address(RVA = "0x2F63AD0", Offset = "0x2F5FAD0", Length = "0x9C")]
	private static void OnInitializationSuccess()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		obj3 = 1;
		// not recovered: Unmanaged memory load: [3D20620]
		object message = 0;
		Debug.Log(message);
	}

	[Token(Token = "0x6000073")]
	[Address(RVA = "0x2F6414C", Offset = "0x2F6014C", Length = "0x8")]
	public Core()
	{
	}

	[Token(Token = "0x6000074")]
	[Address(RVA = "0x2F64154", Offset = "0x2F60154", Length = "0x80")]
	static Core()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3D27DD8]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj4 = 0;
		obj4 = 0;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj6 = 0;
		_ = 0;
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v7+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v44 @ X8_v7+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
