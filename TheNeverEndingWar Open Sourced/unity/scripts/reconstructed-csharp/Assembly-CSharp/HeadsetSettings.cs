using System;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000019")]
public static class HeadsetSettings
{
	[Token(Token = "0x4000184")]
	private static bool _0024TDyUZl;

	[Token(Token = "0x4000185")]
	private static bool _0024KKtiVw;

	[Token(Token = "0x17000015")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x193CE8C", Offset = "0x1938E8C", Length = "0x5C")]
		get
		{
			RuntimePlatform platform = Application.platform;
			object obj = platform - 11;
			return obj == null;
		}
	}

	[Token(Token = "0x17000016")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x193AF70", Offset = "0x1936F70", Length = "0x118")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4E40]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				obj3 = 1;
				string graphicsDeviceName = SystemInfo.graphicsDeviceName;
				if (_0024ZMneaX)
				{
					if (graphicsDeviceName == null)
					{
						goto IL_015e;
					}
					// not recovered: Unmanaged memory load: [3CD4E50]
					object value = 0;
					bool flag2 = graphicsDeviceName.Contains((string)value);
					bool flag3 = !flag2;
					object obj5 = !flag3;
					bool flag4;
					if (obj5 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4E48]
						object value2 = 0;
						if (!graphicsDeviceName.Contains((string)value2))
						{
							string deviceModel = SystemInfo.deviceModel;
							if (deviceModel == null)
							{
								goto IL_015e;
							}
							// not recovered: Unmanaged memory load: [3CD4E58]
							object value3 = 0;
							flag4 = deviceModel.Contains((string)value3);
							goto IL_01ac;
						}
					}
					flag4 = true;
				}
				else
				{
					bool flag4 = false;
				}
				goto IL_01ac;
			}
			goto IL_01e6;
			IL_015e:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_01ac:
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v111 @ X8_v7+98]
			object obj7 = 0;
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v113 @ X8_v9+98]
			obj3 = 0;
			goto IL_01e6;
			IL_01e6:
			// not recovered: Unmanaged memory load: [v57 @ X8_v5+1]
			return false;
		}
	}

	[Token(Token = "0x17000017")]
	public static float _0024RNniif
	{
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x193AF40", Offset = "0x1936F40", Length = "0x30")]
		get
		{
			bool flag = _0024TuhcKq;
			bool flag2 = !flag;
			object obj = !flag2;
			float result = 20f;
			if (obj == null)
			{
				bool flag3 = _0024ZMneaX;
				bool flag4 = !flag3;
				object obj2 = !flag4;
				object obj3 = ~obj2;
				result = ((obj3 != null) ? 1.1114906E+09f : 30f);
			}
			return result;
		}
	}

	[Token(Token = "0x17000018")]
	public static ShadowQuality _0024rBVOZE
	{
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x193CEE8", Offset = "0x1938EE8", Length = "0x1C")]
		get
		{
			bool flag = _0024ZMneaX;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				return ShadowQuality.All;
			}
			return ShadowQuality.HardOnly;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x193CF04", Offset = "0x1938F04", Length = "0x130")]
	private static void Apply()
	{
		// not recovered: Unmanaged memory load: [3CD4F08]
		object name = 0;
		bool flag = _0024TuhcKq;
		bool flag2 = !flag;
		object obj = !flag2;
		float value = 20f;
		if (obj == null)
		{
			bool flag3 = _0024ZMneaX;
			bool flag4 = !flag3;
			object obj2 = !flag4;
			object obj3 = ~obj2;
			value = ((obj3 != null) ? 1.1114906E+09f : 30f);
		}
		Shader.SetGlobalFloat((string)name, value);
		ShadowQuality shadows;
		if (GameMenu._0024TuhcKq)
		{
			bool flag5 = _0024ZMneaX;
			bool flag6 = !flag5;
			object obj4 = !flag6;
			shadows = ((obj4 != null) ? ShadowQuality.HardOnly : ShadowQuality.All);
		}
		else
		{
			shadows = ShadowQuality.Disable;
		}
		QualitySettings.shadows = shadows;
		if (_0024ZMneaX)
		{
			QualitySettings.pixelLightCount = 1;
			bool flag7 = _0024TuhcKq;
			bool flag8 = !flag7;
			object obj5 = !flag8;
			object obj6 = ~obj5;
			float shadowDistance = ((obj6 != null) ? 26f : 16f);
			QualitySettings.shadowDistance = shadowDistance;
			bool flag9 = _0024TuhcKq;
			bool flag10 = !flag9;
			// not recovered: Unmanaged memory load: [A1D98C]
			float lodBias = 0f;
			object obj7 = !flag10;
			object obj8 = ~obj7;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [A1DD40]
				lodBias = 0f;
			}
			QualitySettings.lodBias = lodBias;
			if (_0024TuhcKq)
			{
				// not recovered: Unmanaged memory load: [A1D990]
				XRSettings.eyeTextureResolutionScale = 0f;
			}
		}
	}
}
