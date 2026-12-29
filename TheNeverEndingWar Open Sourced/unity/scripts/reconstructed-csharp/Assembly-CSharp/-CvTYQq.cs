using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

[Token(Token = "0x20001E8")]
public sealed class _0024CvTYQq
{
	[Token(Token = "0x400144E")]
	public const byte _0024NXMiqO = 62;

	[Token(Token = "0x400144F")]
	[FieldOffset(Offset = "0x10")]
	private readonly string[] _0024PaBRSF;

	[Token(Token = "0x4001450")]
	[FieldOffset(Offset = "0x18")]
	private readonly float[] _0024HBjpFK;

	[Token(Token = "0x4001451")]
	[FieldOffset(Offset = "0x20")]
	private readonly byte[] _0024HYvhoU;

	[Token(Token = "0x4001452")]
	[FieldOffset(Offset = "0x28")]
	private string _0024qJMTcN;

	[Token(Token = "0x4001453")]
	[FieldOffset(Offset = "0x30")]
	private string _0024UKjRdG;

	[Token(Token = "0x4001454")]
	[FieldOffset(Offset = "0x38")]
	private int _0024KpVmIE;

	[Token(Token = "0x4001455")]
	[FieldOffset(Offset = "0x3C")]
	private float _0024rNtmZz;

	[Token(Token = "0x4001456")]
	[FieldOffset(Offset = "0x40")]
	private float _0024ilLrlx;

	[Token(Token = "0x4001457")]
	[FieldOffset(Offset = "0x44")]
	private float _0024AGKSWI;

