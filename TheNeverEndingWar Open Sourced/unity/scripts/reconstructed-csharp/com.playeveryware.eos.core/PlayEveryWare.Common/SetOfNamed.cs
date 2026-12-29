using System;
using System.Collections.Generic;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000004")]
public class SetOfNamed<T> : List<Named<T>> where T : new()
{
	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x0")]
	private readonly string _defaultNamePattern;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x0")]
	private Func<T, bool> _removePredicate;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x0")]
	private readonly HashSet<string> _existingNames;

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x22FF0E8", Offset = "0x22FB0E8", Length = "0xC0")]
	public SetOfNamed(string defaultNamePattern = "NamedItem")
	{
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj = 0;
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj2 = this + 56;
		obj2 = hashSet;
		// not recovered: Method not found @1833880
		((List<System.__Canon>)(object)this)._002Ector();
		object obj3 = this + 40;
		obj3 = defaultNamePattern;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x2300520", Offset = "0x22FC520", Length = "0x8")]
	public void SetRemovePredicate(Func<T, bool> removePredicate)
	{
		object obj = this + 48;
		obj = removePredicate;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x22FF1A8", Offset = "0x22FB1A8", Length = "0xF0")]
	private string GetNewItemName()
	{
		int num = base._size;
		string result = _defaultNamePattern;
		if (base._size >= 1)
		{
			// not recovered: Unmanaged memory load: [3CE7220]
			object format = 0;
			// not recovered: Unmanaged memory load: [3CD4FE0]
			object obj = 0;
			object obj2 = 1;
			object obj9 = default;
			object obj11 = default;
			while (true)
			{
				object obj3 = num - obj2;
				bool flag = (nint)obj3 < 0;
				object obj4 = obj3 ^ obj3;
				object obj5 = obj3 & obj4;
				bool flag2 = (nint)obj5 < 0;
				bool flag3 = flag == flag2;
				object obj6 = !flag3;
				object obj7 = ~obj6;
				if (obj7 == null)
				{
					obj3++;
				}
				object obj8 = obj2 + obj3;
				// not recovered: Method not found @1833988
				string text = string.Format((string)format, _defaultNamePattern, obj9);
				// not recovered: Method not found @2300AE0
				object obj10 = obj11 & 1;
				object obj12;
				object obj13;
				object obj14;
				if (obj10 != null)
				{
					obj2 = obj8 + 1;
					bool flag4 = (nint)obj2 <= num;
					obj12 = obj8;
					obj13 = 0;
					obj14 = obj9;
					if (!flag4)
					{
						break;
					}
					continue;
				}
				num = obj8 - 1;
				bool flag5 = (nint)obj2 <= num;
				obj12 = obj8;
				result = text;
				obj13 = 0;
				obj14 = obj9;
				if (!flag5)
				{
					return text;
				}
			}
		}
		return result;
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x22FF298", Offset = "0x22FB298", Length = "0x1AC")]
	public bool Add(T value = default(T))
	{
		// not recovered: Method not found @22FF1A8
		// not recovered: Method not found @2300AE0
		object obj2 = default;
		object obj = obj2 & 1;
		bool flag = obj == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			// not recovered: Method not found @22FF444
			object obj5 = default;
			object obj4 = obj5 & 1;
			if (obj4 == null)
			{
				nint num = 0;
				System.__Canon _Canon = null;
				// not recovered: Method not found @2176AF4
				// not recovered: Unmanaged memory load: [3CE6E60]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v199 @ X8_v10 (Il2CppMethodRgctx<PlayEveryWare.Common.SetOfNamed`1::Add>)+58]
				EventHandler<System.__Canon> eventHandler = new EventHandler<System.__Canon>(this, (IntPtr)0);
				nint num2 = 0;
				if (_Canon != null)
				{
					// not recovered: Method not found @217695C
					if (_existingNames != null)
					{
						// not recovered: Unmanaged memory load: [3CD7D38]
						object obj7 = 0;
						HashSet<string> existingNames = _existingNames;
						// not recovered: Unmanaged memory load: [v145 @ X0_v12 (System.__Canon)+18]
						bool flag2 = ((HashSet<System.__Canon>)(object)existingNames).Add((System.__Canon)0);
						Named<T>[] items = base._items;
						int version = base._version + 1;
						base._version = version;
						if (base._items != null)
						{
							bool flag3 = base._size < items.Length;
							object obj8 = !flag3;
							if (obj8 == null)
							{
								int size = base._size + 1;
								base._size = size;
								bool flag4 = base._size < items.Length;
								object obj9 = !flag4;
								if (obj9 != null)
								{
									goto IL_021c;
								}
								object obj10 = base._items + base._size;
								object obj11 = obj10 + 32;
								obj11 = _Canon;
								// not recovered: Method not found @1833880
							}
							else
							{
								AddWithResize(_Canon);
							}
							return true;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_021c;
			}
		}
		return false;
		IL_021c:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000014")]
	[Address(RVA = "0x22FF568", Offset = "0x22FB568", Length = "0x118")]
	private void OnItemNameChanged(object sender, ValueChangedEventArgs<string> e)
	{
		if (sender == null)
		{
			return;
		}
		nint num = 0;
		nint num2 = (nint)sender;
		// not recovered: Unmanaged memory load: [v47 @ X8_v4 (Il2CppMethodRgctx<PlayEveryWare.Common.SetOfNamed`1::OnItemNameChanged>)+48]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v48 @ X9_v2 (Il2CppClass<System.Object>)+128]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+128]
		bool flag = num3 < 0;
		object obj2 = !flag;
		object obj3 = ~obj2;
		if (obj3 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v48 @ X9_v2 (Il2CppClass<System.Object>)+A8]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+128]
		object obj4 = num4 + 0;
		// not recovered: Unmanaged memory load: [v112 @ X9_v4-8]
		if (0 == (nint)obj && !string.Equals(e.OldValue, e.NewValue))
		{
			// not recovered: Method not found @2300AE0
			object obj6 = default;
			object obj5 = obj6 & 1;
			if (obj5 != null)
			{
				// not recovered: Method not found @2176B44
				return;
			}
			bool flag2 = ((HashSet<System.__Canon>)(object)_existingNames).Remove((System.__Canon)(object)e.OldValue);
			bool flag3 = ((HashSet<System.__Canon>)(object)_existingNames).Add((System.__Canon)(object)e.NewValue);
		}
	}

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x2300AE0", Offset = "0x22FCAE0", Length = "0x58")]
	private bool ContainsName(string name)
	{
		if (_existingNames != null)
		{
			return ((HashSet<System.__Canon>)(object)_existingNames).Contains((System.__Canon)(object)name);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x22FF444", Offset = "0x22FB444", Length = "0x124")]
	private unsafe bool ContainsValue(T item)
	{
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)this).GetEnumerator();
		List<System.__Canon>.Enumerator enumerator2 = default;
		bool flag = enumerator2.MoveNext();
		bool flag2 = !flag;
		IntPtr intPtr2 = default;
		IntPtr intPtr = intPtr2;
		object obj2 = default;
		object obj = obj2;
		object obj4 = default;
		object obj3 = obj4;
		IntPtr intPtr4 = default;
		IntPtr intPtr3 = intPtr4;
		object obj5;
		object obj6;
		bool result;
		NullReferenceException ex;
		object obj7;
		if (flag2)
		{
			// not recovered: Method not found @277284C
			obj5 = 0;
			obj6 = 0;
			ex = (NullReferenceException)(&enumerator2);
			result = flag;
			obj7 = 0;
			goto IL_00d7;
		}
		ex = new NullReferenceException();
		obj5 = 0;
		obj6 = 0;
		obj7 = 0;
		goto IL_014d;
		IL_00d7:
		bool flag3 = obj5 == null;
		object obj8 = !flag3;
		intPtr2 = intPtr;
		obj2 = obj;
		obj4 = obj3;
		intPtr4 = intPtr3;
		if (obj8 == null)
		{
			return result;
		}
		goto IL_014d;
		IL_02e0:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_014d:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex2;
		if ((nint)obj7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj5 = 1;
			obj9 = obj6;
		}
		else
		{
			bool flag4 = (nint)obj7 != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag4)
			{
				goto IL_02e0;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj6 = obj10;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj9 == null;
		object obj11 = !flag5;
		if (obj11 == null)
		{
			intPtr = intPtr2;
			obj = obj2;
			obj3 = obj4;
			intPtr3 = intPtr4;
			ex = (NullReferenceException)(&enumerator2);
			result = false;
			obj7 = 0;
			goto IL_00d7;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		obj7 = 0;
		ex2 = ex4;
		goto IL_02e0;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x22FF680", Offset = "0x22FB680", Length = "0xE4")]
	public new bool Remove(Named<T> item)
	{
		Func<T, bool> removePredicate = _removePredicate;
		if (_removePredicate != null)
		{
			if (item == null)
			{
				goto IL_00e0;
			}
			// not recovered: Indirect call: [v40 @ X8_v3 (System.Func`2<T, System.Boolean>)+18] (should have been resolved before IL gen)
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj == null)
			{
				return false;
			}
		}
		// not recovered: Unmanaged memory load: [3CE6E60]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v86 @ X8_v8 (Il2CppMethodRgctx<PlayEveryWare.Common.SetOfNamed`1::Remove>)+58]
		EventHandler<System.__Canon> eventHandler = new EventHandler<System.__Canon>(this, (IntPtr)0);
		nint num = 0;
		if (item != null)
		{
			// not recovered: Method not found @2176A20
			bool flag = ((List<System.__Canon>)(object)this).Remove((System.__Canon)(object)item);
			return true;
		}
		goto IL_00e0;
		IL_00e0:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
