using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices;

[Token(Token = "0x200000E")]
public abstract class Handle : IEquatable<Handle>, IFormattable
{
	[CompilerGenerated]
	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr InnerHandle__BackingField;

	[Token(Token = "0x17000008")]
	public IntPtr InnerHandle
	{
		[CompilerGenerated]
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x1B2FDD4", Offset = "0x1B2BDD4", Length = "0x8")]
		get
		{
			return InnerHandle__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x1B2FDDC", Offset = "0x1B2BDDC", Length = "0x8")]
		internal set
		{
			InnerHandle__BackingField = value;
		}
	}

	[Token(Token = "0x6000096")]
	[Address(RVA = "0x1B2FDE4", Offset = "0x1B2BDE4", Length = "0x8")]
	public Handle()
	{
	}

	[Token(Token = "0x6000097")]
	[Address(RVA = "0x1B2FDEC", Offset = "0x1B2BDEC", Length = "0x28")]
	public Handle(IntPtr innerHandle)
	{
		InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000098")]
	[Address(RVA = "0x1B2FE14", Offset = "0x1B2BE14", Length = "0x14")]
	public static bool operator ==(Handle left, Handle right)
	{
		return left?.Equals(right) ?? ((object)right == null);
	}

	[Token(Token = "0x6000099")]
	[Address(RVA = "0x1B2CF48", Offset = "0x1B28F48", Length = "0x28")]
	public static bool operator !=(Handle left, Handle right)
	{
		bool flag;
		if ((object)left != null)
		{
			flag = left.Equals(right);
		}
		else
		{
			bool flag2 = (object)right == null;
			flag = flag2;
		}
		object obj = !flag;
		return (byte)(1 & obj) != 0;
	}

	[Token(Token = "0x600009A")]
	[Address(RVA = "0x1B2FEC8", Offset = "0x1B2BEC8", Length = "0x80")]
	public override bool Equals(object obj)
	{
		Handle other;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CDBBE8]
			object obj2 = 0;
			nint num = (nint)obj;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v40 @ X9_v3 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v41 @ X8_v7+128]
			bool flag = num2 < 0;
			object obj4 = !flag;
			if (obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v40 @ X9_v3 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v41 @ X8_v7+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v78 @ X9_v5-8]
				other = (Handle)((0 != (nint)obj3) ? null : obj);
				goto IL_00de;
			}
		}
		other = null;
		goto IL_00de;
		IL_00de:
		return Equals(other);
	}

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x1B2FF48", Offset = "0x1B2BF48", Length = "0x20")]
	public override int GetHashCode()
	{
		IntPtr intPtr = default;
		long num = intPtr.ToInt64();
		return (int)(num + 65536);
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1B2FE28", Offset = "0x1B2BE28", Length = "0xA0")]
	public bool Equals(Handle other)
	{
		if ((object)other != null)
		{
			if ((object)this == other)
			{
				return true;
			}
			if ((object)this == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			// not recovered: Method not found @1833738
			// not recovered: Method not found @1833738
			Type type = default;
			Type type2 = default;
			if (!(type != type2))
			{
				object obj = (nint)InnerHandle__BackingField - (nint)other.InnerHandle__BackingField;
				return obj == null;
			}
		}
		return false;
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1B2FF68", Offset = "0x1B2BF68", Length = "0x1C")]
	public override string ToString()
	{
		IntPtr intPtr = default;
		return intPtr.ToString();
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1B2FF84", Offset = "0x1B2BF84", Length = "0x28")]
	public virtual string ToString(string format, IFormatProvider formatProvider)
	{
		IntPtr intPtr = default;
		if (format != null)
		{
			return intPtr.ToString(format);
		}
		return intPtr.ToString();
	}
}
