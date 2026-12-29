using System;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000F0")]
public sealed class PlatformSettings : ScriptableObject
{
	[SerializeField]
	[Token(Token = "0x40002C0")]
	[FieldOffset(Offset = "0x18")]
	private string ovrAppID;

	[SerializeField]
	[Token(Token = "0x40002C1")]
	[FieldOffset(Offset = "0x20")]
	private string ovrMobileAppID;

	[SerializeField]
	[Token(Token = "0x40002C2")]
	[FieldOffset(Offset = "0x28")]
	private bool ovrUseMobileAppIDInEditor;

	[SerializeField]
	[Token(Token = "0x40002C3")]
	[FieldOffset(Offset = "0x29")]
	private bool ovrUseStandalonePlatform;

	[Token(Token = "0x40002C4")]
	private static PlatformSettings instance;

	[Token(Token = "0x1700001E")]
	public static string AppID
	{
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x2F91FF0", Offset = "0x2F8DFF0", Length = "0x1C")]
		get
		{
			PlatformSettings platformSettings = Instance;
			if ((object)platformSettings != null)
			{
				return platformSettings.ovrAppID;
			}
			return (string)(object)new NullReferenceException();
		}
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x2F9213C", Offset = "0x2F8E13C", Length = "0x24")]
		set
		{
			PlatformSettings platformSettings = Instance;
			object obj = platformSettings + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001F")]
	public static string MobileAppID
	{
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x2F92160", Offset = "0x2F8E160", Length = "0x1C")]
		get
		{
			PlatformSettings platformSettings = Instance;
			if ((object)platformSettings != null)
			{
				return platformSettings.ovrMobileAppID;
			}
			return (string)(object)new NullReferenceException();
		}
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x2F9217C", Offset = "0x2F8E17C", Length = "0x24")]
		set
		{
			PlatformSettings platformSettings = Instance;
			object obj = platformSettings + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000020")]
	public static bool UseStandalonePlatform
	{
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x2F921A0", Offset = "0x2F8E1A0", Length = "0x1C")]
		get
		{
			PlatformSettings platformSettings = Instance;
			if ((object)platformSettings != null)
			{
				return platformSettings.ovrUseStandalonePlatform;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x2F921BC", Offset = "0x2F8E1BC", Length = "0x24")]
		set
		{
			PlatformSettings platformSettings = Instance;
			platformSettings.ovrUseStandalonePlatform = value;
		}
	}

	[Token(Token = "0x17000021")]
	public static bool UseMobileAppIDInEditor
	{
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x2F921E0", Offset = "0x2F8E1E0", Length = "0x1C")]
		get
		{
			PlatformSettings platformSettings = Instance;
			if ((object)platformSettings != null)
			{
				return platformSettings.ovrUseMobileAppIDInEditor;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x2F921FC", Offset = "0x2F8E1FC", Length = "0x24")]
		set
		{
			PlatformSettings platformSettings = Instance;
			platformSettings.ovrUseMobileAppIDInEditor = value;
		}
	}

	[Token(Token = "0x17000022")]
	public static PlatformSettings Instance
	{
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x2F9200C", Offset = "0x2F8E00C", Length = "0x130")]
		get
		{
			// not recovered: Method not found @3AE3AF8
			PlatformSettings result = default;
			return result;
		}
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x2F92220", Offset = "0x2F8E220", Length = "0x58")]
		set
		{
			// not recovered: Unmanaged memory load: [3CF4308]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x2F92278", Offset = "0x2F8E278", Length = "0x70")]
	public PlatformSettings()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 24;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 32;
		obj3 = obj;
		// not recovered: Method not found @1833880
		ovrUseStandalonePlatform = true;
		base._002Ector();
	}
}
