using System;
using Epic.OnlineServices;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.Platform;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000094")]
public static class ConfigurationUtility
{
	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x1BE095C", Offset = "0x1BDC95C", Length = "0x524")]
	public unsafe static EOSCreateOptions GetEOSCreateOptions()
	{
		// not recovered: Unmanaged memory load: [3CE12C0]
		object obj = 0;
		PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
		// not recovered: Unmanaged memory load: [3CE1630]
		object obj2 = 0;
		// not recovered: Method not found @1E47F74
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v105 @ X8_v9+98]
		object obj5 = 0;
		object obj6 = obj5;
		object obj7 = new object();
		if (obj7 == null || obj5 == null)
		{
			goto IL_0694;
		}
		object obj8 = obj6;
		// not recovered: Unmanaged memory load: [3CE14F8]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v232 @ X8_v12+126]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v232 @ X8_v12+126]
		if ((nint)0 == 0)
		{
			goto IL_0104;
		}
		// not recovered: Unmanaged memory load: [v232 @ X8_v12+90]
		object obj11 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v350 @ X10_v12-8]
			if (0 == (nint)obj9)
			{
				break;
			}
			obj10--;
			obj11 += 16;
			if ((nint)obj10 != 1)
			{
				continue;
			}
			goto IL_0104;
		}
		object obj12 = obj8 + obj11;
		object obj13 = obj12 + 304;
		goto IL_0722;
		IL_0657:
		// not recovered: Method not found @186D9C8
		goto IL_07e8;
		IL_0104:
		// not recovered: Method not found @186D9C8
		goto IL_0722;
		IL_0722:
		// not recovered: Indirect call: [v368 @ X0_v13] (should have been resolved before IL gen)
		string text = default;
		Utf8String utf8String = text;
		object obj14 = obj7 + 104;
		obj14 = utf8String;
		// not recovered: Method not found @1833880
		if ((object)platformConfig != null)
		{
			_ = platformConfig.isServer;
			_ = platformConfig.platformOptionsFlags;
			object obj16;
			if (platformConfig.clientCredentials != null && platformConfig.clientCredentials.IsEncryptionKeyValid())
			{
				EOSClientCredentials clientCredentials = platformConfig.clientCredentials;
				if (platformConfig.clientCredentials == null)
				{
					goto IL_0694;
				}
				Utf8String utf8String2 = clientCredentials.EncryptionKey__BackingField;
				object obj15 = obj7 + 64;
				obj15 = utf8String2;
				// not recovered: Method not found @1833880
				obj16 = 1;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE1648]
				object message = 0;
				Debug.LogError(message);
				obj16 = 0;
			}
			object obj17 = obj7 + 72;
			obj17 = 0;
			// not recovered: Method not found @1833880
			object obj18 = obj7 + 80;
			obj18 = 0;
			// not recovered: Method not found @1833880
			object obj19 = default;
			if (obj19 != null)
			{
				Guid guid = (Guid)(obj19 + 64);
				// not recovered: Unmanaged memory load: [3CD75F8]
				object obj20 = 0;
				string text2 = ((Guid*)guid)->ToString((string)obj20);
				if (text2 != null)
				{
					string text3 = text2.ToLowerInvariant();
					Utf8String utf8String3 = text3;
					object obj21 = obj7 + 24;
					obj21 = utf8String3;
					// not recovered: Method not found @1833880
					Utf8String utf8String4 = (string)platformConfig.deployment;
					object obj22 = obj7 + 32;
					obj22 = utf8String4;
					// not recovered: Method not found @1833880
					Guid guid2 = (Guid)(platformConfig + 80);
					string text4 = ((Guid*)guid2)->ToString((string)obj20);
					if (text4 != null)
					{
						string text5 = text4.ToLowerInvariant();
						Utf8String utf8String5 = text5;
						object obj23 = obj7 + 88;
						obj23 = utf8String5;
						// not recovered: Method not found @1833880
						_ = platformConfig.tickBudgetInMilliseconds;
						bool flag = !(platformConfig.taskNetworkTimeoutSeconds > 0.0);
						double? num = (double?)(object)0;
						if (!flag)
						{
							double? num2 = platformConfig.taskNetworkTimeoutSeconds;
							num2 = (double?)(object)0;
							num = (double?)(object)0;
						}
						EOSClientCredentials clientCredentials2 = platformConfig.clientCredentials;
						if (platformConfig.clientCredentials != null)
						{
							Utf8String utf8String6 = clientCredentials2.ClientId;
							// not recovered: Method not found @1833880
							EOSClientCredentials clientCredentials3 = platformConfig.clientCredentials;
							if (platformConfig.clientCredentials != null)
							{
								// not recovered: Unmanaged memory load: [3CE1638]
								object obj24 = 0;
								Utf8String utf8String7 = clientCredentials3.ClientSecret;
								object obj26 = default;
								object obj25 = (nint)(&obj26) | (nint)8;
								// not recovered: Method not found @1833880
								object obj27 = obj7 + 40;
								obj27 = obj26;
								// not recovered: Method not found @1833880
								IntegratedPlatformOptionsContainer integratedPlatformOptionsContainer = new IntegratedPlatformOptionsContainer();
								CreateIntegratedPlatformOptionsContainerOptions options = default;
								Result result = IntegratedPlatformInterface.CreateIntegratedPlatformOptionsContainer(ref options, out var _);
								bool flag2 = result == Result.Success;
								object obj28 = 0;
								if (!flag2)
								{
									// not recovered: Unmanaged memory load: [3CD87B0]
									object obj29 = 0;
									// not recovered: Unmanaged memory load: [3CE1640]
									object format = 0;
									// not recovered: Method not found @1833988
									object arg = default;
									string message2 = string.Format((string)format, arg);
									if (obj16 != null)
									{
									}
									Debug.LogError(message2);
									obj28 = 0;
								}
								object obj30 = obj7 + 152;
								obj30 = integratedPlatformOptionsContainer;
								// not recovered: Method not found @1833880
								object obj31 = obj6;
								// not recovered: Unmanaged memory load: [v520 @ X8_v24+126]
								object obj32 = 0;
								// not recovered: Unmanaged memory load: [v520 @ X8_v24+126]
								if ((nint)0 == 0)
								{
									goto IL_0657;
								}
								// not recovered: Unmanaged memory load: [v520 @ X8_v24+90]
								object obj33 = (nint)0 + (nint)8;
								while (true)
								{
									// not recovered: Unmanaged memory load: [v569 @ X10_v7-8]
									if (0 == (nint)obj9)
									{
										break;
									}
									obj32--;
									obj33 += 16;
									if ((nint)obj32 != 1)
									{
										continue;
									}
									goto IL_0657;
								}
								object obj34 = obj33 + 7;
								object obj35 = obj31 + obj34;
								object obj36 = obj35 + 304;
								goto IL_07e8;
							}
						}
					}
				}
			}
		}
		goto IL_0694;
		IL_0694:
		return (EOSCreateOptions)(object)new NullReferenceException();
		IL_07e8:
		// not recovered: Indirect call: [v586 @ X0_v69] (should have been resolved before IL gen)
		EOSCreateOptions result2 = default;
		return result2;
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x1BE0570", Offset = "0x1BDC570", Length = "0x2A4")]
	public unsafe static EOSInitializeOptions GetEOSInitializeOptions()
	{
		InitializeThreadAffinity? initializeThreadAffinity = default;
		object obj = (object)(&initializeThreadAffinity);
		// not recovered: Unmanaged memory load: [3CE1628]
		object obj2 = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		object obj3 = new object();
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CE12C0]
			object obj4 = 0;
			object obj5 = obj3 + 16;
			// not recovered: Method not found @3AE3E90
			// not recovered: Method not found @1E47F74
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			object obj6 = default;
			if (obj6 != null)
			{
				// not recovered: Unmanaged memory load: [v200 @ X0_v12+38]
				Utf8String utf8String = (string)0;
				object obj7 = obj3 + 40;
				obj7 = utf8String;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v200 @ X0_v12+50]
				Utf8String utf8String2 = (string)0;
				object obj8 = obj3 + 48;
				obj8 = utf8String2;
				// not recovered: Method not found @1833880
				if ((object)platformConfig != null)
				{
					if (platformConfig.threadAffinity != null)
					{
						object obj9 = platformConfig.threadAffinity + 16;
						// not recovered: Method not found @3AE3D60
						_ = 0;
						// not recovered: Method not found @3AE3D60
						object obj10 = default;
						initializeThreadAffinity = (InitializeThreadAffinity)(&obj10);
						// not recovered: Method not found @3AE3D60
						InitializeThreadAffinity? initializeThreadAffinity2 = (InitializeThreadAffinity?)(object)0;
					}
					else
					{
						_ = 0;
						_ = 0;
						_ = 0;
						_ = 0;
						_ = 0;
						InitializeThreadAffinity? initializeThreadAffinity2 = (InitializeThreadAffinity?)(object)0;
					}
					object obj11 = obj3 + 96;
					// not recovered: Method not found @3AE3D60
					_ = 0;
					_ = 0;
					_ = 0;
					// not recovered: Unmanaged memory load: [3CE0EF0]
					object obj12 = 0;
					object obj13 = obj12;
					// not recovered: Unmanaged memory load: [v261 @ X8_v14+98]
					object obj14 = 0;
					object obj15 = obj14;
					if (obj14 != null)
					{
						object obj16 = obj15;
						// not recovered: Unmanaged memory load: [3CE14F8]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [v263 @ X8_v16+126]
						object obj18 = 0;
						// not recovered: Unmanaged memory load: [v263 @ X8_v16+126]
						if ((nint)0 == 0)
						{
							goto IL_0263;
						}
						// not recovered: Unmanaged memory load: [v263 @ X8_v16+90]
						object obj19 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v306 @ X10_v7-8]
							if (0 == (nint)obj17)
							{
								break;
							}
							obj18--;
							obj19 += 16;
							if ((nint)obj18 != 1)
							{
								continue;
							}
							goto IL_0263;
						}
						object obj20 = obj19 + 4;
						object obj21 = obj16 + obj20;
						object obj22 = obj21 + 304;
						goto IL_0393;
					}
				}
			}
		}
		return (EOSInitializeOptions)(object)new NullReferenceException();
		IL_0263:
		// not recovered: Method not found @186D9C8
		goto IL_0393;
		IL_0393:
		// not recovered: Indirect call: [v323 @ X0_v30] (should have been resolved before IL gen)
		EOSInitializeOptions result = default;
		return result;
	}
}
