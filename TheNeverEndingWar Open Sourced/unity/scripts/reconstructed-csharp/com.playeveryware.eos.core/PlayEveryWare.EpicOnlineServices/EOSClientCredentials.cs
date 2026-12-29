using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using PlayEveryWare.EpicOnlineServices.Utility;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000063")]
public class EOSClientCredentials : IEquatable<EOSClientCredentials>
{
	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x10")]
	public string ClientId;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x18")]
	public string ClientSecret;

	[CompilerGenerated]
	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x20")]
	private string EncryptionKey__BackingField;

	[Token(Token = "0x4000124")]
	private static readonly Regex s_invalidEncryptionKeyRegex;

	[Token(Token = "0x17000025")]
	public string EncryptionKey
	{
		[CompilerGenerated]
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x1BE7038", Offset = "0x1BE3038", Length = "0x8")]
		get
		{
			return EncryptionKey__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x1BE7040", Offset = "0x1BE3040", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonIgnore]
	[Token(Token = "0x17000026")]
	public bool IsComplete
	{
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x1BD5848", Offset = "0x1BD1848", Length = "0x3C")]
		get
		{
			object obj;
			if (string.IsNullOrWhiteSpace(ClientId))
			{
				obj = 0;
			}
			else
			{
				bool flag = string.IsNullOrWhiteSpace(ClientSecret);
				obj = (flag ? 1 : 0) ^ 1;
			}
			return (byte)(obj & 1) != 0;
		}
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x1BE7048", Offset = "0x1BE3048", Length = "0x9C")]
	static EOSClientCredentials()
	{
		// not recovered: Unmanaged memory load: [3CE10C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1970]
		object pattern = 0;
		// not recovered: Unmanaged memory load: [3CE1488]
		object obj2 = 0;
		Regex regex = new Regex((string)pattern);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v3+98]
		object obj4 = 0;
		obj4 = regex;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x1BE70E4", Offset = "0x1BE30E4", Length = "0x6C")]
	public EOSClientCredentials()
	{
		string text = GenerateEncryptionKey();
		object obj = this + 32;
		obj = text;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x1BE7150", Offset = "0x1BE3150", Length = "0x1D4")]
	public unsafe static string GenerateEncryptionKey()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
		string text3;
		object obj3;
		OutOfMemoryException ex;
		string result;
		string text;
		object obj2;
		if (randomNumberGenerator != null)
		{
			nint num = (nint)randomNumberGenerator;
			// not recovered: Unmanaged memory load: [v54 @ X8_v18 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+190]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v18 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+198]
			text = (string)0;
			// not recovered: Indirect call: [v54 @ X8_v18 (Il2CppClass<System.Security.Cryptography.RandomNumberGenerator>)+190] (should have been resolved before IL gen)
			byte[] array = default;
			string text2 = BitConverter.ToString(array);
			bool flag = text2 == null;
			text3 = null;
			obj3 = 0;
			ex = null;
			if (flag)
			{
				goto IL_026b;
			}
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [3CD4AF8]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [v124 @ X8_v21+98]
			object obj6 = 0;
			text3 = (string)obj2;
			text = (string)obj6;
			string text4 = text2.Replace((string)obj2, (string)obj6);
			obj3 = 0;
			ex = null;
			result = text4;
			goto IL_03ce;
		}
		NullReferenceException ex2 = new NullReferenceException();
		text3 = (string)32;
		obj3 = 0;
		ex = null;
		goto IL_024e;
		IL_038c:
		// not recovered: Unmanaged memory load: [v333 @ X0_v10+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v333 @ X0_v10] (should have been resolved before IL gen)
		goto IL_0340;
		IL_0340:
		bool flag2 = ex == null;
		object obj7 = !flag2;
		if (obj7 != null)
		{
			goto IL_024e;
		}
		bool flag3 = obj3 == null;
		object obj8 = !flag3;
		OutOfMemoryException ex3 = ex;
		if (obj8 == null)
		{
			return result;
		}
		goto IL_025c;
		IL_01b0:
		// not recovered: Method not found @186D9C8
		text = null;
		goto IL_038c;
		IL_03ce:
		object obj10 = default;
		object obj9 = (object)(&obj10);
		object obj11 = obj9;
		if (obj9 == null)
		{
			goto IL_0340;
		}
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v226 @ X8_v8+126]
		obj2 = 0;
		// not recovered: Unmanaged memory load: [v226 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_01b0;
		}
		// not recovered: Unmanaged memory load: [v226 @ X8_v8+90]
		object obj14 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v309 @ X10_v9-8]
			if (0 == (nint)obj13)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v226 @ X8_v8+126]
			obj2 = -1;
			obj13 = obj14 + 16;
			bool flag4 = (nint)obj2 != 1;
			obj14 = obj13;
			if (flag4)
			{
				continue;
			}
			goto IL_01b0;
		}
		obj2 = obj14;
		object obj15 = obj12 + obj14;
		object obj16 = obj15 + 304;
		obj13 = obj14;
		goto IL_038c;
		IL_026b:
		NullReferenceException ex4 = new NullReferenceException();
		if ((nint)text3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
		}
		else
		{
			if ((nint)text3 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				string result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj17 = default;
			ex = (OutOfMemoryException)obj17;
		}
		result = null;
		goto IL_03ce;
		IL_024e:
		ex3 = new OutOfMemoryException();
		goto IL_025c;
		IL_025c:
		// not recovered: Method not found @186C100
		goto IL_026b;
	}

	[JsonConstructor]
	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x1BDB4B8", Offset = "0x1BD74B8", Length = "0x60")]
	public EOSClientCredentials(string clientId, string clientSecret, string encryptionKey)
	{
		object obj = this + 16;
		obj = clientId;
		// not recovered: Method not found @1833880
		object obj2 = this + 24;
		obj2 = clientSecret;
		// not recovered: Method not found @1833880
		object obj3 = this + 32;
		obj3 = encryptionKey;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x1BE7324", Offset = "0x1BE3324", Length = "0x9C")]
	public static bool IsEncryptionKeyValid(string encryptionKey)
	{
		object obj4;
		if (encryptionKey != null && encryptionKey._stringLength == 64)
		{
			// not recovered: Unmanaged memory load: [3CE1488]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v97 @ X0_v5+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				Match match = ((Regex)obj3).Match(encryptionKey);
				if (match != null)
				{
					bool success = match.Success;
					obj4 = (success ? 1 : 0) ^ 1;
					goto IL_00fb;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		obj4 = 0;
		goto IL_00fb;
		IL_00fb:
		return (byte)(obj4 & 1) != 0;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x1BE0140", Offset = "0x1BDC140", Length = "0x58")]
	public bool IsEncryptionKeyValid()
	{
		return IsEncryptionKeyValid(EncryptionKey__BackingField);
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x1BE73C0", Offset = "0x1BE33C0", Length = "0x50")]
	public bool Equals(EOSClientCredentials other)
	{
		if (other != null && ClientId == other.ClientId)
		{
			return ClientSecret == other.ClientSecret;
		}
		return false;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x1BE7410", Offset = "0x1BE3410", Length = "0x8C")]
	public override bool Equals(object other)
	{
		if (other != null)
		{
			// not recovered: Unmanaged memory load: [3CE1488]
			object obj = 0;
			nint num = (nint)other;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X9_v2 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v41 @ X8_v6+128]
			bool flag = num2 < 0;
			object obj3 = !flag;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v40 @ X9_v2 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v41 @ X8_v6+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v94 @ X9_v4-8]
				if (0 == (nint)obj2)
				{
					return Equals((EOSClientCredentials)other);
				}
			}
		}
		return false;
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x1BE749C", Offset = "0x1BE349C", Length = "0xD8")]
	public override int GetHashCode()
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		if (array != null)
		{
			bool flag = ClientId == null;
			string text = (string)2;
			IndexOutOfRangeException ex = default;
			string text2;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v70 @ X8_v11 (Il2CppClass<System.Object[]>)+40]
				text = (string)0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v70 @ X8_v11 (Il2CppClass<System.Object[]>)+40]
				text2 = (string)0;
				if (flag2)
				{
					goto IL_01c5;
				}
			}
			if (array.Length != 0)
			{
				object obj2 = array + 32;
				obj2 = ClientId;
				// not recovered: Method not found @1833880
				bool flag3 = ClientSecret == null;
				text = ClientId;
				if (!flag3)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v127 @ X8_v10 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag4 = ex == null;
					// not recovered: Unmanaged memory load: [v127 @ X8_v10 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag4)
					{
						goto IL_01c5;
					}
				}
				object obj3 = array.Length & 0xFFFFFFFEL;
				if (obj3 != null)
				{
					object obj4 = array + 40;
					obj4 = ClientSecret;
					// not recovered: Method not found @1833880
					return HashUtility.Combine(array);
				}
			}
			ex = new IndexOutOfRangeException();
			text2 = text;
			goto IL_01c5;
		}
		goto IL_01dd;
		IL_01c5:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		goto IL_01dd;
		IL_01dd:
		NullReferenceException ex3 = new NullReferenceException();
		return (int)ex3;
	}
}
