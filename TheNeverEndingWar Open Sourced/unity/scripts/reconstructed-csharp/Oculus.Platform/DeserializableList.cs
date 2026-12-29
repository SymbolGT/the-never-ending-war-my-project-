using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
[JsonConverter(typeof(DeserializableListConverter))]
[Token(Token = "0x200000F")]
public class DeserializableList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x4000004")]
	[FieldOffset(Offset = "0x0")]
	private List<T> Data__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000005")]
	[FieldOffset(Offset = "0x0")]
	private PagingJSON Paging__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x0")]
	private SummaryJSON Summary__BackingField;

	[JsonProperty("data")]
	[Preserve]
	[Token(Token = "0x17000003")]
	public List<T> Data
	{
		[CompilerGenerated]
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x257FAA0", Offset = "0x257BAA0", Length = "0x8")]
		get
		{
			return Data__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x257FAA8", Offset = "0x257BAA8", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("paging")]
	[Preserve]
	[Token(Token = "0x17000004")]
	public PagingJSON Paging
	{
		[CompilerGenerated]
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x257FAB0", Offset = "0x257BAB0", Length = "0x8")]
		get
		{
			return Paging__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x257FAB8", Offset = "0x257BAB8", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("summary")]
	[Preserve]
	[Token(Token = "0x17000005")]
	public SummaryJSON Summary
	{
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x257FAC0", Offset = "0x257BAC0", Length = "0x8")]
		get
		{
			return Summary__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x257FAC8", Offset = "0x257BAC8", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000006")]
	public T this[int index]
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x257F558", Offset = "0x257B558", Length = "0xC8")]
		get
		{
			object obj = this + 16;
			List<System.__Canon> list = (List<System.__Canon>)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CE7DB0]
				object message = 0;
				Debug.LogError(message);
				nint num = 0;
				List<System.__Canon> list2 = new List<System.__Canon>();
				obj = list2;
				// not recovered: Method not found @1833880
				list = (List<System.__Canon>)obj;
				if (obj == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (T)ex;
				}
			}
			return (T)list[index];
		}
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x257F620", Offset = "0x257B620", Length = "0xD0")]
		set
		{
			object obj = this + 16;
			List<System.__Canon> list = (List<System.__Canon>)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CE7DB8]
				object message = 0;
				Debug.LogError(message);
				nint num = 0;
				List<System.__Canon> list2 = new List<System.__Canon>();
				obj = list2;
				// not recovered: Method not found @1833880
				list = (List<System.__Canon>)obj;
			}
			list[index] = (System.__Canon)value;
		}
	}

	[Token(Token = "0x17000007")]
	public int Count
	{
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x257F6F0", Offset = "0x257B6F0", Length = "0xB8")]
		get
		{
			object obj = this + 16;
			object obj2 = obj;
			bool flag = obj == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
				// not recovered: Unmanaged memory load: [3CE7DC0]
				object message = 0;
				Debug.LogError(message);
				nint num = 0;
				List<System.__Canon> list = new List<System.__Canon>();
				obj = list;
				// not recovered: Method not found @1833880
				obj2 = obj;
				if (obj == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (int)ex;
				}
			}
			// not recovered: Unmanaged memory load: [v56 @ X8_v4+18]
			return 0;
		}
	}

	[Token(Token = "0x17000008")]
	public bool IsReadOnly
	{
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x25800C4", Offset = "0x257C0C4", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000009")]
	public bool HasNextPage
	{
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x257F8F4", Offset = "0x257B8F4", Length = "0x30")]
		get
		{
			PagingJSON pagingJSON = Paging__BackingField;
			string value = ((Paging__BackingField == null) ? null : pagingJSON.next);
			bool flag = string.IsNullOrEmpty(value);
			object obj = !flag;
			return (byte)(1 & obj) != 0;
		}
	}

	[Token(Token = "0x1700000A")]
	public bool HasPreviousPage
	{
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x257F924", Offset = "0x257B924", Length = "0x30")]
		get
		{
			PagingJSON pagingJSON = Paging__BackingField;
			string value = ((Paging__BackingField == null) ? null : pagingJSON.previous);
			bool flag = string.IsNullOrEmpty(value);
			object obj = !flag;
			return (byte)(1 & obj) != 0;
		}
	}

	[Token(Token = "0x1700000B")]
	public string NextUrl
	{
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x257F954", Offset = "0x257B954", Length = "0x18")]
		get
		{
			PagingJSON pagingJSON = Paging__BackingField;
			if (Paging__BackingField != null)
			{
				return pagingJSON.next;
			}
			return null;
		}
	}

	[Token(Token = "0x1700000C")]
	public string PreviousUrl
	{
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x257F96C", Offset = "0x257B96C", Length = "0x18")]
		get
		{
			PagingJSON pagingJSON = Paging__BackingField;
			if (Paging__BackingField != null)
			{
				return pagingJSON.previous;
			}
			return null;
		}
	}

	[Token(Token = "0x1700000D")]
	public ulong TotalCount
	{
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x257F984", Offset = "0x257B984", Length = "0x18")]
		get
		{
			SummaryJSON summaryJSON = Summary__BackingField;
			if (Summary__BackingField != null)
			{
				return summaryJSON.total_count;
			}
			return 0uL;
		}
	}

	[Preserve]
	[Token(Token = "0x600002D")]
	[Address(RVA = "0x257F388", Offset = "0x257B388", Length = "0xDC")]
	public DeserializableList()
	{
		// not recovered: Unmanaged memory load: [3CE7D98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE7DA0]
		object obj2 = 0;
		base._002Ector();
		nint num = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 16;
		obj3 = list;
		// not recovered: Method not found @1833880
		PagingJSON pagingJSON = new PagingJSON();
		object obj4 = this + 24;
		obj4 = pagingJSON;
		// not recovered: Method not found @1833880
		SummaryJSON summaryJSON = new SummaryJSON();
		object obj5 = this + 32;
		obj5 = summaryJSON;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x257F464", Offset = "0x257B464", Length = "0xE8")]
	public IEnumerator<T> GetEnumerator()
	{
		object obj = this + 16;
		List<System.__Canon> list = (List<System.__Canon>)obj;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CE7DA8]
			object message = 0;
			Debug.LogError(message);
			nint num = 0;
			List<System.__Canon> list2 = new List<System.__Canon>();
			obj = list2;
			// not recovered: Method not found @1833880
			list = (List<System.__Canon>)obj;
			if (obj == null)
			{
				return (IEnumerator<T>)new NullReferenceException();
			}
		}
		List<System.__Canon>.Enumerator enumerator = list.GetEnumerator();
		nint num2 = 0;
		// not recovered: Method not found @1833988
		IEnumerator<T> result = default;
		return result;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x257F54C", Offset = "0x257B54C", Length = "0xC")]
	IEnumerator IEnumerable.GetEnumerator()
	{
		nint num = 0;
		// not recovered: Method not found @257F464
		IEnumerator result = default;
		return result;
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x257F7A8", Offset = "0x257B7A8", Length = "0x1C")]
	public int IndexOf(T item)
	{
		if (Data__BackingField != null)
		{
			return ((List<System.__Canon>)(object)Data__BackingField).IndexOf((System.__Canon)item);
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x257F7C4", Offset = "0x257B7C4", Length = "0x74")]
	public void Add(T item)
	{
		List<System.__Canon> list = (List<System.__Canon>)(object)Data__BackingField;
		if (Data__BackingField != null)
		{
			System.__Canon[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._items != null)
			{
				bool flag = list._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag2 = list._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = list._items + list._size;
						object obj4 = obj3 + 32;
						obj4 = item;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_014d;
				}
				((List<System.__Canon>)(object)Data__BackingField).AddWithResize((System.__Canon)item);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_014d;
		IL_014d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x257F838", Offset = "0x257B838", Length = "0x38")]
	public void Clear()
	{
		List<T> list = Data__BackingField;
		int version = list._version + 1;
		list._size = 0;
		list._version = version;
		if (list._size >= 1)
		{
			Array.Clear(list._items, 0, list._size);
		}
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x257F870", Offset = "0x257B870", Length = "0x1C")]
	public bool Contains(T item)
	{
		if (Data__BackingField != null)
		{
			return ((List<System.__Canon>)(object)Data__BackingField).Contains((System.__Canon)item);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x257F88C", Offset = "0x257B88C", Length = "0x18")]
	public void CopyTo(T[] array, int arrayIndex)
	{
		// not recovered: Method not found @2BADC70
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x257F8A4", Offset = "0x257B8A4", Length = "0x1C")]
	public void Insert(int index, T item)
	{
		((List<System.__Canon>)(object)Data__BackingField).Insert(index, (System.__Canon)item);
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x257F8C0", Offset = "0x257B8C0", Length = "0x1C")]
	public bool Remove(T item)
	{
		if (Data__BackingField != null)
		{
			return ((List<System.__Canon>)(object)Data__BackingField).Remove((System.__Canon)item);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x257F8DC", Offset = "0x257B8DC", Length = "0x18")]
	public void RemoveAt(int index)
	{
		((List<System.__Canon>)(object)Data__BackingField).RemoveAt(index);
	}
}
