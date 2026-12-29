using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200023D")]
public class DeloadifySettings : ScriptableObject
{
	[Token(Token = "0x40017C0")]
	public const string FileName = "DeloadifySettings";

	[Token(Token = "0x40017C1")]
	[FieldOffset(Offset = "0x18")]
	public string serverUrl;

	[Token(Token = "0x40017C2")]
	[FieldOffset(Offset = "0x20")]
	public string metaAppId;

	[Token(Token = "0x40017C3")]
	[FieldOffset(Offset = "0x28")]
	public string answerKey;

	[Token(Token = "0x40017C4")]
	[FieldOffset(Offset = "0x30")]
	public bool lockByCode;

	[Token(Token = "0x40017C5")]
	private static DeloadifySettings loaded;

	[Token(Token = "0x60012BA")]
	[Address(RVA = "0x1A6E200", Offset = "0x1A6A200", Length = "0xDC")]
	public static DeloadifySettings Load()
	{
		// not recovered: Unmanaged memory load: [3CD8730]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj3 = 0;
		if ((Object)obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD8740]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD8738]
			object obj5 = 0;
			// not recovered: Method not found @1FC30BC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v84 @ X8_v10+98]
			object obj7 = 0;
			object obj8 = default;
			obj7 = obj8;
			object obj9 = obj;
			// not recovered: Method not found @1833880
		}
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		return (DeloadifySettings)0;
	}

	[Token(Token = "0x60012BB")]
	[Address(RVA = "0x1A6E2DC", Offset = "0x1A6A2DC", Length = "0x78")]
	public DeloadifySettings()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 24;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 32;
		obj3 = obj;
		// not recovered: Method not found @1833880
		object obj4 = this + 40;
		obj4 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
