using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PlayEveryWare.EpicOnlineServices;
using PlayEveryWare.EpicOnlineServices.Utility;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000003")]
public class Named<T> : IEquatable<Named<T>>, IComparable<Named<T>>, IEquatable<T>
{
	[CompilerGenerated]
	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x0")]
	private EventHandler<ValueChangedEventArgs<string>> m_NameChanged;

	[CompilerGenerated]
	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x0")]
	private string Name__BackingField;

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x0")]
	public T Value;

	[Token(Token = "0x17000001")]
	public string Name
	{
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		[Address(RVA = "0x2176AE4", Offset = "0x2172AE4", Length = "0x8")]
		get
		{
			return Name__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x2176AEC", Offset = "0x2172AEC", Length = "0x8")]
		private set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x14000001")]
	public event EventHandler<ValueChangedEventArgs<string>> NameChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		[Address(RVA = "0x217695C", Offset = "0x217295C", Length = "0xC4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE6E60]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			object obj5 = default;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj5 == null;
					object obj6 = !flag;
					object obj7 = obj5;
					if (obj6 == null)
					{
						break;
					}
				}
				else
				{
					object obj7 = 0;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj3) ? obj9 : obj3);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj8 != obj3;
				obj3 = obj8;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000005")]
		[Address(RVA = "0x2176A20", Offset = "0x2172A20", Length = "0xC4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE6E60]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			object obj5 = default;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj5 == null;
					object obj6 = !flag;
					object obj7 = obj5;
					if (obj6 == null)
					{
						break;
					}
				}
				else
				{
					object obj7 = 0;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj3) ? obj9 : obj3);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj8 != obj3;
				obj3 = obj8;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x2176AF4", Offset = "0x2172AF4", Length = "0x50")]
	public Named(string name, T value)
	{
		object obj = this + 24;
		obj = name;
		// not recovered: Method not found @1833880
		object obj2 = obj + 8;
		// not recovered: Unmanaged memory load: [value @ X2 (T)+10]
		_ = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x2176B44", Offset = "0x2172B44", Length = "0xE8")]
	public bool TrySetName(string newName, bool notify = true)
	{
		object a = this + 24;
		if (string.Equals((string)a, newName))
		{
			return true;
		}
		a = newName;
		// not recovered: Method not found @1833880
		if (notify)
		{
			EventHandler<ValueChangedEventArgs<string>> eventHandler = this.NameChanged;
			if (this.NameChanged != null)
			{
				// not recovered: Unmanaged memory load: [3CE6E68]
				object obj = 0;
				object obj2 = null;
				// not recovered: Method not found @23FEE64
				// not recovered: Indirect call: v92.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			}
		}
		return string.Equals((string)a, newName);
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x2176C2C", Offset = "0x2172C2C", Length = "0x1C")]
	public int CompareTo(Named<T> other)
	{
		if (other != null)
		{
			return string.CompareOrdinal(Name__BackingField, other.Name__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x2176C48", Offset = "0x2172C48", Length = "0x38")]
	public unsafe bool Equals(T other)
	{
		Deployment deployment = (Deployment)(this + 32);
		object obj = default;
		return ((Deployment*)deployment)->Equals((Deployment)(&obj));
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x2176C80", Offset = "0x2172C80", Length = "0x44")]
	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			nint num = 0;
			nint num2 = (nint)obj;
			IntPtr intPtr = num;
			// not recovered: Unmanaged memory load: [v4 @ X10_v2 (Il2CppClass<System.Object>)+128]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v5 @ X9_v2 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.Common.Named`1::Equals>>)+128]
			bool flag = num3 < 0;
			object obj2 = !flag;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				// not recovered: Unmanaged memory load: [v4 @ X10_v2 (Il2CppClass<System.Object>)+A8]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v5 @ X9_v2 (Il2CppClass<Il2CppMethodRgctx<PlayEveryWare.Common.Named`1::Equals>>)+128]
				object obj4 = num4 + 0;
				// not recovered: Unmanaged memory load: [v57 @ X10_v4-8]
				if ((IntPtr)0 == intPtr)
				{
					// not recovered: Method not found @2176CC4
					bool result = default;
					return result;
				}
			}
		}
		return false;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x2176CC4", Offset = "0x2172CC4", Length = "0x138")]
	public bool Equals(Named<T> other)
	{
		object obj9 = default;
		if (other != null)
		{
			if (this != other)
			{
				nint num = 0;
				// not recovered: Unmanaged memory load: [v25 @ X8_v2 (Il2CppMethodRgctx<PlayEveryWare.Common.Named`1::Equals>)+50]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v27 @ X22_v3+38]
				ArgumentNullException ex = (ArgumentNullException)0;
				// not recovered: Unmanaged memory load: [v27 @ X22_v3+38]
				bool flag = (nint)0 == 0;
				object obj2 = !flag;
				if (obj2 == null)
				{
					ex = new ArgumentNullException();
				}
				nint num2 = (nint)ex;
				// not recovered: Unmanaged memory load: [v122 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
				object obj3 = 0;
				EqualityComparer<Deployment> equalityComparer = (EqualityComparer<Deployment>)obj3;
				// not recovered: Method not found @18338EC
				if (obj3 != null)
				{
					T value = other.Value;
					T value2 = Value;
				}
				else
				{
					EqualityComparer<Deployment> equalityComparer2 = EqualityComparer<Deployment>.CreateComparer();
					// not recovered: Method not found @18338EC
					// not recovered: Unmanaged memory load: [v27 @ X22_v3+38]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v192 @ X8_v9+98]
					object obj6 = 0;
					obj6 = equalityComparer2;
					// not recovered: Unmanaged memory load: [v27 @ X22_v3+38]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Method not found @1833880
					bool flag2 = equalityComparer2 == null;
					T value = other.Value;
					T value2 = Value;
					equalityComparer = equalityComparer2;
					if (flag2)
					{
						NullReferenceException ex2 = new NullReferenceException();
						return (byte)(int)ex2 != 0;
					}
				}
				nint num3 = (nint)equalityComparer;
				// not recovered: Indirect call: [v81 @ X8_v6 (Il2CppClass<System.Collections.Generic.EqualityComparer`1<PlayEveryWare.EpicOnlineServices.Deployment>>)+1B0] (should have been resolved before IL gen)
			}
			else
			{
				obj9 = 1;
			}
		}
		else
		{
			obj9 = 0;
		}
		return (byte)(obj9 & 1) != 0;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x2176DFC", Offset = "0x2172DFC", Length = "0xE0")]
	public unsafe override int GetHashCode()
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		nint num = 0;
		// not recovered: Method not found @1833988
		object[] array = default;
		object obj3;
		object obj4 = default;
		IndexOutOfRangeException ex = default;
		object obj5;
		if (array != null)
		{
			object obj2 = default;
			bool flag = obj2 == null;
			obj3 = (object)(&obj4);
			if (!flag)
			{
				nint num2 = (nint)array;
				// not recovered: Unmanaged memory load: [v59 @ X8_v9 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v59 @ X8_v9 (Il2CppClass<System.Object[]>)+40]
				obj5 = 0;
				if (flag2)
				{
					goto IL_010b;
				}
			}
			if (array.Length != 0)
			{
				object obj6 = array + 32;
				obj6 = obj2;
				// not recovered: Method not found @1833880
				return HashUtility.Combine(array);
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			obj3 = (object)(&obj4);
		}
		ex = new IndexOutOfRangeException();
		obj5 = obj3;
		goto IL_010b;
		IL_010b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (int)ex3;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x2176EDC", Offset = "0x2172EDC", Length = "0x90")]
	public override string ToString()
	{
		// not recovered: Unmanaged memory load: [3CE6E70]
		object format = 0;
		nint num = 0;
		// not recovered: Method not found @1833988
		object arg = default;
		return string.Format((string)format, Name__BackingField, arg);
	}
}