	[Token(Token = "0x17000225")]
	public bool _0024ZMneaX
	{
		[Token(Token = "0x600100A")]
		[Address(RVA = "0x1A02F7C", Offset = "0x19FEF7C", Length = "0xA0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
			object obj3 = 0;
			string _ = _0024UKjRdG;
			// not recovered: Unmanaged memory load: [v64 @ X8_v7+10]
			return _0024Pfhiuy(_, 0);
		}
	}

	[Token(Token = "0x17000226")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x600100B")]
		[Address(RVA = "0x1A0301C", Offset = "0x19FF01C", Length = "0x148")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v140 @ X0_v13+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v63 @ X8_v7+10]
			object obj4 = 0 & 0x80000000L;
			bool flag = obj4 == null;
			object obj5 = !flag;
			object obj10;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [v140 @ X0_v13+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v155 @ X8_v15+10]
				if ((nint)0 <= (nint)1)
				{
					string[] array = _0024PaBRSF;
					if (_0024PaBRSF != null)
					{
						// not recovered: Unmanaged memory load: [v140 @ X0_v13+98]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v203 @ X8_v21+10]
						bool flag2 = (nint)0 < (nint)array.Length;
						object obj8 = !flag2;
						if (obj8 == null)
						{
							string[] array2 = _0024PaBRSF;
							// not recovered: Unmanaged memory load: [v203 @ X8_v21+10]
							object obj9 = array2 + 0;
							// not recovered: Unmanaged memory load: [v207 @ X8_v23+20]
							obj10 = 0;
							// not recovered: Unmanaged memory load: [v207 @ X8_v23+20]
							if ((nint)0 != 0)
							{
								bool flag3 = _0024ZMneaX;
								obj10 = (flag3 ? 1 : 0) ^ 1;
							}
							goto IL_011e;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
					return (byte)(int)ex2 != 0;
				}
			}
			obj10 = 0;
			goto IL_011e;
			IL_011e:
			return (byte)(obj10 & 1) != 0;
		}
	}

	[Token(Token = "0x6001008")]
	[Address(RVA = "0x1A02E84", Offset = "0x19FEE84", Length = "0x84")]
	public void _0024ooNcUs()
	{
		object obj = this + 40;
		obj = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v12 @ X21_v2-18]
		object obj2 = 0;
		_ = 4294967295L;
		// not recovered: Unmanaged memory load: [v29 @ X20_v1+18]
		object obj3 = 0 & 0xFFFFFFFEL;
		if (obj3 != null)
		{
			object obj4 = obj2 + 40;
			obj4 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v59 @ X21_v6-10]
			if ((nint)0 != 0)
			{
				object obj5 = obj2 + 32;
				obj5 = 0;
				// not recovered: Method not found @1833880
				_0024ilLrlx = 0f;
				_0024rNtmZz = 0f;
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001009")]
	[Address(RVA = "0x1A02F08", Offset = "0x19FEF08", Length = "0x74")]
	public bool _0024Pfhiuy(string _1, int _2)
	{
		bool flag = _2 < 1;
		object obj = !flag;
		object obj2 = _2 - 1;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		if (obj4 != null || string.IsNullOrEmpty(_1))
		{
			return false;
		}
		string[] array = _0024PaBRSF;
		if (_0024PaBRSF != null)
		{
			bool flag3 = array.Length < _2;
			object obj5 = !flag3;
			object obj6 = array.Length - _2;
			bool flag4 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag4;
			if (obj8 == null)
			{
				object obj9 = _0024PaBRSF + _2;
				// not recovered: Unmanaged memory load: [v50 @ X8_v2+20]
				return (string)0 == _1;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x600100C")]
	[Address(RVA = "0x1A03164", Offset = "0x19FF164", Length = "0x154")]
	private void _0024pHgHhv(string _1, int _2)
	{
		object obj = -_2;
		object obj2 = 32;
		object obj3 = -2;
		while (true)
		{
			object obj4 = obj + obj3;
			string[] array = _0024PaBRSF;
			object obj5 = obj4 + 2;
			bool flag = obj5 == null;
			object obj6 = !flag;
			if (obj6 == null)
			{
				if (_0024PaBRSF != null)
				{
					bool flag2 = array.Length < _2;
					object obj7 = !flag2;
					object obj8 = array.Length - _2;
					bool flag3 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag3;
					if (obj10 != null)
					{
						break;
					}
					object obj11 = _0024PaBRSF + _2;
					// not recovered: Unmanaged memory load: [v159 @ X8_v9+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v159 @ X8_v9+20]
						bool flag4 = (string)0 != _1;
						bool flag5 = !flag4;
						object obj12 = !flag5;
						if (obj12 != null)
						{
							goto IL_046c;
						}
					}
					float[] array2 = _0024HBjpFK;
					float time = Time.time;
					if (_0024HBjpFK != null)
					{
						bool flag6 = array2.Length < _2;
						object obj13 = !flag6;
						object obj14 = array2.Length - _2;
						bool flag7 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag7;
						if (obj16 != null)
						{
							break;
						}
						object obj17 = _0024HBjpFK + _2;
						string[] array3 = _0024PaBRSF;
						if (_0024PaBRSF != null)
						{
							bool flag8 = array3.Length < _2;
							object obj18 = !flag8;
							object obj19 = array3.Length - _2;
							bool flag9 = obj19 == null;
							object obj20 = ~obj18;
							object obj21 = obj20 | flag9;
							if (obj21 != null)
							{
								break;
							}
							object obj22 = _0024PaBRSF + _2;
							// not recovered: Unmanaged memory load: [v283 @ X8_v13+20]
							bool flag10 = (string)0 == _1;
							bool flag11 = !flag10;
							object obj23 = !flag11;
							if (obj23 != null)
							{
								goto IL_046c;
							}
							string[] array4 = _0024PaBRSF;
							if (_0024PaBRSF != null)
							{
								bool flag12 = array4.Length < _2;
								object obj24 = !flag12;
								object obj25 = array4.Length - _2;
								bool flag13 = obj25 == null;
								object obj26 = ~obj24;
								object obj27 = obj26 | flag13;
								if (obj27 != null)
								{
									break;
								}
								object obj28 = _0024PaBRSF + _2;
								object obj29 = obj28 + 32;
								obj29 = _1;
								object obj30 = 0;
								string text = _1;
								goto IL_048d;
							}
						}
					}
				}
			}
			else if (_0024PaBRSF != null)
			{
				float[] array2 = (float[])(obj3 + 2);
				bool flag14 = (nint)array2 < array.Length;
				object obj31 = !flag14;
				if (obj31 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v77 @ X8_v3 (System.String[])+v70 @ X24_v2]
				if (!((string)0 == _1))
				{
					goto IL_046c;
				}
				string[] array5 = _0024PaBRSF;
				if (_0024PaBRSF != null)
				{
					bool flag15 = (nint)array2 < array5.Length;
					object obj32 = !flag15;
					if (obj32 != null)
					{
						break;
					}
					object obj29 = (object)_0024PaBRSF + obj2;
					_ = 0;
					object obj30 = 0;
					string text = null;
					goto IL_048d;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
			IL_048d:
			// not recovered: Method not found @1833880
			_0024ilLrlx = 0f;
			goto IL_046c;
			IL_046c:
			obj3++;
			obj2 += 8;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600100D")]
	[Address(RVA = "0x1A032B8", Offset = "0x19FF2B8", Length = "0x618")]
	public void _0024PuyfZU(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v74 @ X8_v7+98]
		object obj4 = 0;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v101 @ X0_v7+98]
		object obj6 = 0;
		bool flag3;
		object obj11;
		if ((bool)(UnityEngine.Object)obj4)
		{
			if (obj4 == null)
			{
				goto IL_0af7;
			}
			if (((RoomManager)obj4)._0024WGppCI && (bool)(UnityEngine.Object)obj6)
			{
				string value = ((RoomManager)obj4)._0024COwAOF;
				if (!string.IsNullOrEmpty(value))
				{
					object obj7 = this + 40;
					string text = ((RoomManager)obj4)._0024COwAOF;
					if ((string)obj7 != text)
					{
						_0024ooNcUs();
						string text2 = ((RoomManager)obj4)._0024COwAOF;
						_0024qJMTcN = text2;
						// not recovered: Method not found @1833880
						if (obj6 == null)
						{
							goto IL_0af7;
						}
						string text3 = ((PlayerNetwork)obj6)._0024RNniif;
						object obj8 = this + 48;
						obj8 = text3;
						// not recovered: Method not found @1833880
					}
					object obj9 = this + 48;
					if (string.IsNullOrEmpty((string)obj9))
					{
						if (obj6 == null)
						{
							goto IL_0af7;
						}
						string text4 = ((PlayerNetwork)obj6)._0024RNniif;
						obj9 = text4;
						// not recovered: Method not found @1833880
					}
					bool flag = string.IsNullOrEmpty((string)obj9);
					bool flag2 = !flag;
					object obj10 = !flag2;
					if (obj10 != null)
					{
						return;
					}
					string text5 = (string)obj9;
					if (obj9 != null)
					{
						if (text5._stringLength > 64)
						{
							return;
						}
						flag3 = (string)obj7 == (string)obj9;
						int num2;
						if (!flag3)
						{
							float time = Time.time;
							float num = _0024AGKSWI;
							bool flag4 = time < _0024AGKSWI;
							num2 = 0;
							if (!flag4)
							{
								if (_0024PaBRSF == null)
								{
									goto IL_0af7;
								}
								// not recovered: Method not found @15D4AC4
								// not recovered: Method not found @15D4AC4
								num2 = 0;
								text5 = null;
							}
							obj11 = 0;
							goto IL_0ba8;
						}
						// not recovered: Unmanaged memory load: [3CD48A0]
						object obj12 = 0;
						num2 = 0;
						object obj13 = 0;
						obj11 = 0;
						bool flag5 = flag3;
						object obj14 = 1;
						while (true)
						{
							string[] array = _0024PaBRSF;
							if (_0024PaBRSF == null)
							{
								break;
							}
							bool flag6 = (nint)obj13 < array.Length;
							object obj15 = !flag6;
							if (obj15 == null)
							{
								object obj16 = (object)_0024PaBRSF + obj13;
								// not recovered: Unmanaged memory load: [v674 @ X8_v41+20]
								if ((nint)0 != 0)
								{
									float time2 = Time.time;
									float[] array2 = _0024HBjpFK;
									if (_0024HBjpFK == null)
									{
										break;
									}
									bool flag7 = (nint)obj13 < array2.Length;
									object obj17 = !flag7;
									if (obj17 != null)
									{
										goto IL_0b05;
									}
									object obj18 = (object)_0024HBjpFK + obj13;
									// not recovered: Unmanaged memory load: [v780 @ X8_v45+20]
									float num = 0f;
									float num3 = time2;
									// not recovered: Unmanaged memory load: [v780 @ X8_v45+20]
									float time = num3 - 0f;
									bool flag8 = (double)time > 6.0;
									object obj19 = obj11;
									if (!flag8)
									{
										text5 = (string)obj9;
										// not recovered: Unmanaged memory load: [v674 @ X8_v41+20]
										if ((string)0 == (string)obj9)
										{
											bool flag9 = obj11 == null;
											object obj20 = !flag9;
											if (obj20 == null)
											{
												obj11 = 1;
											}
											object obj21 = obj12;
											// not recovered: Unmanaged memory load: [v874 @ X0_v87+98]
											object obj22 = 0;
											// not recovered: Unmanaged memory load: [v871 @ X8_v55+10]
											flag5 = false;
										}
										else
										{
											bool flag10 = obj11 == null;
											object obj23 = !flag10;
											if (obj23 == null)
											{
												obj11 = 1;
											}
											// not recovered: Unmanaged memory load: [v674 @ X8_v41+20]
											int num4 = Teams._0024ZLvRZY((string)0);
											text5 = null;
											flag5 = (byte)num4 != 0;
										}
										bool flag11 = (nint)obj13 == (flag5 ? 1 : 0);
										obj19 = obj11;
										num2 = 0;
										if (flag11)
										{
											goto IL_0577;
										}
									}
									// not recovered: Unmanaged memory load: [v674 @ X8_v41+20]
									_0024pHgHhv((string)0, -1);
									num2 = -1;
									obj11 = obj19;
									// not recovered: Unmanaged memory load: [v674 @ X8_v41+20]
									text5 = (string)0;
									flag5 = (byte)(int)this != 0;
								}
								goto IL_0577;
							}
							goto IL_0b05;
							IL_0577:
							object obj24 = obj14 & 1;
							bool flag12 = obj24 == null;
							object obj25 = !flag12;
							obj13 = 1;
							obj14 = 0;
							if (obj25 != null)
							{
								continue;
							}
							goto IL_0ba8;
						}
					}
					goto IL_0af7;
				}
			}
		}
		if (_0024qJMTcN != null)
		{
			_0024ooNcUs();
		}
		return;
		IL_07c2:
		float time3 = Time.time;
		if (time3 < _0024ilLrlx)
		{
			return;
		}
		float time4 = Time.time;
		float num5 = time4 + 1f;
		_0024ilLrlx = num5;
		int num6;
		if (_0024HYvhoU != null)
		{
			byte[] array3 = default;
			array3[0] = 62;
			if (_0024HYvhoU != null)
			{
				byte[] array4 = default;
				array4[1] = 3;
				string[] array5 = _0024PaBRSF;
				if (_0024PaBRSF != null)
				{
					if (array5.Length >= 1)
					{
						object obj26 = array5.Length & 0xFFFFFFFFL;
						object obj27 = _0024PaBRSF + 32;
						object obj28 = 0;
						num6 = 2;
						object obj31 = default;
						while (true)
						{
							bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26);
							object obj29 = !flag13;
							if (obj29 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v289 @ X25_v9+v298 @ X24_v12*8]
							string text6 = (string)0;
							// not recovered: Unmanaged memory load: [v289 @ X25_v9+v298 @ X24_v12*8]
							if ((nint)0 != 0)
							{
								Encoding aSCII = Encoding.ASCII;
								if (aSCII == null)
								{
									goto IL_0af7;
								}
								nint num7 = (nint)aSCII;
								object obj30 = num6 + 1;
								// not recovered: Indirect call: [v928 @ X8_v31 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)
								int num2 = 0;
							}
							else
							{
								obj31 = 0;
							}
							byte[] array6 = _0024HYvhoU;
							if (_0024HYvhoU == null)
							{
								goto IL_0af7;
							}
							bool flag14 = num6 < array6.Length;
							object obj32 = !flag14;
							if (obj32 != null)
							{
								break;
							}
							object obj33 = _0024HYvhoU + num6;
							obj28++;
							object obj34 = num6 + obj31;
							num6 = obj34 + 1;
							obj26 = array5.Length;
							if ((nint)obj28 < array5.Length)
							{
								continue;
							}
							goto IL_0c36;
						}
						goto IL_0b05;
					}
					num6 = 2;
					goto IL_0c36;
				}
			}
		}
		goto IL_0af7;
		IL_075f:
		int num8;
		_0024KpVmIE = num8;
		float time5 = Time.time;
		float num9 = time5 + 1f;
		_0024rNtmZz = num9;
		if (flag3)
		{
			_0024pHgHhv(_0024UKjRdG, num8);
			goto IL_07c2;
		}
		if (_0024HYvhoU != null)
		{
			byte[] array7 = default;
			array7[0] = 62;
			if (_0024HYvhoU != null)
			{
				object obj35 = num8 + 1;
				byte[] array8 = default;
				array8[1] = (byte)(int)obj35;
				if (obj6 != null)
				{
					((PlayerNetwork)obj6)._0024QVlDOa(_0024qJMTcN, _0024HYvhoU, 2, true);
					return;
				}
			}
		}
		goto IL_0af7;
		IL_0b05:
		throw new IndexOutOfRangeException();
		IL_0ba8:
		if (!_1 || Traitors._0024RNniif)
		{
			num8 = -1;
		}
		else
		{
			bool flag15 = obj11 == null;
			object obj36 = !flag15;
			if (obj36 == null)
			{
			}
			// not recovered: Method not found @19B713C
			int num10 = default;
			num8 = num10;
		}
		if (num8 != _0024KpVmIE)
		{
			goto IL_075f;
		}
		int num11 = (int)(num8 & 0x80000000L);
		bool flag16 = num11 == 0;
		object obj37 = !flag16;
		if (obj37 == null)
		{
			float time6 = Time.time;
			if (!(time6 < _0024rNtmZz))
			{
				goto IL_075f;
			}
		}
		bool flag17 = !flag3;
		object obj38 = !flag17;
		if (obj38 == null)
		{
			return;
		}
		goto IL_07c2;
		IL_0af7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0b05;
		IL_0c36:
		if (obj6 != null)
		{
			((PlayerNetwork)obj6)._0024JyIUcS(_0024HYvhoU, num6, true);
			return;
		}
		goto IL_0af7;
	}

	[Token(Token = "0x600100E")]
	[Address(RVA = "0x1A038D0", Offset = "0x19FF8D0", Length = "0x2EC")]
	public void _0024OGYJrV(string _1, byte[] _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		if (obj3 != null)
		{
			if (!((RoomManager)obj3)._0024WGppCI || _0024qJMTcN == null)
			{
				return;
			}
			string text = ((RoomManager)obj3)._0024COwAOF;
			bool flag = text != _0024qJMTcN;
			int num = default;
			if (num < 2)
			{
				return;
			}
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				return;
			}
			if (_0024qJMTcN == _0024UKjRdG)
			{
				if (num != 2)
				{
					return;
				}
				if (_2 != null)
				{
					bool flag3 = _2[1] < 2;
					object obj5 = !flag3;
					object obj6 = _2[1] - 2;
					bool flag4 = obj6 == null;
					object obj7 = !flag4;
					object obj8 = obj5 & obj7;
					if (obj8 != null)
					{
						return;
					}
					bool flag5 = string.IsNullOrEmpty(_1);
					bool flag6 = !flag5;
					object obj9 = !flag6;
					if (obj9 != null)
					{
						return;
					}
					if (_1 != null)
					{
						if (_1._stringLength > 64)
						{
							return;
						}
						int num2 = _2[1] - 1;
						if (_2[1] != 0)
						{
							int num3 = Teams._0024ZLvRZY(_1);
							if (num3 != num2)
							{
								return;
							}
						}
						_0024pHgHhv(_1, num2);
						return;
					}
				}
			}
			else
			{
				if (_1 != _0024qJMTcN)
				{
					return;
				}
				if (_2 != null)
				{
					bool flag7 = _2.Length < 1;
					object obj10 = !flag7;
					object obj11 = _2.Length - 1;
					bool flag8 = obj11 == null;
					object obj12 = ~obj10;
					object obj13 = obj12 | flag8;
					if (obj13 == null)
					{
						bool flag9 = num < 4;
						object obj14 = !flag9;
						object obj15 = ~obj14;
						if (obj15 != null || _2[1] != 3)
						{
							return;
						}
						bool flag10 = _2[2] < 64;
						object obj16 = !flag10;
						object obj17 = _2[2] - 64;
						bool flag11 = obj17 == null;
						object obj18 = !flag11;
						object obj19 = obj16 & obj18;
						if (obj19 != null)
						{
							return;
						}
						object obj20 = _2[2] + 4;
						bool flag12 = (nint)obj20 < num;
						object obj21 = !flag12;
						object obj22 = obj20 - num;
						bool flag13 = obj22 == null;
						object obj23 = !flag13;
						object obj24 = obj21 & obj23;
						if (obj24 != null)
						{
							return;
						}
						object obj25 = _2[2] + 3;
						bool flag14 = (nint)obj25 < _2.Length;
						object obj26 = !flag14;
						if (obj26 == null)
						{
							object obj27 = (object)_2 + obj25;
							// not recovered: Unmanaged memory load: [v252 @ X8_v14+20]
							bool flag15 = (nint)0 < (nint)64;
							object obj28 = !flag15;
							// not recovered: Unmanaged memory load: [v252 @ X8_v14+20]
							object obj29 = -64;
							bool flag16 = obj29 == null;
							object obj30 = !flag16;
							object obj31 = obj28 & obj30;
							if (obj31 != null)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v252 @ X8_v14+20]
							object obj32 = obj20 + 0;
							if ((nint)obj32 != num)
							{
								return;
							}
							if (_2[2] != 0)
							{
								Encoding aSCII = Encoding.ASCII;
								if (aSCII == null)
								{
									goto IL_0726;
								}
								nint num4 = (nint)aSCII;
								// not recovered: Unmanaged memory load: [v470 @ X8_v19 (Il2CppClass<System.Text.Encoding>)+368]
								nint num5 = 0;
								// not recovered: Indirect call: [v470 @ X8_v19 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
								num = _2[2];
								object obj34 = default;
								object obj33 = obj34;
							}
							else
							{
								object obj33 = 0;
							}
							if (_0024PaBRSF != null)
							{
								// not recovered: Method not found @15D4AC4
								// not recovered: Unmanaged memory load: [v252 @ X8_v14+20]
								if ((nint)0 != 0)
								{
									Encoding aSCII2 = Encoding.ASCII;
									if (aSCII2 == null)
									{
										goto IL_0726;
									}
									nint num6 = (nint)aSCII2;
									// not recovered: Unmanaged memory load: [v484 @ X8_v18 (Il2CppClass<System.Text.Encoding>)+368]
									nint num5 = 0;
									// not recovered: Indirect call: [v484 @ X8_v18 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
									// not recovered: Unmanaged memory load: [v252 @ X8_v14+20]
									num = 0;
									object obj36 = default;
									object obj35 = obj36;
								}
								else
								{
									object obj35 = 0;
								}
								if (_0024PaBRSF != null)
								{
									// not recovered: Method not found @15D4AC4
									float time = Time.time;
									float num7 = time + 3.5f;
									_0024AGKSWI = num7;
									return;
								}
							}
							goto IL_0726;
						}
					}
					goto IL_0734;
				}
			}
		}
		goto IL_0726;
		IL_0726:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0734;
		IL_0734:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600100F")]
	[Address(RVA = "0x1A03BBC", Offset = "0x19FFBBC", Length = "0xD4")]
	public _0024CvTYQq()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = this + 16;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = this + 24;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj8 = this + 32;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		_0024KpVmIE = -1;
		base._002Ector();
	}
}
