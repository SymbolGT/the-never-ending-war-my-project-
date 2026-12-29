using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Epic.OnlineServices;

[DebuggerDisplay("{ToString()}")]
[Token(Token = "0x200001A")]
public sealed class Utf8String
{
	[Token(Token = "0x400001D")]
	public static Utf8String EmptyString;

	[CompilerGenerated]
	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x10")]
	private int Length__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x18")]
	private byte[] Bytes__BackingField;

	[Token(Token = "0x1700000A")]
	public int Length
	{
		[CompilerGenerated]
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x1B302A8", Offset = "0x1B2C2A8", Length = "0x8")]
		get
		{
			return Length__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x1B302B0", Offset = "0x1B2C2B0", Length = "0x8")]
		private set
		{
			Length__BackingField = value;
		}
	}

	[Token(Token = "0x1700000B")]
	public byte[] Bytes
	{
		[CompilerGenerated]
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x1B302B8", Offset = "0x1B2C2B8", Length = "0x8")]
		get
		{
			return Bytes__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x1B302C0", Offset = "0x1B2C2C0", Length = "0x8")]
		private set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700000C")]
	private string Utf16
	{
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x1B302C8", Offset = "0x1B2C2C8", Length = "0x114")]
		get
		{
			if (Length__BackingField >= 1)
			{
				Encoding uTF = Encoding.UTF8;
				nint num = (nint)uTF;
				byte[] array = Bytes__BackingField;
				int num2 = Length__BackingField;
				// not recovered: Unmanaged memory load: [v61 @ X8_v17 (Il2CppClass<System.Text.Encoding>)+368]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v61 @ X8_v17 (Il2CppClass<System.Text.Encoding>)+360]
				object obj2 = 0;
				// not recovered: Indirect jump: v68 @ X5_v1 (should have been resolved before IL gen)
			}
			byte[] array2 = Bytes__BackingField;
			Exception ex2;
			if (Bytes__BackingField != null)
			{
				if (array2.Length != 0)
				{
					if (array2.Length == 0)
					{
						goto IL_0196;
					}
					object obj3 = array2.Length - 1;
					object obj4 = (object)Bytes__BackingField + obj3;
					// not recovered: Unmanaged memory load: [v109 @ X8_v13+20]
					bool flag = (nint)0 == 0;
					object obj5 = !flag;
					if (obj5 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						return (string)0;
					}
				}
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj6 = 0;
				Exception ex = null;
				// not recovered: Unmanaged memory load: [3CDBC10]
				object obj7 = 0;
				ex2 = ex;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj8 = 0;
				Exception ex3 = null;
				// not recovered: Unmanaged memory load: [3CDBC18]
				object obj7 = 0;
				ex2 = ex3;
			}
			// not recovered: Method not found @18338E0
			string message = default;
			ex2._002Ector(message);
			// not recovered: Method not found @18338E0
			ArgumentNullException ex4 = new ArgumentNullException();
			goto IL_0196;
			IL_0196:
			return (string)(object)new IndexOutOfRangeException();
		}
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x1B303DC", Offset = "0x1B2C3DC", Length = "0xCC")]
		set
		{
			int num3 = default;
			if (value != null)
			{
				Encoding uTF = Encoding.UTF8;
				nint num = (nint)uTF;
				// not recovered: Unmanaged memory load: [3CD48C8]
				object obj = 0;
				// not recovered: Indirect call: [v69 @ X8_v5 (Il2CppClass<System.Text.Encoding>)+330] (should have been resolved before IL gen)
				object obj3 = default;
				object obj2 = obj3 + 1;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj4 = this + 24;
				object obj5 = default;
				obj4 = obj5;
				// not recovered: Method not found @1833880
				Encoding uTF2 = Encoding.UTF8;
				nint num2 = (nint)uTF2;
				// not recovered: Indirect call: [v62 @ X8_v7 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)
			}
			else
			{
				num3 = 0;
			}
			Length__BackingField = num3;
		}
	}

	[Token(Token = "0x1700000D")]
	public byte this[int index]
	{
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x1B304F0", Offset = "0x1B2C4F0", Length = "0x30")]
		get
		{
			byte[] array = Bytes__BackingField;
			if (Bytes__BackingField != null)
			{
				bool flag = array.Length < index;
				object obj = !flag;
				object obj2 = array.Length - index;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 == null)
				{
					object obj5 = Bytes__BackingField + index;
					// not recovered: Unmanaged memory load: [v33 @ X8_v2+20]
					return 0;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (byte)(int)ex2;
		}
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x1B30520", Offset = "0x1B2C520", Length = "0x30")]
		set
		{
			byte[] array = Bytes__BackingField;
			if (Bytes__BackingField != null)
			{
				bool flag = array.Length < index;
				object obj = !flag;
				object obj2 = array.Length - index;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 == null)
				{
					object obj5 = Bytes__BackingField + index;
					return;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			throw new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x1B304A8", Offset = "0x1B2C4A8", Length = "0x1C")]
	public Utf8String()
	{
		Length__BackingField = 0;
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x1B2E918", Offset = "0x1B2A918", Length = "0x104")]
	public Utf8String(byte[] bytes)
	{
		if (bytes != null)
		{
			if (bytes.Length != 0)
			{
				if (bytes.Length == 0)
				{
					goto IL_0199;
				}
				object obj = bytes.Length - 1;
				object obj2 = (object)bytes + obj;
				// not recovered: Unmanaged memory load: [v43 @ X8_v7+20]
				bool flag = (nint)0 == 0;
				object obj3 = !flag;
				if (obj3 == null)
				{
					object obj4 = this + 24;
					obj4 = bytes;
					// not recovered: Method not found @1833880
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v77 @ X8_v9+18]
					int num = (int)(-1);
					Length__BackingField = num;
					return;
				}
			}
			// not recovered: Method not found @18338E0
			string text = default;
			string text2 = default;
			ArgumentException ex = new ArgumentException(text, text2);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			string text3 = text2;
			string text4 = text;
		}
		else
		{
			// not recovered: Method not found @18338E0
			string text5 = default;
			ArgumentNullException ex2 = new ArgumentNullException(text5);
			// not recovered: Method not found @18338E0
			string text3 = null;
			string text4 = text5;
		}
		// not recovered: Method not found @18338E0
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_0199;
		IL_0199:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x1B304C4", Offset = "0x1B2C4C4", Length = "0x2C")]
	public Utf8String(string value)
	{
		Utf16 = value;
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x1B30550", Offset = "0x1B2C550", Length = "0x64")]
	public static explicit operator Utf8String(byte[] other)
	{
		if (other != null)
		{
			// not recovered: Unmanaged memory load: [3CD87A0]
			object obj = 0;
			return new Utf8String(other);
		}
		return null;
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x1B305B4", Offset = "0x1B2C5B4", Length = "0x84")]
	public static explicit operator byte[](Utf8String other)
	{
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X0_v2+DC]
		if ((nint)0 != 0)
		{
			if ((object)other != null)
			{
				goto IL_0032;
			}
		}
		else
		{
			bool flag = (object)other == null;
			object obj3 = !flag;
			if (obj3 != null)
			{
				goto IL_0032;
			}
		}
		byte[] result = null;
		goto IL_00f0;
		IL_00f0:
		return result;
		IL_0032:
		nint num = (nint)other;
		// not recovered: Indirect call: [v46 @ X8_v5 (Il2CppClass<Epic.OnlineServices.Utf8String>)+130] (should have been resolved before IL gen)
		object obj5 = default;
		object obj4 = obj5 & 1;
		bool flag2 = obj4 == null;
		object obj6 = !flag2;
		result = null;
		if (obj6 == null)
		{
			result = other.Bytes__BackingField;
		}
		goto IL_00f0;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x1B2D0C8", Offset = "0x1B290C8", Length = "0x70")]
	public static implicit operator Utf8String(string other)
	{
		if (other != null)
		{
			// not recovered: Unmanaged memory load: [3CD87A0]
			object obj = 0;
			object obj2 = new object();
			((Utf8String)obj2).Utf16 = other;
			return (Utf8String)obj2;
		}
		return null;
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1B2F758", Offset = "0x1B2B758", Length = "0x90")]
	public static implicit operator string(Utf8String other)
	{
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj = 0;
		object obj5 = default;
		while (true)
		{
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X0_v2+DC]
			if ((nint)0 != 0)
			{
				bool flag = (object)other == null;
				object obj3 = !flag;
				if (obj3 == null)
				{
					break;
				}
			}
			else if ((object)other == null)
			{
				break;
			}
			nint num = (nint)other;
			// not recovered: Indirect call: [v47 @ X8_v5 (Il2CppClass<Epic.OnlineServices.Utf8String>)+130] (should have been resolved before IL gen)
			object obj4 = obj5 & 1;
			if (obj4 != null)
			{
				break;
			}
			nint num2 = (nint)other;
			// not recovered: Unmanaged memory load: [v67 @ X8_v6 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X8_v6 (Il2CppClass<Epic.OnlineServices.Utf8String>)+168]
			object obj7 = 0;
			// not recovered: Indirect jump: v71 @ X2_v3 (should have been resolved before IL gen)
		}
		return null;
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1B30638", Offset = "0x1B2C638", Length = "0xE0")]
	public static Utf8String operator +(Utf8String left, Utf8String right)
	{
		if ((object)left != null && (object)right != null)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD87A0]
			object obj2 = 0;
			object obj3 = left.Length__BackingField + right.Length__BackingField;
			object obj4 = obj3 + 1;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array = default;
			Buffer.BlockCopy(left.Bytes__BackingField, 0, array, 0, left.Length__BackingField);
			int count = right.Length__BackingField + 1;
			Buffer.BlockCopy(right.Bytes__BackingField, 0, array, left.Length__BackingField, count);
			return new Utf8String((byte[])array);
		}
		return (Utf8String)(object)new NullReferenceException();
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1B2F1B4", Offset = "0x1B2B1B4", Length = "0x1C")]
	public static bool operator ==(Utf8String left, Utf8String right)
	{
		if ((object)left != null)
		{
			nint num = (nint)left;
			// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppClass<Epic.OnlineServices.Utf8String>)+130]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppClass<Epic.OnlineServices.Utf8String>)+138]
			object obj2 = 0;
			// not recovered: Indirect jump: v3 @ X3_v1 (should have been resolved before IL gen)
		}
		return (object)right == null;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x1B2D5B8", Offset = "0x1B295B8", Length = "0x8C")]
	public static bool operator !=(Utf8String left, Utf8String right)
	{
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X0_v2+DC]
		if ((nint)0 != 0)
		{
			if ((object)left != null)
			{
				goto IL_0032;
			}
		}
		else
		{
			bool flag = (object)left == null;
			object obj3 = !flag;
			if (obj3 != null)
			{
				goto IL_0032;
			}
		}
		bool flag2 = (object)right == null;
		bool flag3 = flag2;
		goto IL_00ba;
		IL_00ba:
		object obj4 = !flag3;
		return (byte)(1 & obj4) != 0;
		IL_0032:
		nint num = (nint)left;
		// not recovered: Indirect call: [v49 @ X8_v6 (Il2CppClass<Epic.OnlineServices.Utf8String>)+130] (should have been resolved before IL gen)
		goto IL_00ba;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1B30718", Offset = "0x1B2C718", Length = "0xCC")]
	public override bool Equals(object obj)
	{
		bool result;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CD87A0]
			object obj2 = 0;
			if (obj == obj2)
			{
				if (obj != this)
				{
					int num = Length__BackingField;
					// not recovered: Unmanaged memory load: [obj @ X1 (System.Object)+10]
					if ((nint)num != 0)
					{
						goto IL_0031;
					}
					if (Length__BackingField >= 1)
					{
						int num2 = 0;
						while (true)
						{
							byte b = this[num2];
							int num3 = b & 0xFF;
							byte b2 = ((Utf8String)obj)[num2];
							object obj3 = num3 - b2;
							bool flag = obj3 == null;
							bool flag2 = num3 != b2;
							result = flag;
							if (flag2)
							{
								break;
							}
							num2++;
							if (num2 >= Length__BackingField)
							{
								result = flag;
								break;
							}
						}
						goto IL_0112;
					}
				}
				result = true;
				goto IL_0112;
			}
		}
		goto IL_0031;
		IL_0112:
		return result;
		IL_0031:
		result = false;
		goto IL_0112;
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x1B307E4", Offset = "0x1B2C7E4", Length = "0x4")]
	public override string ToString()
	{
		return Utf16;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x1B307E8", Offset = "0x1B2C7E8", Length = "0x2C")]
	public override int GetHashCode()
	{
		if ((object)this != null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v4 @ X8_v2 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
			object obj = default;
			if (obj != null)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v32 @ X8_v3+150]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v32 @ X8_v3+158]
				object obj4 = 0;
				// not recovered: Indirect jump: v33 @ X2_v1 (should have been resolved before IL gen)
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x1B30814", Offset = "0x1B2C814", Length = "0x6C")]
	static Utf8String()
	{
		// not recovered: Unmanaged memory load: [3CD87A0]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj;
		_ = 0;
		// not recovered: Unmanaged memory load: [v39 @ X8_v3+98]
		object obj4 = 0;
		obj4 = obj2;
		object obj5 = obj;
		// not recovered: Method not found @1833880
	}
}
