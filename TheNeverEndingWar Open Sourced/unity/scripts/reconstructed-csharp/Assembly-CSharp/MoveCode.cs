using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x20000A4")]
public class MoveCode : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40005B2")]
	private static MoveCode _0024XssoEA;

	[Token(Token = "0x40005B3")]
	private const string _0024UwtgZd = "monkeehh:move";

	[Token(Token = "0x40005B4")]
	private const string _0024OthyNu = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

	[Token(Token = "0x40005B5")]
	private const string _0024CLomAz = "TAG";

	[Token(Token = "0x40005B6")]
	private const string _0024PKGcWB = "N";

	[Token(Token = "0x40005B7")]
	private const string _0024KQrmvF = "D";

	[Token(Token = "0x40005B8")]
	private const int _0024CtmZtt = 240;

	[Token(Token = "0x40005B9")]
	public const int _0024BsNqkG = 8;

	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x20")]
	public float lasts;

	[CompilerGenerated]
	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x28")]
	private string _0024UxCHgP;

	[CompilerGenerated]
	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x30")]
	private string _0024KfOwre;

	[Token(Token = "0x40005BD")]
	[FieldOffset(Offset = "0x38")]
	private string _0024QzIjEE;

	[Token(Token = "0x40005BE")]
	[FieldOffset(Offset = "0x40")]
	private string _0024RGVZJj;

	[Token(Token = "0x40005BF")]
	[FieldOffset(Offset = "0x48")]
	private float _0024DtqSlm;

	[Token(Token = "0x40005C0")]
	[FieldOffset(Offset = "0x4C")]
	private bool _0024ivprAU;

	[Token(Token = "0x40005C1")]
	[FieldOffset(Offset = "0x50")]
	private float _0024utWHEK;

	[Token(Token = "0x40005C2")]
	[FieldOffset(Offset = "0x54")]
	private float _0024hXFeHW;

	[Token(Token = "0x1700009B")]
	public static MoveCode _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x1AA5DA0", Offset = "0x1AA1DA0", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD98B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (MoveCode)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600043D")]
		[Address(RVA = "0x1AA5DE8", Offset = "0x1AA1DE8", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD98B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700009C")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x1AA5E40", Offset = "0x1AA1E40", Length = "0x8")]
		get
		{
			return _0024UxCHgP;
		}
		[CompilerGenerated]
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x1AA5E48", Offset = "0x1AA1E48", Length = "0x8")]
		private set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700009D")]
	public string _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000440")]
		[Address(RVA = "0x1AA5E50", Offset = "0x1AA1E50", Length = "0x8")]
		get
		{
			return _0024KfOwre;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1AA5E58", Offset = "0x1AA1E58", Length = "0x8")]
		private set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700009E")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x1AA5E60", Offset = "0x1AA1E60", Length = "0x30")]
		get
		{
			float unscaledTime = Time.unscaledTime;
			float num = _0024DtqSlm - unscaledTime;
			if (num < 0f)
			{
				num = 0f;
			}
			return num;
		}
	}

	[Token(Token = "0x1700009F")]
	private static LobbyInterface _0024RDPaOs
	{
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x1AA5E90", Offset = "0x1AA1E90", Length = "0x78")]
		get
		{
			LobbyInterface instance = (LobbyInterface)(object)EOSManager.Instance;
			if ((object)instance != null)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				if (instance2 != null)
				{
					return instance2.GetEOSLobbyInterface();
				}
				return (LobbyInterface)(object)new NullReferenceException();
			}
			return instance;
		}
	}

	[Token(Token = "0x170000A0")]
	private static ProductUserId _0024yOjqiO
	{
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x1AA5F08", Offset = "0x1AA1F08", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			ProductUserId result = null;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v11+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 == null)
				{
					return (ProductUserId)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v73 @ X8_v13+90]
				result = (ProductUserId)0;
			}
			return result;
		}
	}

	[Token(Token = "0x6000445")]
	[Address(RVA = "0x1AA5FD4", Offset = "0x1AA1FD4", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD98B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000446")]
	[Address(RVA = "0x1AA602C", Offset = "0x1AA202C", Length = "0x114")]
	private void Update()
	{
		if (~(_0024ivprAU ? 1u : 0u) == 0)
		{
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime - _0024utWHEK;
			if ((double)num > 20.0)
			{
				// not recovered: Unmanaged memory load: [3CD98C0]
				object _ = 0;
				_0024ivprAU = false;
				_0024vEQVwn((string)_, _2: false);
			}
		}
		string text = _0024UxCHgP;
		if (text._stringLength >= 1)
		{
			float unscaledTime2 = Time.unscaledTime;
			if (unscaledTime2 > _0024DtqSlm)
			{
				_0024ShBhFx();
			}
		}
		object obj = this + 48;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v126 @ X8_v8+10]
		if ((nint)0 >= (nint)1 && _0024hXFeHW > 0f)
		{
			float unscaledTime3 = Time.unscaledTime;
			if (unscaledTime3 > _0024hXFeHW)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj3 = 0;
				obj = obj3;
				// not recovered: Method not found @1833880
			}
		}
	}

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x1AA6404", Offset = "0x1AA2404", Length = "0x4")]
	private void OnApplicationQuit()
	{
		_0024ShBhFx();
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1AA6140", Offset = "0x1AA2140", Length = "0xF0")]
	private void _0024vEQVwn(string _1, bool _2, float _3 = 12f)
	{
		// not recovered: Unmanaged memory load: [3CD95E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7290]
		object obj2 = 0;
		bool flag = !_2;
		object obj3 = !flag;
		object obj4 = ~obj3;
		object obj5;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD98C8]
			obj5 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD98D0]
			obj5 = 0;
		}
		string text = (string)obj + (string)obj5 + _1 + (string)obj2;
		object obj6 = this + 48;
		obj6 = text;
		// not recovered: Method not found @1833880
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + _3;
	}

	[Token(Token = "0x6000449")]
	[Address(RVA = "0x1AA6408", Offset = "0x1AA2408", Length = "0x90")]
	private bool _0024bfoQrI()
	{
		bool flag = (byte)(~(_0024ivprAU ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			ProductUserId productUserId = _0024yOjqiO;
			if (productUserId != null)
			{
				LobbyInterface lobbyInterface = _0024RDPaOs;
				if (lobbyInterface != null)
				{
					return true;
				}
			}
			// not recovered: Unmanaged memory load: [3CD98F0]
			object _ = 0;
			_0024vEQVwn((string)_, _2: false);
		}
		return false;
	}

	[Token(Token = "0x600044A")]
	[Address(RVA = "0x1AA6498", Offset = "0x1AA2498", Length = "0x9C")]
	private void _0024LNqZGD(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD98F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7290]
		object obj2 = 0;
		_0024ivprAU = true;
		float unscaledTime = Time.unscaledTime;
		_0024utWHEK = unscaledTime;
		string text = (string)obj + _1 + (string)obj2;
		object obj3 = this + 48;
		obj3 = text;
		// not recovered: Method not found @1833880
		_ = 0;
	}

	[Token(Token = "0x600044B")]
	[Address(RVA = "0x1AA6534", Offset = "0x1AA2534", Length = "0x258")]
	private unsafe static void _0024NsXMHZ(string _1, out byte[] _2, out string _3)
	{
		Encoding aSCII = Encoding.ASCII;
		object obj3 = default;
		OutOfMemoryException ex = default;
		object obj4 = default;
		Rfc2898DeriveBytes rfc2898DeriveBytes2 = default;
		nint num2 = default;
		ref byte[] reference2;
		int num4;
		string text2;
		ref string reference;
		nint num;
		if (aSCII != null)
		{
			// not recovered: Unmanaged memory load: [3CD9908]
			object obj = 0;
			num = (nint)aSCII;
			// not recovered: Unmanaged memory load: [3CD9900]
			object obj2 = 0;
			// not recovered: Indirect call: [v226 @ X9_v1 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			byte[] array = default;
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(_1, array, 2000);
			bool flag = rfc2898DeriveBytes == null;
			obj3 = 0;
			ex = null;
			obj4 = (object)(&rfc2898DeriveBytes2);
			rfc2898DeriveBytes2 = rfc2898DeriveBytes;
			object obj5 = 0;
			num2 = 2000;
			reference = ref *(string*)array;
			reference2 = ref *(byte[]*)_1;
			if (!flag)
			{
				nint num3 = (nint)rfc2898DeriveBytes;
				// not recovered: Unmanaged memory load: [v165 @ X8_v22 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+180]
				num = 0;
				// not recovered: Unmanaged memory load: [v165 @ X8_v22 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+188]
				reference = ref *(string*)null;
				// not recovered: Indirect call: [v165 @ X8_v22 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+180] (should have been resolved before IL gen)
				string text = default;
				ref byte[] reference3 = ref *(byte[]*)text;
				// not recovered: Method not found @1833880
				bool flag2 = rfc2898DeriveBytes == null;
				obj3 = 0;
				ex = null;
				obj4 = (object)(&rfc2898DeriveBytes2);
				rfc2898DeriveBytes2 = rfc2898DeriveBytes;
				obj5 = 0;
				num4 = 2000;
				text2 = text;
				if (!flag2)
				{
					nint num5 = (nint)rfc2898DeriveBytes;
					// not recovered: Unmanaged memory load: [v234 @ X8_v23 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+180]
					num = 0;
					// not recovered: Unmanaged memory load: [v234 @ X8_v23 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+188]
					reference = ref *(string*)null;
					// not recovered: Indirect call: [v234 @ X8_v23 (Il2CppClass<System.Security.Cryptography.Rfc2898DeriveBytes>)+180] (should have been resolved before IL gen)
					byte[] inArray = default;
					string text3 = Convert.ToBase64String(inArray);
					ref string reference4 = ref *(string*)text3;
					// not recovered: Method not found @1833880
					obj3 = 0;
					ex = null;
					obj4 = (object)(&rfc2898DeriveBytes2);
					obj5 = 0;
					num2 = 2000;
					text2 = text3;
					goto IL_01d4;
				}
				goto IL_0391;
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			rfc2898DeriveBytes2 = null;
			reference = ref _3;
			reference2 = ref _2;
		}
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0364;
		IL_0364:
		OutOfMemoryException ex4 = new OutOfMemoryException();
		num4 = (int)num2;
		goto IL_037a;
		IL_0463:
		bool flag3 = ex == null;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			goto IL_0364;
		}
		bool flag4 = obj3 == null;
		object obj7 = !flag4;
		num4 = (int)num2;
		ex4 = ex;
		if (obj7 == null)
		{
			return;
		}
		goto IL_037a;
		IL_0391:
		NullReferenceException ex5 = new NullReferenceException();
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			num2 = num4;
		}
		else
		{
			if ((nint)text2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj8 = default;
			ex = (OutOfMemoryException)obj8;
			num2 = num4;
		}
		goto IL_01d4;
		IL_04af:
		// not recovered: Unmanaged memory load: [v396 @ X0_v27+8]
		reference2 = ref *(byte[]*)null;
		// not recovered: Indirect call: [v396 @ X0_v27] (should have been resolved before IL gen)
		goto IL_0463;
		IL_02b5:
		// not recovered: Method not found @186D9C8
		reference = ref *(string*)null;
		goto IL_04af;
		IL_01d4:
		object obj9 = obj4;
		bool flag5 = obj4 == null;
		reference2 = ref *(byte[]*)text2;
		if (flag5)
		{
			goto IL_0463;
		}
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v308 @ X8_v13+126]
		num = 0;
		// not recovered: Unmanaged memory load: [v308 @ X8_v13+126]
		if ((nint)0 == 0)
		{
			goto IL_02b5;
		}
		// not recovered: Unmanaged memory load: [v308 @ X8_v13+90]
		object obj12 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v375 @ X10_v12-8]
			if (0 == (nint)obj11)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v308 @ X8_v13+126]
			num = -1;
			obj11 = obj12 + 16;
			bool flag6 = num != 1;
			obj12 = obj11;
			if (flag6)
			{
				continue;
			}
			goto IL_02b5;
		}
		num = (nint)obj12;
		object obj13 = obj10 + obj12;
		object obj14 = obj13 + 304;
		obj11 = obj12;
		goto IL_04af;
		IL_037a:
		// not recovered: Method not found @186C100
		text2 = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
		goto IL_0391;
	}

	[Token(Token = "0x600044C")]
	[Address(RVA = "0x1AA678C", Offset = "0x1AA278C", Length = "0x408")]
	private unsafe static byte[] _0024KiXkhb(byte[] _1, byte[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj = 0;
		Aes aes = Aes.Create();
		object obj2 = default;
		nint num2 = default;
		object obj3;
		object obj4;
		OutOfMemoryException ex;
		byte[] array = default;
		object obj5 = default;
		NullReferenceException ex2 = default;
		object obj6 = default;
		object obj7 = default;
		object obj9 = default;
		object obj11 = default;
		if (aes != null)
		{
			nint num = (nint)aes;
			// not recovered: Unmanaged memory load: [v68 @ X8_v36 (Il2CppClass<System.Security.Cryptography.Aes>)+1F0]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [v68 @ X8_v36 (Il2CppClass<System.Security.Cryptography.Aes>)+1F8]
			num2 = 0;
			// not recovered: Indirect call: [v68 @ X8_v36 (Il2CppClass<System.Security.Cryptography.Aes>)+1F0] (should have been resolved before IL gen)
			bool flag = aes == null;
			obj3 = 0;
			obj4 = 0;
			ex = null;
			if (flag)
			{
				goto IL_07ba;
			}
			nint num3 = (nint)aes;
			// not recovered: Unmanaged memory load: [v76 @ X8_v37 (Il2CppClass<System.Security.Cryptography.Aes>)+2C8]
			array = (byte[])0;
			// not recovered: Unmanaged memory load: [v76 @ X8_v37 (Il2CppClass<System.Security.Cryptography.Aes>)+2C0]
			obj2 = 0;
			// not recovered: Indirect call: [v76 @ X8_v37 (Il2CppClass<System.Security.Cryptography.Aes>)+2C0] (should have been resolved before IL gen)
			bool flag2 = aes == null;
			obj3 = 0;
			obj4 = 0;
			ex = null;
			if (flag2)
			{
				goto IL_07c8;
			}
			nint num4 = (nint)aes;
			// not recovered: Unmanaged memory load: [v215 @ X8_v38 (Il2CppClass<System.Security.Cryptography.Aes>)+278]
			array = (byte[])0;
			// not recovered: Unmanaged memory load: [v215 @ X8_v38 (Il2CppClass<System.Security.Cryptography.Aes>)+270]
			obj2 = 0;
			// not recovered: Indirect call: [v215 @ X8_v38 (Il2CppClass<System.Security.Cryptography.Aes>)+270] (should have been resolved before IL gen)
			bool flag3 = _1 == null;
			obj5 = 0;
			ex2 = null;
			obj6 = (object)(&obj3);
			obj3 = obj7;
			obj4 = 0;
			ex = null;
			if (flag3)
			{
				goto IL_07d6;
			}
			bool flag4 = obj7 == null;
			obj5 = 0;
			ex2 = null;
			obj6 = (object)(&obj3);
			obj3 = obj7;
			obj4 = 0;
			ex = null;
			if (flag4)
			{
				goto IL_07e4;
			}
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [3CD9070]
			obj9 = 0;
			// not recovered: Unmanaged memory load: [v291 @ X8_v40+126]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [v291 @ X8_v40+126]
			if ((nint)0 == 0)
			{
				goto IL_027f;
			}
			// not recovered: Unmanaged memory load: [v291 @ X8_v40+90]
			object obj10 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v425 @ X10_v33-8]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v425 @ X10_v33-8]
				if (0 == (nint)obj9)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v291 @ X8_v40+126]
				obj2 = -1;
				obj9 = obj10 + 16;
				bool flag5 = (nint)obj2 != 1;
				obj10 = obj9;
				if (flag5)
				{
					continue;
				}
				goto IL_027f;
			}
			obj2 = obj10 + 4;
			object obj12 = obj8 + obj2;
			object obj13 = obj12 + 304;
			obj9 = obj10;
			goto IL_0a22;
		}
		NullReferenceException ex3 = new NullReferenceException();
		obj3 = 0;
		obj4 = 0;
		ex = null;
		goto IL_079d;
		IL_0b00:
		// not recovered: Unmanaged memory load: [v774 @ X0_v60+8]
		array = (byte[])0;
		// not recovered: Indirect call: [v774 @ X0_v60] (should have been resolved before IL gen)
		goto IL_0a9c;
		IL_04f2:
		// not recovered: Method not found @186D9C8
		Array array2 = null;
		goto IL_0b00;
		IL_0a9c:
		bool flag6 = ex2 == null;
		object obj14 = !flag6;
		num2 = (nint)array2;
		if (obj14 != null)
		{
			goto IL_07f2;
		}
		bool flag7 = obj5 == null;
		object obj15 = !flag7;
		object obj16 = obj11;
		object obj18 = default;
		object obj17 = obj18;
		int num6 = default;
		int num5 = num6;
		int num8 = default;
		int num7 = num8;
		object obj19 = obj9;
		object obj20 = obj5;
		NullReferenceException ex4 = ex2;
		byte[] array3 = array;
		object obj21 = obj2;
		object obj22 = obj4;
		OutOfMemoryException ex5 = ex;
		num2 = (nint)array2;
		NullReferenceException ex6 = ex2;
		if (obj15 == null)
		{
			goto IL_05c6;
		}
		goto IL_080e;
		IL_079d:
		OutOfMemoryException ex7 = new OutOfMemoryException();
		goto IL_07ab;
		IL_05c6:
		object obj24 = default;
		object obj23 = (object)(&obj24);
		object obj25 = obj23;
		bool flag8 = obj23 == null;
		num2 = (nint)array2;
		if (flag8)
		{
			goto IL_0b1f;
		}
		object obj26 = obj25;
		// not recovered: Unmanaged memory load: [v777 @ X8_v24+126]
		obj21 = 0;
		// not recovered: Unmanaged memory load: [v777 @ X8_v24+126]
		if ((nint)0 == 0)
		{
			goto IL_069f;
		}
		// not recovered: Unmanaged memory load: [v777 @ X8_v24+90]
		object obj27 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v847 @ X10_v17-8]
			obj16 = 0;
			// not recovered: Unmanaged memory load: [v847 @ X10_v17-8]
			if (0 == (nint)obj)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v777 @ X8_v24+126]
			obj21 = -1;
			obj19 = obj27 + 16;
			bool flag9 = (nint)obj21 != 1;
			obj27 = obj19;
			if (flag9)
			{
				continue;
			}
			goto IL_069f;
		}
		obj21 = obj27;
		object obj28 = obj26 + obj27;
		object obj29 = obj28 + 304;
		obj19 = obj27;
		num2 = (nint)array2;
		goto IL_0bd3;
		IL_07ab:
		// not recovered: Method not found @186C100
		goto IL_07ba;
		IL_07c8:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_07d6;
		IL_07e4:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_07f2;
		IL_07d6:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_07e4;
		IL_0b1f:
		bool flag10 = ex5 == null;
		object obj30 = !flag10;
		obj11 = obj16;
		obj18 = obj17;
		num6 = num5;
		num8 = num7;
		obj9 = obj19;
		obj5 = obj20;
		ex2 = ex4;
		array = array3;
		obj2 = obj21;
		obj4 = obj22;
		ex = ex5;
		if (obj30 != null)
		{
			goto IL_079d;
		}
		bool flag11 = obj22 == null;
		object obj31 = !flag11;
		obj11 = obj16;
		obj18 = obj17;
		num6 = num5;
		num8 = num7;
		obj9 = obj19;
		obj5 = obj20;
		ex2 = ex4;
		array = array3;
		obj2 = obj21;
		obj4 = obj22;
		ex = ex5;
		ex7 = ex5;
		Array result;
		if (obj31 == null)
		{
			return (byte[])result;
		}
		goto IL_07ab;
		IL_027f:
		// not recovered: Method not found @186D9C8
		goto IL_0a22;
		IL_0a22:
		// not recovered: Unmanaged memory load: [v492 @ X0_v71+8]
		num6 = 0;
		// not recovered: Indirect call: [v492 @ X0_v71] (should have been resolved before IL gen)
		Array array4 = default;
		bool flag12 = array4 == null;
		num8 = _1.Length;
		obj5 = 0;
		ex2 = null;
		obj6 = (object)(&obj3);
		obj3 = obj7;
		array = _1;
		num2 = unchecked((nint)null);
		obj4 = 0;
		ex = null;
		if (flag12)
		{
			goto IL_0800;
		}
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj32 = 0;
		// not recovered: Unmanaged memory load: [v476 @ X0_v73 (System.Array)+18]
		obj2 = 0;
		// not recovered: Unmanaged memory load: [v476 @ X0_v73 (System.Array)+18]
		array = (byte[])((nint)0 + (nint)16);
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool flag13 = aes == null;
		num8 = _1.Length;
		obj5 = 0;
		ex2 = null;
		obj6 = (object)(&obj3);
		obj3 = obj7;
		array2 = null;
		obj4 = 0;
		ex = null;
		int num10;
		if (!flag13)
		{
			nint num9 = (nint)aes;
			// not recovered: Unmanaged memory load: [v566 @ X8_v45 (Il2CppClass<System.Security.Cryptography.Aes>)+1C0]
			obj2 = 0;
			// not recovered: Indirect call: [v566 @ X8_v45 (Il2CppClass<System.Security.Cryptography.Aes>)+1C0] (should have been resolved before IL gen)
			Array src = default;
			Array array5 = default;
			Buffer.BlockCopy(src, 0, array5, 0, 16);
			// not recovered: Unmanaged memory load: [v476 @ X0_v73 (System.Array)+18]
			num6 = 0;
			// not recovered: Unmanaged memory load: [v476 @ X0_v73 (System.Array)+18]
			Buffer.BlockCopy(array4, 0, array5, 16, 0);
			obj18 = 0;
			num8 = 16;
			obj5 = 0;
			ex2 = null;
			obj6 = (object)(&obj3);
			num10 = 0;
			array2 = array5;
			obj4 = 0;
			ex = null;
			result = array5;
			goto IL_0421;
		}
		goto IL_0825;
		IL_07ba:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_07c8;
		IL_069f:
		// not recovered: Method not found @186D9C8
		num2 = unchecked((nint)null);
		goto IL_0bd3;
		IL_0421:
		object obj33 = obj6;
		bool flag14 = obj6 == null;
		array = (byte[])num10;
		if (flag14)
		{
			goto IL_0a9c;
		}
		object obj34 = obj33;
		// not recovered: Unmanaged memory load: [v647 @ X8_v32+126]
		obj2 = 0;
		// not recovered: Unmanaged memory load: [v647 @ X8_v32+126]
		if ((nint)0 == 0)
		{
			goto IL_04f2;
		}
		// not recovered: Unmanaged memory load: [v647 @ X8_v32+90]
		object obj35 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v714 @ X10_v25-8]
			obj11 = 0;
			// not recovered: Unmanaged memory load: [v714 @ X10_v25-8]
			if (0 == (nint)obj)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v647 @ X8_v32+126]
			obj2 = -1;
			obj9 = obj35 + 16;
			bool flag15 = (nint)obj2 != 1;
			obj35 = obj9;
			if (flag15)
			{
				continue;
			}
			goto IL_04f2;
		}
		obj2 = obj35;
		object obj36 = obj34 + obj35;
		object obj37 = obj36 + 304;
		obj9 = obj35;
		goto IL_0b00;
		IL_07f2:
		OutOfMemoryException ex12 = new OutOfMemoryException();
		goto IL_0800;
		IL_0800:
		ex6 = new NullReferenceException();
		goto IL_080e;
		IL_080e:
		// not recovered: Method not found @186C100
		array2 = (Array)num2;
		goto IL_0825;
		IL_0825:
		NullReferenceException ex13 = new NullReferenceException();
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
		}
		else
		{
			if ((nint)array != 1)
			{
				// not recovered: Method not found @15D4AE8
				if ((nint)array == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj16 = obj11;
					obj17 = obj18;
					num5 = num6;
					num7 = num8;
					obj19 = obj9;
					obj20 = obj5;
					ex4 = ex2;
					array3 = array;
					obj21 = obj2;
					obj22 = 1;
					ex5 = ex;
					result = null;
				}
				else
				{
					if ((nint)array != 1)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						byte[] result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj16 = obj11;
					obj17 = obj18;
					num5 = num6;
					num7 = num8;
					obj19 = obj9;
					obj20 = obj5;
					ex4 = ex2;
					array3 = array;
					obj21 = obj2;
					obj22 = obj4;
					object obj38 = default;
					ex5 = (OutOfMemoryException)obj38;
					result = null;
				}
				goto IL_05c6;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj39 = default;
			ex2 = (NullReferenceException)obj39;
		}
		num10 = (int)array;
		result = null;
		goto IL_0421;
		IL_0bd3:
		// not recovered: Unmanaged memory load: [v870 @ X0_v51+8]
		array3 = (byte[])0;
		// not recovered: Indirect call: [v870 @ X0_v51] (should have been resolved before IL gen)
		goto IL_0b1f;
	}

	[Token(Token = "0x600044D")]
	[Address(RVA = "0x1AA6B94", Offset = "0x1AA2B94", Length = "0x3C0")]
	private unsafe static byte[] _0024axKvGT(byte[] _1, byte[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj2 = 0;
		Aes aes = Aes.Create();
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		Buffer.BlockCopy(_1, 0, array, 0, 16);
		object obj3 = default;
		bool flag = obj3 == null;
		object obj4 = 0;
		int num = 16;
		int num2 = 0;
		Array array2 = array;
		int num3 = 0;
		object obj5 = 0;
		OutOfMemoryException ex = null;
		if (flag)
		{
			goto IL_06b0;
		}
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v81 @ X8_v34+1F0]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v34+1F8]
		array2 = (Array)0;
		// not recovered: Indirect call: [v81 @ X8_v34+1F0] (should have been resolved before IL gen)
		bool flag2 = obj3 == null;
		obj4 = 0;
		num = 16;
		num2 = 0;
		num3 = (int)_2;
		obj5 = 0;
		ex = null;
		if (flag2)
		{
			goto IL_06be;
		}
		object obj8 = obj3;
		// not recovered: Unmanaged memory load: [v160 @ X8_v35+1D0]
		obj7 = 0;
		// not recovered: Unmanaged memory load: [v160 @ X8_v35+1D8]
		array2 = (Array)0;
		// not recovered: Indirect call: [v160 @ X8_v35+1D0] (should have been resolved before IL gen)
		bool flag3 = obj3 == null;
		obj4 = 0;
		num = 16;
		num2 = 0;
		num3 = (int)array;
		obj5 = 0;
		ex = null;
		if (flag3)
		{
			goto IL_06cc;
		}
		object obj9 = obj3;
		// not recovered: Unmanaged memory load: [v196 @ X8_v36+298]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v196 @ X8_v36+290]
		obj7 = 0;
		// not recovered: Indirect call: [v196 @ X8_v36+290] (should have been resolved before IL gen)
		bool flag4 = _1 == null;
		object obj10 = 0;
		OutOfMemoryException ex2 = null;
		object obj11 = (object)(&obj4);
		object obj12 = default;
		obj4 = obj12;
		num = 16;
		num2 = 0;
		obj5 = 0;
		ex = null;
		if (flag4)
		{
			goto IL_06da;
		}
		bool flag5 = obj12 == null;
		obj10 = 0;
		ex2 = null;
		obj11 = (object)(&obj4);
		obj4 = obj12;
		num = 16;
		num2 = 0;
		obj5 = 0;
		ex = null;
		if (flag5)
		{
			goto IL_06e8;
		}
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [3CD9070]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v267 @ X8_v38+126]
		obj7 = 0;
		// not recovered: Unmanaged memory load: [v267 @ X8_v38+126]
		if ((nint)0 == 0)
		{
			goto IL_033c;
		}
		// not recovered: Unmanaged memory load: [v267 @ X8_v38+90]
		object obj15 = (nint)0 + (nint)8;
		object obj16 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v398 @ X10_v30-8]
			obj16 = 0;
			// not recovered: Unmanaged memory load: [v398 @ X10_v30-8]
			if (0 == (nint)obj14)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v267 @ X8_v38+126]
			obj7 = -1;
			obj14 = obj15 + 16;
			bool flag6 = (nint)obj7 != 1;
			obj15 = obj14;
			if (flag6)
			{
				continue;
			}
			goto IL_033c;
		}
		obj7 = obj15 + 4;
		object obj17 = obj13 + obj7;
		object obj18 = obj17 + 304;
		obj14 = obj15;
		goto IL_0912;
		IL_0425:
		// not recovered: Method not found @186D9C8
		array2 = null;
		goto IL_09b2;
		IL_09b2:
		// not recovered: Unmanaged memory load: [v660 @ X0_v13+8]
		num3 = 0;
		// not recovered: Indirect call: [v660 @ X0_v13] (should have been resolved before IL gen)
		goto IL_0ab0;
		IL_0ab0:
		bool flag7 = ex2 == null;
		object obj19 = !flag7;
		if (obj19 != null)
		{
			goto IL_06f6;
		}
		bool flag8 = obj10 == null;
		object obj20 = !flag8;
		object obj21 = obj16;
		object obj22 = obj14;
		object obj23 = obj10;
		OutOfMemoryException ex3 = ex2;
		object obj24 = obj7;
		int num4 = num;
		int num5 = num2;
		Array array3 = array2;
		int num6 = num3;
		object obj25 = obj5;
		OutOfMemoryException ex4 = ex;
		OutOfMemoryException ex5 = ex2;
		if (obj20 == null)
		{
			goto IL_04f1;
		}
		goto IL_0704;
		IL_06f6:
		ex5 = new OutOfMemoryException();
		goto IL_0704;
		IL_04f1:
		object obj26 = (object)(&obj3);
		object obj27 = obj26;
		if (obj26 == null)
		{
			goto IL_09d1;
		}
		object obj28 = obj27;
		// not recovered: Unmanaged memory load: [v663 @ X8_v30+126]
		obj24 = 0;
		// not recovered: Unmanaged memory load: [v663 @ X8_v30+126]
		if ((nint)0 == 0)
		{
			goto IL_05c2;
		}
		// not recovered: Unmanaged memory load: [v663 @ X8_v30+90]
		object obj29 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v733 @ X10_v22-8]
			obj21 = 0;
			// not recovered: Unmanaged memory load: [v733 @ X10_v22-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v663 @ X8_v30+126]
			obj24 = -1;
			obj22 = obj29 + 16;
			bool flag9 = (nint)obj24 != 1;
			obj29 = obj22;
			if (flag9)
			{
				continue;
			}
			goto IL_05c2;
		}
		obj24 = obj29;
		object obj30 = obj28 + obj29;
		object obj31 = obj30 + 304;
		obj22 = obj29;
		goto IL_0a2d;
		IL_0704:
		// not recovered: Method not found @186C100
		byte[] result;
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj10 = 1;
		}
		else
		{
			if (num3 != 1)
			{
				// not recovered: Method not found @15D4AE8
				if (num3 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj21 = obj16;
					obj22 = obj14;
					obj23 = obj10;
					ex3 = ex2;
					obj24 = obj7;
					num4 = num;
					num5 = num2;
					array3 = array2;
					num6 = num3;
					obj25 = 1;
					ex4 = ex;
					result = null;
				}
				else
				{
					if (num3 != 1)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						byte[] result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj21 = obj16;
					obj22 = obj14;
					obj23 = obj10;
					ex3 = ex2;
					obj24 = obj7;
					num4 = num;
					num5 = num2;
					array3 = array2;
					num6 = num3;
					obj25 = obj5;
					object obj32 = default;
					ex4 = (OutOfMemoryException)obj32;
					result = null;
				}
				goto IL_04f1;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj33 = default;
			ex2 = (OutOfMemoryException)obj33;
		}
		byte[] array4 = (byte[])num3;
		result = null;
		goto IL_0a5b;
		IL_05c2:
		// not recovered: Method not found @186D9C8
		array3 = null;
		goto IL_0a2d;
		IL_09d1:
		bool flag10 = ex4 == null;
		object obj34 = !flag10;
		if (obj34 == null)
		{
			bool flag11 = obj25 == null;
			object obj35 = !flag11;
			OutOfMemoryException ex6 = ex4;
			if (obj35 == null)
			{
				return result;
			}
		}
		else
		{
			OutOfMemoryException ex6 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		obj16 = obj21;
		obj14 = obj22;
		obj10 = obj23;
		ex2 = ex3;
		obj7 = obj24;
		num = num4;
		num2 = num5;
		array2 = array3;
		num3 = num6;
		obj5 = obj25;
		ex = ex4;
		goto IL_06b0;
		IL_0a2d:
		// not recovered: Unmanaged memory load: [v758 @ X0_v60+8]
		num6 = 0;
		// not recovered: Indirect call: [v758 @ X0_v60] (should have been resolved before IL gen)
		goto IL_09d1;
		IL_033c:
		// not recovered: Method not found @186D9C8
		goto IL_0912;
		IL_0912:
		// not recovered: Unmanaged memory load: [v458 @ X0_v71+8]
		num = 0;
		num2 = _1.Length - 16;
		// not recovered: Indirect call: [v458 @ X0_v71] (should have been resolved before IL gen)
		obj10 = 0;
		ex2 = null;
		obj11 = (object)(&obj4);
		array2 = (Array)16;
		array4 = _1;
		obj5 = 0;
		ex = null;
		byte[] array5 = default;
		result = array5;
		goto IL_0a5b;
		IL_0a5b:
		object obj36 = obj11;
		bool flag12 = obj11 == null;
		num3 = (int)array4;
		if (!flag12)
		{
			object obj37 = obj36;
			// not recovered: Unmanaged memory load: [v514 @ X8_v9+126]
			obj7 = 0;
			// not recovered: Unmanaged memory load: [v514 @ X8_v9+126]
			if ((nint)0 == 0)
			{
				goto IL_0425;
			}
			// not recovered: Unmanaged memory load: [v514 @ X8_v9+90]
			object obj38 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v597 @ X10_v7-8]
				obj16 = 0;
				// not recovered: Unmanaged memory load: [v597 @ X10_v7-8]
				if (0 == (nint)obj2)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v514 @ X8_v9+126]
				obj7 = -1;
				obj14 = obj38 + 16;
				bool flag13 = (nint)obj7 != 1;
				obj38 = obj14;
				if (flag13)
				{
					continue;
				}
				goto IL_0425;
			}
			obj7 = obj38;
			object obj39 = obj37 + obj38;
			object obj40 = obj39 + 304;
			obj14 = obj38;
			goto IL_09b2;
		}
		goto IL_0ab0;
		IL_06be:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_06cc;
		IL_06cc:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_06da;
		IL_06da:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_06e8;
		IL_06e8:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_06f6;
		IL_06b0:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_06be;
	}

	[Token(Token = "0x600044E")]
	[Address(RVA = "0x1AA6F54", Offset = "0x1AA2F54", Length = "0xB4")]
	public static string _0024mttdYr(string _1, string _2, out string _3)
	{
		_0024NsXMHZ(_1, out var _, out _3);
		Encoding uTF = Encoding.UTF8;
		if (uTF != null)
		{
			nint num = (nint)uTF;
			// not recovered: Indirect call: [v48 @ X8_v3 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			byte[] _5 = default;
			byte[] inArray = _0024KiXkhb(_5, null);
			return Convert.ToBase64String(inArray);
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600044F")]
	[Address(RVA = "0x1AA7008", Offset = "0x1AA3008", Length = "0x134")]
	public unsafe static string _0024DEUleE(string _1, string _2)
	{
		_0024NsXMHZ(_1, out var _, out var _4);
		Encoding uTF = Encoding.UTF8;
		byte[] _5 = Convert.FromBase64String(_2);
		byte[] array = _0024axKvGT(_5, null);
		if (uTF != null)
		{
			nint num = (nint)uTF;
			// not recovered: Indirect call: [v62 @ X8_v11 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
			string result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		bool flag = (nint)array != 1;
		object obj = (object)(&_4);
		byte[] array2 = array;
		NullReferenceException ex2 = ex;
		if (!flag)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4;
			// not recovered: Method not found @1834088
			object obj6 = default;
			object obj5 = obj6 & 1;
			if (obj5 != null)
			{
				// not recovered: Method not found @3AE3D80
				return null;
			}
			// not recovered: Method not found @3AE3E10
			object obj7 = obj4;
			array2 = (byte[])(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			obj = 0;
			NullReferenceException ex3 = default;
			ex2 = ex3;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
	}

	[Token(Token = "0x6000450")]
	[Address(RVA = "0x1AA713C", Offset = "0x1AA313C", Length = "0x234")]
	private unsafe static string _0024cRfowH()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
		bool flag = randomNumberGenerator == null;
		int num = 8;
		object obj2 = 0;
		OutOfMemoryException ex = null;
		if (flag)
		{
			goto IL_0446;
		}
		nint num2 = (nint)randomNumberGenerator;
		// not recovered: Unmanaged memory load: [v60 @ X8_v28 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+190]
		int num3 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v28 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+198]
		object obj3 = 0;
		// not recovered: Indirect call: [v60 @ X8_v28 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+190] (should have been resolved before IL gen)
		int num4 = default;
		num = num4;
		obj2 = 0;
		ex = null;
		goto IL_0604;
		IL_042a:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0438;
		IL_0604:
		object obj5 = default;
		object obj4 = (object)(&obj5);
		object obj6 = obj4;
		if (obj4 == null)
		{
			goto IL_0545;
		}
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [3CD4D08]
		int num5 = 0;
		// not recovered: Unmanaged memory load: [v225 @ X8_v19+126]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v225 @ X8_v19+126]
		if ((nint)0 == 0)
		{
			goto IL_0116;
		}
		// not recovered: Unmanaged memory load: [v225 @ X8_v19+90]
		int num6 = (int)((nint)0 + (nint)8);
		while (true)
		{
			// not recovered: Unmanaged memory load: [v305 @ X10_v14 (System.Int32)-8]
			if ((nint)0 == ((int*)num5)->m_value)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v225 @ X8_v19+126]
			num3 = (int)(-1);
			num5 = num6 + 16;
			bool flag2 = num3 != 1;
			num6 = num5;
			if (flag2)
			{
				continue;
			}
			goto IL_0116;
		}
		num3 = ((int*)num6)->m_value;
		object obj8 = obj7 + ((int*)num6)->m_value;
		object obj9 = obj8 + 304;
		num5 = num6;
		goto IL_0596;
		IL_0446:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0454;
		IL_0438:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		goto IL_0446;
		IL_0454:
		OutOfMemoryException ex5 = new OutOfMemoryException();
		goto IL_0462;
		IL_03f6:
		StringBuilder stringBuilder;
		if (stringBuilder != null)
		{
			nint num7 = (nint)stringBuilder;
			// not recovered: Indirect call: [v447 @ X8_v14 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
			string result = default;
			return result;
		}
		goto IL_042a;
		IL_0462:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj10 = default;
			ex = (OutOfMemoryException)obj10;
		}
		goto IL_0604;
		IL_0116:
		// not recovered: Method not found @186D9C8
		obj3 = 0;
		goto IL_0596;
		IL_0596:
		// not recovered: Unmanaged memory load: [v327 @ X0_v23+8]
		num = 0;
		// not recovered: Indirect call: [v327 @ X0_v23] (should have been resolved before IL gen)
		goto IL_0545;
		IL_0545:
		bool flag3 = ex == null;
		object obj11 = !flag3;
		if (obj11 != null)
		{
			goto IL_0454;
		}
		bool flag4 = obj2 == null;
		object obj12 = !flag4;
		ex5 = ex;
		if (obj12 == null)
		{
			// not recovered: Unmanaged memory load: [3CD6F20]
			object obj13 = 0;
			stringBuilder = new StringBuilder(8);
			bool flag5 = num4 == 0;
			num = 8;
			obj3 = 0;
			if (flag5)
			{
				goto IL_042a;
			}
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Int32)+18]
			bool flag6 = (nint)0 < (nint)1;
			num = 8;
			obj3 = 0;
			if (flag6)
			{
				goto IL_03f6;
			}
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Int32)+18]
			object obj14 = 0 & 0xFFFFFFFFL;
			// not recovered: Unmanaged memory load: [3CD9910]
			object obj15 = 0;
			object obj16 = num4 + 32;
			object obj17 = 0;
			int num8 = num5;
			int num9 = 8;
			object obj18 = 0;
			int num10 = num3;
			while (true)
			{
				bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
				object obj19 = !flag7;
				object obj20 = obj17;
				num5 = num8;
				num = num9;
				obj3 = obj18;
				num3 = num10;
				if (obj19 != null)
				{
					break;
				}
				string text = (string)obj15;
				bool flag8 = obj15 == null;
				obj20 = obj17;
				num5 = num8;
				num = num9;
				obj3 = obj18;
				num3 = num10;
				if (!flag8)
				{
					num3 = text._stringLength;
					// not recovered: Unmanaged memory load: [v69 @ X23_v2+v355 @ X21_v7]
					num5 = (int)((nint)0 / (nint)text._stringLength);
					object obj21 = num5 * text._stringLength;
					// not recovered: Unmanaged memory load: [v69 @ X23_v2+v355 @ X21_v7]
					num = 0 - obj21;
					char c = ((string)obj15)[num];
					bool flag9 = stringBuilder == null;
					obj20 = obj17;
					obj3 = 0;
					if (!flag9)
					{
						StringBuilder stringBuilder2 = stringBuilder.Append(c);
						// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Int32)+18]
						obj14 = 0;
						obj20 = obj17 + 1;
						object obj22 = obj20;
						// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Int32)+18]
						bool flag10 = (nint)obj22 < 0;
						num = c;
						obj3 = 0;
						obj17 = obj20;
						num8 = num5;
						num9 = c;
						obj18 = 0;
						num10 = text._stringLength;
						if (flag10)
						{
							continue;
						}
						goto IL_03f6;
					}
				}
				goto IL_042a;
			}
			goto IL_0438;
		}
		goto IL_0462;
	}

	[Token(Token = "0x6000451")]
	[Address(RVA = "0x1AA7370", Offset = "0x1AA3370", Length = "0x1A8")]
	public unsafe void _0024OkCbnb()
	{
		string text = _0024UxCHgP;
		if (text._stringLength <= 0 && _0024bfoQrI())
		{
			// not recovered: Unmanaged memory load: [3CD9930]
			object _ = 0;
			_0024LNqZGD((string)_);
			string text2 = _0024cRfowH();
			object obj = this + 64;
			obj = text2;
			// not recovered: Method not found @1833880
			ProductUserId productUserId = _0024yOjqiO;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9928]
			object obj2 = 0;
			Utf8String utf8String = (string)obj2;
			ProductUserId productUserId2 = default;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId2, 24));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @3AE3D60
			LobbyInterface lobbyInterface = _0024RDPaOs;
			// not recovered: Unmanaged memory load: [3CD9920]
			object obj4 = 0;
			object obj5 = default;
			OnCreateLobbyCallback completionDelegate = new OnCreateLobbyCallback(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CD9918]
			obj5 = 0;
			CreateLobbyOptions options = default;
			lobbyInterface.CreateLobby(ref options, null, completionDelegate);
		}
	}

	[Token(Token = "0x6000452")]
	[Address(RVA = "0x1AA7518", Offset = "0x1AA3518", Length = "0x314")]
	private unsafe void _0024MDJazM()
	{
		// not recovered: Unmanaged memory load: [3CD9938]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		Utf8String utf8String = _0024QzIjEE;
		UpdateLobbyModificationOptions updateLobbyModificationOptions = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateLobbyModificationOptions, 8));
		// not recovered: Method not found @1833880
		ProductUserId productUserId = _0024yOjqiO;
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface = _0024RDPaOs;
		UpdateLobbyModificationOptions options = default;
		if (lobbyInterface.UpdateLobbyModification(ref options, out *(LobbyModification*)(obj2 + 16)) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD9960]
			object _ = 0;
			_0024ivprAU = false;
			_0024ShBhFx();
			_0024vEQVwn((string)_, _2: false);
			return;
		}
		PlayerStats.Record obj5 = PlayerStats._0024TuhcKq;
		string _2 = JsonUtility.ToJson(obj5);
		string text = _0024mttdYr(_0024RGVZJj, _2, out var _3);
		// not recovered: Unmanaged memory load: [v59 @ X0_v3 (System.Object)+10]
		LobbyModification _4 = (LobbyModification)0;
		bool flag = text._stringLength < 1;
		int num = 0;
		object obj6 = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD9958]
			object obj7 = 0;
			int num2 = 0;
			int num3 = 1;
			int num4 = 0;
			object obj8 = 0;
			bool flag5;
			do
			{
				int num5 = num3 - 1;
				string text2 = num2.ToString();
				string _5 = (string)obj7 + text2;
				int num6 = obj8 + text._stringLength;
				object obj9 = num6 - 240;
				bool flag2 = (nint)obj9 < 0;
				int num7 = num6 ^ 0xF0;
				int num8 = num6 ^ obj9;
				int num9 = num7 & num8;
				bool flag3 = num9 < 0;
				bool flag4 = flag2 == flag3;
				object obj10 = !flag4;
				object obj11 = ~obj10;
				int length = ((obj11 != null) ? 240 : num6);
				string _6 = text.Substring(num4, length);
				// not recovered: Unmanaged memory load: [v59 @ X0_v3 (System.Object)+10]
				_0024wNrfDk((LobbyModification)0, _5, _6);
				num4 += 240;
				// not recovered: Unmanaged memory load: [v59 @ X0_v3 (System.Object)+10]
				_4 = (LobbyModification)0;
				obj8 -= 240;
				int num10 = num3 + 1;
				flag5 = num4 < text._stringLength;
				num = num3;
				obj6 = 0;
				num2 = num5;
				num3 = num10;
			}
			while (flag5);
		}
		string _7 = num.ToString();
		// not recovered: Unmanaged memory load: [3CD75F8]
		object _8 = 0;
		_0024wNrfDk(_4, (string)_8, _7);
		// not recovered: Unmanaged memory load: [3CD9950]
		object _9 = 0;
		// not recovered: Unmanaged memory load: [v59 @ X0_v3 (System.Object)+10]
		_0024wNrfDk((LobbyModification)0, (string)_9, _3);
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface2 = _0024RDPaOs;
		// not recovered: Unmanaged memory load: [3CD9940]
		object obj12 = 0;
		object obj13 = default;
		OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(obj2, (IntPtr)obj13);
		// not recovered: Unmanaged memory load: [3CD9948]
		obj13 = 0;
		UpdateLobbyOptions options2 = default;
		lobbyInterface2.UpdateLobby(ref options2, null, completionDelegate);
	}

	[Token(Token = "0x6000453")]
	[Address(RVA = "0x1AA7848", Offset = "0x1AA3848", Length = "0x158")]
	private unsafe static void _0024wNrfDk(LobbyModification _1, string _2, string _3)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		Utf8String utf8String = _2;
		// not recovered: Method not found @1833880
		AttributeDataValue attributeDataValue = _3;
		object obj4 = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 48));
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+10]
		_ = 0;
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+20]
		_ = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		AttributeData? attributeData = (AttributeData)(&obj5);
		// not recovered: Method not found @3AE3D60
		object obj7 = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LobbyModificationAddAttributeOptions options = default;
		Result result = _1.AddAttribute(ref options);
	}

	[Token(Token = "0x6000454")]
	[Address(RVA = "0x1AA6230", Offset = "0x1AA2230", Length = "0x1D4")]
	private unsafe void _0024ShBhFx()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 40;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 56;
		if (obj3 == null)
		{
			return;
		}
		ProductUserId productUserId = _0024yOjqiO;
		bool flag = productUserId != null;
		bool flag2 = !flag;
		object obj4 = null;
		if (!flag2)
		{
			LobbyInterface lobbyInterface = _0024RDPaOs;
			bool flag3 = lobbyInterface != null;
			bool flag4 = !flag3;
			obj4 = null;
			if (!flag4)
			{
				Utf8String utf8String = (string)obj3;
				DestroyLobbyOptions destroyLobbyOptions = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref destroyLobbyOptions, 8));
				// not recovered: Method not found @1833880
				ProductUserId productUserId2 = _0024yOjqiO;
				// not recovered: Method not found @1833880
				LobbyInterface lobbyInterface2 = _0024RDPaOs;
				// not recovered: Unmanaged memory load: [3CD98E8]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v188 @ X8_v11+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v12+8]
				OnDestroyLobbyCallback completionDelegate = (OnDestroyLobbyCallback)0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v12+8]
				bool flag5 = (nint)0 == 0;
				object obj9 = !flag5;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CD98D8]
					object obj10 = 0;
					object obj11 = default;
					OnDestroyLobbyCallback onDestroyLobbyCallback = new OnDestroyLobbyCallback(obj8, (IntPtr)obj11);
					// not recovered: Unmanaged memory load: [3CD98E0]
					obj11 = 0;
					object obj12 = obj6;
					// not recovered: Unmanaged memory load: [v210 @ X8_v16+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v210 @ X8_v16+98]
					object obj14 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					completionDelegate = onDestroyLobbyCallback;
				}
				DestroyLobbyOptions options = default;
				lobbyInterface2.DestroyLobby(ref options, null, completionDelegate);
				obj4 = null;
			}
		}
		obj3 = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x1AA79A0", Offset = "0x1AA39A0", Length = "0x2B8")]
	public unsafe void _0024xGStaJ(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9968]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _1;
		// not recovered: Method not found @1833880
		if (!_0024bfoQrI())
		{
			return;
		}
		string text = (string)obj4;
		string _9;
		if (text._stringLength == 8)
		{
			if (text == _0024UxCHgP)
			{
				// not recovered: Unmanaged memory load: [3CD9980]
				object _2 = 0;
				_0024vEQVwn((string)_2, _2: false);
				return;
			}
			LobbyInterface lobbyInterface = _0024RDPaOs;
			CreateLobbySearchOptions options = default;
			if (lobbyInterface.CreateLobbySearch(ref options, out *(LobbySearch*)(obj2 + 24)) == Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD99A8]
				object _3 = 0;
				_0024LNqZGD((string)_3);
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+20]
				_0024NsXMHZ((string)0, out var _, out var _5);
				// not recovered: Unmanaged memory load: [3CD9990]
				object _6 = 0;
				// not recovered: Unmanaged memory load: [3CD9928]
				object _7 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+18]
				_0024UUEaux((LobbySearch)0, (string)_6, (string)_7);
				// not recovered: Unmanaged memory load: [3CD9950]
				object _8 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+18]
				_0024UUEaux((LobbySearch)0, (string)_8, _5);
				ProductUserId productUserId = _0024yOjqiO;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD9970]
				object obj5 = 0;
				object obj6 = default;
				LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(obj2, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CD9978]
				obj6 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+18]
				LobbySearchFindOptions options2 = default;
				((LobbySearch)0).Find(ref options2, null, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CD99A0]
			object obj7 = 0;
			_9 = (string)obj7;
		}
		else
		{
			int num = default;
			string text2 = num.ToString();
			// not recovered: Unmanaged memory load: [3CD9988]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD9998]
			object obj9 = 0;
			string text3 = (string)obj8 + text2 + (string)obj9;
			_9 = text3;
		}
		_0024vEQVwn(_9, _2: false);
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1AA7C60", Offset = "0x1AA3C60", Length = "0x158")]
	private unsafe static void _0024UUEaux(LobbySearch _1, string _2, string _3)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		Utf8String utf8String = _2;
		// not recovered: Method not found @1833880
		AttributeDataValue attributeDataValue = _3;
		object obj4 = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 48));
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+10]
		_ = 0;
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+20]
		_ = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		AttributeData? attributeData = (AttributeData)(&obj5);
		// not recovered: Method not found @3AE3D60
		object obj7 = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LobbySearchSetParameterOptions options = default;
		Result result = _1.SetParameter(ref options);
	}

	[Token(Token = "0x6000457")]
	[Address(RVA = "0x1AA7DB8", Offset = "0x1AA3DB8", Length = "0x1CC")]
	private static string _0024pRzoJU(LobbySearch _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3F8FC96]
		int num = 0;
		string text2;
		if ((object)_1 != null)
		{
			LobbySearchGetSearchResultCountOptions options = default;
			uint searchResultCount = _1.GetSearchResultCount(ref options);
			if (searchResultCount == 0)
			{
				goto IL_032a;
			}
			// not recovered: Unmanaged memory load: [3CD75F8]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [3CD9958]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD6F20]
			object obj2 = 0;
			int num2 = 0;
			LobbySearchCopySearchResultByIndexOptions options2 = default;
			string _5 = default;
			while (true)
			{
				Result result = _1.CopySearchResultByIndex(ref options2, out var outLobbyDetailsHandle);
				bool flag = result == Result.Success;
				object obj3 = !flag;
				StringBuilder stringBuilder;
				if (obj3 == null)
				{
					stringBuilder = new StringBuilder();
					string s = _0024aqaPFw(outLobbyDetailsHandle, (string)_3);
					bool flag2 = int.TryParse(s, out var result2);
					bool flag3 = !flag2;
					object obj4 = 0;
					if (!flag3)
					{
						bool flag4 = result2 < 1;
						num2 = 0;
						obj4 = 0;
						num = result2;
						if (!flag4)
						{
							while (true)
							{
								string text = num2.ToString();
								string _4 = (string)obj + text;
								string value = _0024aqaPFw(outLobbyDetailsHandle, _4);
								if (stringBuilder == null)
								{
									break;
								}
								StringBuilder stringBuilder2 = stringBuilder.Append(value);
								object obj5 = result2 - 12;
								bool flag5 = (nint)obj5 < 0;
								int num3 = result2 ^ 0xC;
								int num4 = result2 ^ obj5;
								int num5 = num3 & num4;
								bool flag6 = num5 < 0;
								object obj6 = num2 + 1;
								bool flag7 = flag5 == flag6;
								object obj7 = !flag7;
								object obj8 = ~obj7;
								num = ((obj8 != null) ? 12 : result2);
								bool flag8 = (nint)obj6 < num;
								num2 = (int)obj6;
								obj4 = 0;
								if (flag8)
								{
									continue;
								}
								goto IL_0223;
							}
							break;
						}
					}
					goto IL_0223;
				}
				goto IL_02f3;
				IL_02f3:
				LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)(0 + 1);
				bool flag9 = lobbySearchCopySearchResultByIndexOptions != (LobbySearchCopySearchResultByIndexOptions)(object)searchResultCount;
				options2 = (LobbySearchCopySearchResultByIndexOptions)0;
				if (flag9)
				{
					continue;
				}
				goto IL_032a;
				IL_0223:
				if ((object)outLobbyDetailsHandle == null)
				{
					break;
				}
				outLobbyDetailsHandle.Release();
				if (stringBuilder == null)
				{
					break;
				}
				int length = stringBuilder.Length;
				if (length >= 1)
				{
					nint num6 = (nint)stringBuilder;
					// not recovered: Unmanaged memory load: [v321 @ X8_v9 (Il2CppClass<System.Text.StringBuilder>)+160]
					object obj6 = 0;
					// not recovered: Indirect call: [v321 @ X8_v9 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
					text2 = _0024DEUleE(_2, _5);
					bool flag10 = text2 == null;
					object obj9 = !flag10;
					num = (int)num6;
					if (obj9 != null)
					{
						goto IL_038c;
					}
				}
				goto IL_02f3;
			}
		}
		return (string)(object)new NullReferenceException();
		IL_032a:
		text2 = null;
		goto IL_038c;
		IL_038c:
		return text2;
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1AA7F84", Offset = "0x1AA3F84", Length = "0x1B0")]
	private unsafe static string _0024aqaPFw(LobbyDetails _1, string _2)
	{
		Utf8String utf8String = _2;
		// not recovered: Method not found @1833880
		if ((object)_1 != null)
		{
			LobbyDetailsCopyAttributeByKeyOptions options = default;
			Result result = _1.CopyAttributeByKey(ref options, out var outAttribute);
			bool flag = result == Result.Success;
			object obj = !flag;
			string result2 = null;
			if (obj == null)
			{
				bool flag2 = (Epic.OnlineServices.Lobby.Attribute)outAttribute == (Epic.OnlineServices.Lobby.Attribute)(object)0;
				result2 = null;
				if (!flag2)
				{
					Epic.OnlineServices.Lobby.Attribute value = outAttribute.Value;
					// not recovered: Method not found @3AE3D60
					AttributeData? attributeData = default;
					if ((AttributeData)attributeData != (AttributeData)(object)0)
					{
						AttributeDataValue attributeDataValue = default;
						object obj2 = (object)(&attributeDataValue);
						AttributeData value2 = attributeData.Value;
						AttributeDataValue attributeDataValue2 = default;
						Utf8String asUtf = attributeDataValue2.AsUtf8;
						bool flag3 = asUtf != null;
						bool flag4 = !flag3;
						result2 = null;
						if (!flag4)
						{
							if ((object)asUtf == null)
							{
								goto IL_01a3;
							}
							nint num = (nint)asUtf;
							// not recovered: Indirect call: [v165 @ X8_v15 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
						}
					}
					else
					{
						bool flag5 = (Utf8String)null != (Utf8String)null;
						bool flag6 = !flag5;
						object obj3 = !flag6;
						result2 = null;
						if (obj3 != null)
						{
							goto IL_01a3;
						}
					}
				}
			}
			return result2;
		}
		goto IL_01a3;
		IL_01a3:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000459")]
	[Address(RVA = "0x1AA8134", Offset = "0x1AA4134", Length = "0x70")]
	public MoveCode()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		lasts = 600f;
		object obj2 = this + 40;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 48;
		obj3 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
