using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

[Preserve]
[JsonConverter(typeof(DeserializableListConverter))]
[Token(Token = "0x200000F")]
public class DeserializableList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[JsonProperty("data")]
	[Preserve]
	[Token(Token = "0x17000003")]
	[field: Token(Token = "0x4000004")]
	[field: FieldOffset(Offset = "0x0")]
	public List<T> Data
	{
		[Token(Token = "0x600002E")]
		[Address(RVA = "0x257FAA0", Offset = "0x257BAA0", Length = "0x8")]
		get;
		[Token(Token = "0x600002F")]
		[Address(RVA = "0x257FAA8", Offset = "0x257BAA8", Length = "0x8")]
		set;
	}

	[JsonProperty("paging")]
	[Preserve]
	[Token(Token = "0x17000004")]
	[field: Token(Token = "0x4000005")]
	[field: FieldOffset(Offset = "0x0")]
	public PagingJSON Paging
	{
		[Token(Token = "0x6000030")]
		[Address(RVA = "0x257FAB0", Offset = "0x257BAB0", Length = "0x8")]
		get;
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x257FAB8", Offset = "0x257BAB8", Length = "0x8")]
		set;
	}

	[JsonProperty("summary")]
	[Preserve]
	[Token(Token = "0x17000005")]
	[field: Token(Token = "0x4000006")]
	[field: FieldOffset(Offset = "0x0")]
	public SummaryJSON Summary
	{
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x257FAC0", Offset = "0x257BAC0", Length = "0x8")]
		get;
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x257FAC8", Offset = "0x257BAC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000006")]
	public T this[int index]
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x257F558", Offset = "0x257B558", Length = "0xC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x257F620", Offset = "0x257B620", Length = "0xD0")]
		set
		{
		}
	}

	[Token(Token = "0x17000007")]
	public int Count
	{
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x257F6F0", Offset = "0x257B6F0", Length = "0xB8")]
		get
		{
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
			return false;
		}
	}

	[Token(Token = "0x1700000A")]
	public bool HasPreviousPage
	{
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x257F924", Offset = "0x257B924", Length = "0x30")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700000B")]
	public string NextUrl
	{
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x257F954", Offset = "0x257B954", Length = "0x18")]
		get
		{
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
			return 0uL;
		}
	}

	[Preserve]
	[Token(Token = "0x600002D")]
	[Address(RVA = "0x257F388", Offset = "0x257B388", Length = "0xDC")]
	public DeserializableList()
	{
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x257F464", Offset = "0x257B464", Length = "0xE8")]
	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x257F54C", Offset = "0x257B54C", Length = "0xC")]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x257F7A8", Offset = "0x257B7A8", Length = "0x1C")]
	public int IndexOf(T item)
	{
		return 0;
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x257F7C4", Offset = "0x257B7C4", Length = "0x74")]
	public void Add(T item)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x257F838", Offset = "0x257B838", Length = "0x38")]
	public void Clear()
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x257F870", Offset = "0x257B870", Length = "0x1C")]
	public bool Contains(T item)
	{
		return false;
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x257F88C", Offset = "0x257B88C", Length = "0x18")]
	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x257F8A4", Offset = "0x257B8A4", Length = "0x1C")]
	public void Insert(int index, T item)
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x257F8C0", Offset = "0x257B8C0", Length = "0x1C")]
	public bool Remove(T item)
	{
		return false;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x257F8DC", Offset = "0x257B8DC", Length = "0x18")]
	public void RemoveAt(int index)
	{
	}
}
