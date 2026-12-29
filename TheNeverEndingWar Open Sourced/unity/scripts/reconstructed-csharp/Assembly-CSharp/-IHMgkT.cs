using System.Runtime.CompilerServices;

[Token(Token = "0x20001EC")]
public sealed class _0024IHMgkT
{
	[Token(Token = "0x4001481")]
	public const float _0024yiKBxh = 15f;

	[Token(Token = "0x4001482")]
	public const float _0024JjlHSc = 1.25f;

	[CompilerGenerated]
	[Token(Token = "0x4001483")]
	[FieldOffset(Offset = "0x10")]
	private int _0024jLxwhC;

	[CompilerGenerated]
	[Token(Token = "0x4001484")]
	[FieldOffset(Offset = "0x14")]
	private bool _0024NVDzTe;

	[CompilerGenerated]
	[Token(Token = "0x4001485")]
	[FieldOffset(Offset = "0x18")]
	private float _0024RqQiAR;

	[CompilerGenerated]
	[Token(Token = "0x4001486")]
	[FieldOffset(Offset = "0x20")]
	private string _0024PfCcnE;

	[Token(Token = "0x4001487")]
	[FieldOffset(Offset = "0x28")]
	private int _0024ykaOax = -1;

	[Token(Token = "0x4001488")]
	[FieldOffset(Offset = "0x2C")]
	private float _0024NsQqwM;

	[Token(Token = "0x4001489")]
	[FieldOffset(Offset = "0x30")]
	private float _0024jlOQYp;

	[Token(Token = "0x17000227")]
	public int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001022")]
		[Address(RVA = "0x1A05D10", Offset = "0x1A01D10", Length = "0x8")]
		get
		{
			return _0024jLxwhC;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001023")]
		[Address(RVA = "0x1A05D18", Offset = "0x1A01D18", Length = "0x8")]
		private set
		{
			_0024jLxwhC = value;
		}
	}

	[Token(Token = "0x17000228")]
	public bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6001024")]
		[Address(RVA = "0x1A05D20", Offset = "0x1A01D20", Length = "0x8")]
		get
		{
			return _0024NVDzTe;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001025")]
		[Address(RVA = "0x1A05D28", Offset = "0x1A01D28", Length = "0x8")]
		private set
		{
			_0024NVDzTe = value;
		}
	}

	[Token(Token = "0x17000229")]
	public float _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6001026")]
		[Address(RVA = "0x1A05D30", Offset = "0x1A01D30", Length = "0x8")]
		get
		{
			return _0024RqQiAR;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001027")]
		[Address(RVA = "0x1A05D38", Offset = "0x1A01D38", Length = "0x8")]
		private set
		{
			_0024RqQiAR = value;
		}
	}

	[Token(Token = "0x1700022A")]
	public string _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6001028")]
		[Address(RVA = "0x1A05D40", Offset = "0x1A01D40", Length = "0x8")]
		get
		{
			return _0024PfCcnE;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001029")]
		[Address(RVA = "0x1A05D48", Offset = "0x1A01D48", Length = "0x8")]
		private set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600102A")]
	[Address(RVA = "0x1A05D50", Offset = "0x1A01D50", Length = "0x80")]
	public bool _0024ULzDlL(int _1, float _2)
	{
		bool flag = (byte)(~(_0024NVDzTe ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null || _0024ykaOax == _1)
		{
			return false;
		}
		object obj2 = this + 32;
		obj2 = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3-10]
		object obj3 = (nint)0 * (nint)(-32767);
		_ = 1;
		float num = _2 + 15f;
		object obj4 = obj3 >> 32;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3-10]
		object obj5 = obj4 + 0;
		object obj6 = obj5 >> 15;
		object obj7 = obj6 + obj5;
		object obj8 = obj7 - obj7;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3-10]
		object obj9 = 0 + obj8;
		object obj10 = obj9 + 1;
		// not recovered: Method not found @1833880
		return true;
	}

	[Token(Token = "0x600102B")]
	[Address(RVA = "0x1A05DD0", Offset = "0x1A01DD0", Length = "0x100")]
	public bool _0024hSSBGY(string _1, int _2, bool _3, float _4)
	{
		string text;
		if (~(_0024NVDzTe ? 1u : 0u) == 0)
		{
			if (_0024jLxwhC == _2)
			{
				float num = _0024RqQiAR;
				bool flag = _0024RqQiAR < _4;
				object obj = !flag;
				float num2 = _0024RqQiAR - _4;
				bool flag2 = num2 == 0f;
				object obj2 = ~obj;
				object obj3 = obj2 | flag2;
				if (obj3 == null && !string.IsNullOrEmpty(_1))
				{
					object obj4 = this + 32;
					text = (string)obj4;
					if (_3)
					{
						if (obj4 != null)
						{
							num = _4 - _0024jlOQYp;
							float num3 = num;
							// not recovered: Unmanaged memory load: [A1DF3C]
							if (!(num3 > 0f))
							{
								goto IL_026f;
							}
						}
						_0024PfCcnE = _1;
						// not recovered: Method not found @1833880
						text = _0024PfCcnE;
						_0024NsQqwM = _4;
						goto IL_026f;
					}
					if (_1 == (string)obj4)
					{
						obj4 = 0;
						// not recovered: Method not found @1833880
					}
				}
			}
			goto IL_00ce;
		}
		return false;
		IL_026f:
		bool flag3 = _1 != text;
		bool flag4 = !flag3;
		object obj5 = !flag4;
		if (obj5 == null)
		{
			_0024jlOQYp = _4;
			float num4 = _4 - _0024NsQqwM;
			float num5 = num4 - 1.25f;
			bool flag5 = num5 < 0f;
			object obj6 = (double)num4 ^ 1.25;
			object obj7 = num4 ^ num5;
			object obj8 = obj6 & obj7;
			bool flag6 = (nint)obj8 < 0;
			return flag5 == flag6;
		}
		goto IL_00ce;
		IL_00ce:
		return false;
	}

	[Token(Token = "0x600102C")]
	[Address(RVA = "0x1A05ED0", Offset = "0x1A01ED0", Length = "0x10")]
	public void _0024uSABkb()
	{
		object obj = this + 32;
		obj = 0;
		_ = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600102D")]
	[Address(RVA = "0x1A05EE0", Offset = "0x1A01EE0", Length = "0x10")]
	public _0024IHMgkT()
	{
	}
}
