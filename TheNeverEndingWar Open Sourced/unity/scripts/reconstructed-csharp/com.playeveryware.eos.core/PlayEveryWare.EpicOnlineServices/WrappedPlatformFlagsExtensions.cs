using System;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006A")]
public static class WrappedPlatformFlagsExtensions
{
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1BE7764", Offset = "0x1BE3764", Length = "0xE0")]
	public static bool IsSupported(this WrappedPlatformFlags platformFlags, PlatformManager.Platform platform)
	{
		if (platformFlags > WrappedPlatformFlags.WindowsEnableOverlayD3D9)
		{
			if (platformFlags != WrappedPlatformFlags.WindowsEnableOverlayD3D10)
			{
				if (platformFlags == WrappedPlatformFlags.ConsoleEnableOverlayAutomaticUnloading)
				{
					if (platform == PlatformManager.Platform.Console)
					{
						goto IL_0166;
					}
					goto IL_0191;
				}
				if (platformFlags != WrappedPlatformFlags.WindowsEnableOverlayOpengl)
				{
					goto IL_019f;
				}
			}
			goto IL_0146;
		}
		bool flag = platformFlags < WrappedPlatformFlags.WindowsEnableOverlayD3D9;
		object obj = !flag;
		object obj2 = platformFlags - 16;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		bool result;
		if (obj4 == null)
		{
			object obj5 = 1 << (int)platformFlags;
			object obj6 = obj5 & 0x117;
			bool flag3 = obj6 == null;
			object obj7 = !flag3;
			result = true;
			if (obj7 != null)
			{
				goto IL_0206;
			}
			if (platformFlags == WrappedPlatformFlags.WindowsEnableOverlayD3D9)
			{
				goto IL_0146;
			}
		}
		goto IL_019f;
		IL_0191:
		result = false;
		goto IL_0206;
		IL_0206:
		return result;
		IL_019f:
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @1833988
		// not recovered: Method not found @18338E0
		string paramName = default;
		object actualValue = default;
		ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException(paramName, actualValue, null);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (byte)(int)ex2 != 0;
		IL_0166:
		result = true;
		goto IL_0206;
		IL_0146:
		if (platform == PlatformManager.Platform.Windows)
		{
			goto IL_0166;
		}
		goto IL_0191;
	}
}
