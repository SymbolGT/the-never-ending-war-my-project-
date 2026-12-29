using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000858")]
public struct SocketId
{
	[Token(Token = "0x4001769")]
	public static readonly SocketId Empty;

	[Token(Token = "0x400176A")]
	private const int MaxSocketNameLength = 32;

	[Token(Token = "0x400176B")]
	private const int ApiVersionLength = 4;

	[Token(Token = "0x400176C")]
	private const int NullTerminatorSpace = 1;

	[Token(Token = "0x400176D")]
	private const int TotalSizeInBytes = 37;

	[Token(Token = "0x400176E")]
	[FieldOffset(Offset = "0x0")]
	private bool m_CacheValid;

	[Token(Token = "0x400176F")]
	[FieldOffset(Offset = "0x8")]
	private string m_CachedSocketName;

	[Token(Token = "0x4001770")]
	[FieldOffset(Offset = "0x10")]
	internal byte[] m_AllBytes;

	[Token(Token = "0x4001771")]
	[FieldOffset(Offset = "0x18")]
	internal byte[] m_SwapBuffer;

	[Token(Token = "0x170008B8")]
	public unsafe string SocketName
	{
		[Token(Token = "0x60022D1")]
		[Address(RVA = "0x1BCF6AC", Offset = "0x1BCB6AC", Length = "0x74")]
		get
		{
			bool flag = (byte)(~(m_CacheValid ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				if (m_AllBytes == null)
				{
					return null;
				}
				RebuildStringFromBuffer();
			}
			return m_CachedSocketName;
		}
		[Token(Token = "0x60022D2")]
		[Address(RVA = "0x1BCF810", Offset = "0x1BCB810", Length = "0x10C")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
			if (value != null)
			{
				EnsureStorage();
				int num = Math.Min(32, value._stringLength);
				Encoding aSCII = Encoding.ASCII;
				if (aSCII != null)
				{
					nint num2 = (nint)aSCII;
					// not recovered: Indirect call: [v167 @ X8_v11 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)
					byte[] allBytes = m_AllBytes;
					if (m_AllBytes != null)
					{
						object obj2 = num + 4;
						bool flag = (nint)obj2 < allBytes.Length;
						object obj3 = !flag;
						if (obj3 != null)
						{
							goto IL_00f1;
						}
						object obj4 = (object)m_AllBytes + obj2;
						_ = 0;
						goto IL_0132;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				goto IL_00f1;
			}
			goto IL_0132;
			IL_0132:
			m_CacheValid = true;
			return;
			IL_00f1:
			throw new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x60022D3")]
	[Address(RVA = "0x1BCCF4C", Offset = "0x1BC8F4C", Length = "0x74")]
	internal bool PrepareForUpdate()
	{
		m_CacheValid = false;
		bool flag = !m_CacheValid;
		bool result = !flag;
		EnsureStorage();
		CopyIdToSwapBuffer();
		return result;
	}

	[Token(Token = "0x60022D4")]
	[Address(RVA = "0x1BCD060", Offset = "0x1BC9060", Length = "0x80")]
	internal void CheckIfChanged(bool wasCacheValid)
	{
		if (!wasCacheValid)
		{
			return;
		}
		byte[] swapBuffer = m_SwapBuffer;
		if (m_SwapBuffer == null)
		{
			return;
		}
		byte[] allBytes = m_AllBytes;
		if (m_AllBytes == null)
		{
			return;
		}
		if (swapBuffer.Length >= 1)
		{
			object obj = m_SwapBuffer + 32;
			bool flag = allBytes.Length < 4;
			object obj2 = !flag;
			object obj3 = allBytes.Length - 4;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			object obj5 = obj2 & obj4;
			object obj6 = ~obj5;
			if (obj6 == null)
			{
			}
			object obj7 = 0;
			do
			{
				object obj8 = obj7 + 4;
				object obj9 = (object)m_AllBytes + obj8;
				// not recovered: Unmanaged memory load: [v158 @ X13_v6+20]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v74 @ X12_v4+v19 @ X10_v4]
				if (num == 0)
				{
					obj7++;
					continue;
				}
				return;
			}
			while (swapBuffer.Length != (nint)obj7);
		}
		m_CacheValid = true;
	}

	[Token(Token = "0x60022D5")]
	[Address(RVA = "0x1BCF720", Offset = "0x1BCB720", Length = "0xF0")]
	private unsafe void RebuildStringFromBuffer()
	{
		EnsureStorage();
		byte[] allBytes = m_AllBytes;
		bool flag = allBytes.Length < 4;
		object obj = !flag;
		object obj2 = allBytes.Length - 4;
		bool flag2 = (nint)obj2 < 0;
		bool flag3 = obj2 == null;
		object obj3 = allBytes.Length ^ 4;
		object obj4 = allBytes.Length ^ obj2;
		object obj5 = obj3 & obj4;
		bool flag4 = (nint)obj5 < 0;
		bool flag5 = flag2 == flag4;
		object obj6 = !flag3;
		object obj7 = flag5 & obj6;
		object obj8 = ~obj7;
		object obj9 = ((obj8 != null) ? ((object)4) : ((object)allBytes.Length));
		object obj10 = !flag3;
		object obj11 = obj & obj10;
		object obj12 = ~obj11;
		object obj13 = ((obj12 != null) ? ((object)4) : ((object)allBytes.Length));
		if (allBytes.Length >= 5)
		{
			object obj14 = 4;
			do
			{
				if (obj13 != obj14)
				{
					object obj15 = (object)allBytes + obj14;
					// not recovered: Unmanaged memory load: [v202 @ X11_v4+20]
					if ((nint)0 != 0)
					{
						obj14++;
						continue;
					}
					obj9 = obj14;
					break;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				throw new NullReferenceException();
			}
			while (obj9 != obj14);
		}
		Encoding aSCII = Encoding.ASCII;
		nint num = (nint)aSCII;
		object obj16 = obj9 - 4;
		// not recovered: Indirect call: [v203 @ X8_v5 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
		object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		object obj18 = default;
		obj17 = obj18;
		// not recovered: Method not found @1833880
		m_CacheValid = true;
	}

	[Token(Token = "0x60022D6")]
	[Address(RVA = "0x1BCF91C", Offset = "0x1BCB91C", Length = "0xBC")]
	private unsafe void EnsureStorage()
	{
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		object obj2 = obj;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+18]
			if ((nint)0 > (nint)36)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] allBytes = default;
		m_AllBytes = allBytes;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		byte[] bytes = BitConverter.GetBytes(1);
		Array.Copy(bytes, 0, m_AllBytes, 0, 4);
	}

	[Token(Token = "0x60022D7")]
	[Address(RVA = "0x1BCF9D8", Offset = "0x1BCB9D8", Length = "0x28")]
	private void CopyIdToSwapBuffer()
	{
		Array swapBuffer = m_SwapBuffer;
		byte[] allBytes = m_AllBytes;
		byte[] swapBuffer2 = m_SwapBuffer;
		// not recovered: Unmanaged memory load: [v0 @ X2_v1 (System.Array)+18]
		Array.Copy(allBytes, 4, swapBuffer2, 0, 0);
	}
}
