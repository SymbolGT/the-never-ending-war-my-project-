using System;
using UnityEngine;

[Token(Token = "0x2000220")]
public class WarSounds : MonoBehaviour
{
	[Token(Token = "0x40016C7")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip[] whizzes;

	[Token(Token = "0x40016C8")]
	[FieldOffset(Offset = "0x28")]
	public AudioClip pumpBack;

	[Token(Token = "0x40016C9")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip pumpForward;

	[Token(Token = "0x40016CA")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip slideBack;

	[Token(Token = "0x40016CB")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip slideForward;

	[Token(Token = "0x40016CC")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip magOut;

	[Token(Token = "0x40016CD")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip magIn;

	[Token(Token = "0x40016CE")]
	[FieldOffset(Offset = "0x58")]
	public AudioClip shellIn;

	[Token(Token = "0x40016CF")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip[] casings;

	[Token(Token = "0x40016D0")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip impactDirt;

	[Token(Token = "0x40016D1")]
	[FieldOffset(Offset = "0x70")]
	public AudioClip impactWood;

	[Token(Token = "0x40016D2")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip[] impactHard;

	[Token(Token = "0x40016D3")]
	[FieldOffset(Offset = "0x80")]
	public AudioClip impactFlesh;

	[Token(Token = "0x40016D4")]
	[FieldOffset(Offset = "0x88")]
	public AudioClip dry;

	[Token(Token = "0x40016D5")]
	[FieldOffset(Offset = "0x90")]
	public AudioClip grab;

	[Token(Token = "0x40016D6")]
	[FieldOffset(Offset = "0x98")]
	public AudioClip pouch;

	[Token(Token = "0x40016D7")]
	[FieldOffset(Offset = "0xA0")]
	public AudioClip strap;

	[Token(Token = "0x40016D8")]
	[FieldOffset(Offset = "0xA8")]
	public AudioClip plate;

	[Token(Token = "0x40016D9")]
	[FieldOffset(Offset = "0xB0")]
	public AudioClip gore;

	[Token(Token = "0x40016DA")]
	[FieldOffset(Offset = "0xB8")]
	public AudioClip crack;

	[Token(Token = "0x40016DB")]
	[FieldOffset(Offset = "0xC0")]
	public AudioClip thud;

	[Token(Token = "0x40016DC")]
	[FieldOffset(Offset = "0xC8")]
	public AudioClip breechOpen;

	[Token(Token = "0x40016DD")]
	[FieldOffset(Offset = "0xD0")]
	public AudioClip breechClose;

	[Token(Token = "0x600123A")]
	[Address(RVA = "0x1A5903C", Offset = "0x1A5503C", Length = "0x49C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6A28]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CD6510]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD6518]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD64F0]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD64E8]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD63E8]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CD6500]
		object _7 = 0;
		// not recovered: Unmanaged memory load: [3CD6528]
		object _8 = 0;
		_0024qkqfQB((string)_, whizzes, 3);
		// not recovered: Unmanaged memory load: [3CD6770]
		object _9 = 0;
		// not recovered: Unmanaged memory load: [3CD66E0]
		object _10 = 0;
		_0024JmxsHp._0024lcOKnh((string)_2, pumpBack);
		_0024JmxsHp._0024lcOKnh((string)_3, pumpForward);
		_0024JmxsHp._0024lcOKnh((string)_4, slideBack);
		_0024JmxsHp._0024lcOKnh((string)_5, slideForward);
		_0024JmxsHp._0024lcOKnh((string)_6, magOut);
		_0024JmxsHp._0024lcOKnh((string)_7, magIn);
		_0024JmxsHp._0024lcOKnh((string)_8, shellIn);
		AudioClip[] array = casings;
		_0024qkqfQB(_3: (casings != null) ? array.Length : 0, _1: (string)_9, _2: casings);
		_0024JmxsHp._0024lcOKnh((string)_10, impactDirt);
		// not recovered: Unmanaged memory load: [3CD66E8]
		object _11 = 0;
		_0024JmxsHp._0024lcOKnh((string)_11, impactWood);
		// not recovered: Unmanaged memory load: [3CD6728]
		object _12 = 0;
		_0024JmxsHp._0024lcOKnh((string)_12, impactFlesh);
		// not recovered: Unmanaged memory load: [3CD64C8]
		object _13 = 0;
		_0024JmxsHp._0024lcOKnh((string)_13, dry);
		// not recovered: Unmanaged memory load: [3CD54F8]
		object _14 = 0;
		_0024JmxsHp._0024lcOKnh((string)_14, grab);
		// not recovered: Unmanaged memory load: [3CD63E0]
		object _15 = 0;
		_0024JmxsHp._0024lcOKnh((string)_15, pouch);
		// not recovered: Unmanaged memory load: [3CD63F8]
		object _16 = 0;
		_0024JmxsHp._0024lcOKnh((string)_16, strap);
		// not recovered: Unmanaged memory load: [3CD66F8]
		object _17 = 0;
		_0024JmxsHp._0024lcOKnh((string)_17, plate);
		// not recovered: Unmanaged memory load: [3CD6748]
		object _18 = 0;
		_0024JmxsHp._0024lcOKnh((string)_18, plate);
		// not recovered: Unmanaged memory load: [3CD68A0]
		object _19 = 0;
		_0024JmxsHp._0024lcOKnh((string)_19, gore);
		// not recovered: Unmanaged memory load: [3CD6700]
		object _20 = 0;
		_0024JmxsHp._0024lcOKnh((string)_20, crack);
		// not recovered: Unmanaged memory load: [3CD6760]
		object _21 = 0;
		_0024JmxsHp._0024lcOKnh((string)_21, thud);
		// not recovered: Unmanaged memory load: [3CD6520]
		object _22 = 0;
		_0024JmxsHp._0024lcOKnh((string)_22, breechOpen);
		// not recovered: Unmanaged memory load: [3CD6508]
		object _23 = 0;
		_0024JmxsHp._0024lcOKnh((string)_23, breechClose);
		AudioClip[] array2 = impactHard;
		if (impactHard == null || array2.Length == 0)
		{
			return;
		}
		if (array2.Length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD6738]
			object _24 = 0;
			_0024JmxsHp._0024lcOKnh((string)_24, array2[0]);
			// not recovered: Unmanaged memory load: [3CD8420]
			object _25 = 0;
			_0024qkqfQB((string)_25, impactHard, 2);
			// not recovered: Unmanaged memory load: [3CD69D0]
			object _26 = 0;
			_0024qkqfQB((string)_26, impactHard, 2);
			AudioClip[] array3 = impactHard;
			if (array3.Length != 0)
			{
				object obj = -4294967296L + array3.Length;
				object obj2 = (object)array3 + obj;
				// not recovered: Unmanaged memory load: [3CD66D0]
				object _27 = 0;
				// not recovered: Unmanaged memory load: [v317 @ X8_v38+20]
				_0024JmxsHp._0024lcOKnh((string)_27, (AudioClip)0);
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600123B")]
	[Address(RVA = "0x1A594D8", Offset = "0x1A554D8", Length = "0xFC")]
	private static void _0024qkqfQB(string _1, AudioClip[] _2, int _3)
	{
		if (_2 == null || _2.Length == 0 || _3 < 1)
		{
			return;
		}
		object obj = 0;
		int num = default;
		while (true)
		{
			string text = num.ToString();
			string _4 = _1 + text;
			int num2 = num / _2.Length;
			object obj2 = num2 * _2.Length;
			object obj3 = num - obj2;
			bool flag = (nint)obj3 < _2.Length;
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			object obj5 = (object)_2 + obj3;
			bool flag2 = obj == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj = 1;
			}
			// not recovered: Unmanaged memory load: [v191 @ X8_v8+20]
			_0024JmxsHp._0024lcOKnh(_4, (AudioClip)0);
			object obj7 = num + 1;
			if ((nint)obj7 >= _3)
			{
				return;
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600123C")]
	[Address(RVA = "0x1A595D4", Offset = "0x1A555D4", Length = "0x8")]
	public WarSounds()
	{
	}
}
