using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Deloadify;

[Serializable]
[Token(Token = "0x200028D")]
public class Report
{
	[Token(Token = "0x4001909")]
	[FieldOffset(Offset = "0x10")]
	public int v;

	[Token(Token = "0x400190A")]
	[FieldOffset(Offset = "0x18")]
	public string code;

	[Token(Token = "0x400190B")]
	[FieldOffset(Offset = "0x20")]
	public bool scanned;

	[Token(Token = "0x400190C")]
	[FieldOffset(Offset = "0x21")]
	public bool traced;

	[Token(Token = "0x400190D")]
	[FieldOffset(Offset = "0x28")]
	public List<string> root;

	[Token(Token = "0x400190E")]
	[FieldOffset(Offset = "0x30")]
	public List<string> hooks;

	[Token(Token = "0x400190F")]
	[FieldOffset(Offset = "0x38")]
	public List<string> libs;

	[Token(Token = "0x4001910")]
	[FieldOffset(Offset = "0x40")]
	public List<string> exec;

	[Token(Token = "0x4001911")]
	[FieldOffset(Offset = "0x48")]
	public List<string> patched;

	[Token(Token = "0x4001912")]
	[FieldOffset(Offset = "0x50")]
	public List<string> memory;

	[Token(Token = "0x4001913")]
	[FieldOffset(Offset = "0x58")]
	public List<string> drill;

	[Token(Token = "0x4001914")]
	[FieldOffset(Offset = "0x60")]
	public List<string> rules;

	[Token(Token = "0x4001915")]
	[FieldOffset(Offset = "0x68")]
	public List<FileCheck> files;

	[Token(Token = "0x4001916")]
	[FieldOffset(Offset = "0x70")]
	public HeadsetInfo headset;

	[Token(Token = "0x4001917")]
	[FieldOffset(Offset = "0x78")]
	public string raw;

	[Token(Token = "0x60013CA")]
	[Address(RVA = "0x1A773C0", Offset = "0x1A733C0", Length = "0x278")]
	internal void Pack()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		bool flag = raw == (string)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8B90]
		object obj3 = 0;
		v = 5;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj4 = default;
		bool flag3 = obj4 == null;
		int num = 0;
		int num2 = 7;
		NullReferenceException ex = default;
		if (!flag3)
		{
			bool flag4 = root == null;
			int num3 = 7;
			if (!flag4)
			{
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v217 @ X8_v33+40]
				num3 = 0;
				// not recovered: Method not found @1833984
				bool flag5 = ex == null;
				num = 0;
				// not recovered: Unmanaged memory load: [v217 @ X8_v33+40]
				num2 = 0;
				if (flag5)
				{
					goto IL_08e9;
				}
			}
			// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
			bool flag6 = (nint)0 == 0;
			num = 0;
			if (!flag6)
			{
				object obj6 = obj4 + 32;
				obj6 = root;
				// not recovered: Method not found @1833880
				bool flag7 = hooks == null;
				num3 = (int)root;
				if (!flag7)
				{
					object obj7 = obj4;
					// not recovered: Unmanaged memory load: [v283 @ X8_v32+40]
					num3 = 0;
					// not recovered: Method not found @1833984
					bool flag8 = ex == null;
					num = 0;
					// not recovered: Unmanaged memory load: [v283 @ X8_v32+40]
					num2 = 0;
					if (flag8)
					{
						goto IL_08e9;
					}
				}
				// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
				object obj8 = 0 & 0xFFFFFFFEL;
				bool flag9 = obj8 == null;
				num = 0;
				if (!flag9)
				{
					object obj9 = obj4 + 40;
					obj9 = hooks;
					// not recovered: Method not found @1833880
					bool flag10 = libs == null;
					num3 = (int)hooks;
					if (!flag10)
					{
						object obj10 = obj4;
						// not recovered: Unmanaged memory load: [v284 @ X8_v31+40]
						num3 = 0;
						// not recovered: Method not found @1833984
						bool flag11 = ex == null;
						num = 0;
						// not recovered: Unmanaged memory load: [v284 @ X8_v31+40]
						num2 = 0;
						if (flag11)
						{
							goto IL_08e9;
						}
					}
					// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
					bool flag12 = (nint)0 < (nint)2;
					object obj11 = !flag12;
					// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
					object obj12 = -2;
					bool flag13 = obj12 == null;
					object obj13 = ~obj11;
					object obj14 = obj13 | flag13;
					num = 0;
					if (obj14 == null)
					{
						object obj15 = obj4 + 48;
						obj15 = libs;
						// not recovered: Method not found @1833880
						bool flag14 = exec == null;
						num3 = (int)libs;
						if (!flag14)
						{
							object obj16 = obj4;
							// not recovered: Unmanaged memory load: [v285 @ X8_v30+40]
							num3 = 0;
							// not recovered: Method not found @1833984
							bool flag15 = ex == null;
							num = 0;
							// not recovered: Unmanaged memory load: [v285 @ X8_v30+40]
							num2 = 0;
							if (flag15)
							{
								goto IL_08e9;
							}
						}
						// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
						object obj17 = 0 & 0xFFFFFFFCL;
						bool flag16 = obj17 == null;
						num = 0;
						if (!flag16)
						{
							object obj18 = obj4 + 56;
							obj18 = exec;
							// not recovered: Method not found @1833880
							bool flag17 = patched == null;
							num3 = (int)exec;
							if (!flag17)
							{
								object obj19 = obj4;
								// not recovered: Unmanaged memory load: [v286 @ X8_v29+40]
								num3 = 0;
								// not recovered: Method not found @1833984
								bool flag18 = ex == null;
								num = 0;
								// not recovered: Unmanaged memory load: [v286 @ X8_v29+40]
								num2 = 0;
								if (flag18)
								{
									goto IL_08e9;
								}
							}
							// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
							bool flag19 = (nint)0 < (nint)4;
							object obj20 = !flag19;
							// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
							object obj21 = -4;
							bool flag20 = obj21 == null;
							object obj22 = ~obj20;
							object obj23 = obj22 | flag20;
							num = 0;
							if (obj23 == null)
							{
								object obj24 = obj4 + 64;
								obj24 = patched;
								// not recovered: Method not found @1833880
								bool flag21 = drill == null;
								num3 = (int)patched;
								if (!flag21)
								{
									object obj25 = obj4;
									// not recovered: Unmanaged memory load: [v287 @ X8_v28+40]
									num3 = 0;
									// not recovered: Method not found @1833984
									bool flag22 = ex == null;
									num = 0;
									// not recovered: Unmanaged memory load: [v287 @ X8_v28+40]
									num2 = 0;
									if (flag22)
									{
										goto IL_08e9;
									}
								}
								// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
								bool flag23 = (nint)0 < (nint)5;
								object obj26 = !flag23;
								// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
								object obj27 = -5;
								bool flag24 = obj27 == null;
								object obj28 = ~obj26;
								object obj29 = obj28 | flag24;
								num = 0;
								if (obj29 == null)
								{
									object obj30 = obj4 + 72;
									obj30 = drill;
									// not recovered: Method not found @1833880
									bool flag25 = rules == null;
									num3 = (int)drill;
									if (!flag25)
									{
										object obj31 = obj4;
										// not recovered: Unmanaged memory load: [v288 @ X8_v27+40]
										num3 = 0;
										// not recovered: Method not found @1833984
										bool flag26 = ex == null;
										num = 0;
										// not recovered: Unmanaged memory load: [v288 @ X8_v27+40]
										num2 = 0;
										if (flag26)
										{
											goto IL_08e9;
										}
									}
									// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
									bool flag27 = (nint)0 < (nint)6;
									object obj32 = !flag27;
									// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
									object obj33 = -6;
									bool flag28 = obj33 == null;
									object obj34 = ~obj32;
									object obj35 = obj34 | flag28;
									num = 0;
									if (obj35 == null)
									{
										object obj36 = obj4 + 80;
										obj36 = rules;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v116 @ X21_v14-38]
										object obj37 = 0;
										// not recovered: Unmanaged memory load: [v116 @ X21_v14-38]
										if ((nint)0 < (nint)1)
										{
											return;
										}
										object obj38 = obj4 + 32;
										num = 0;
										num3 = (int)rules;
										object obj39 = 0;
										while (true)
										{
											bool flag29 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj39) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj37);
											object obj40 = !flag29;
											if (obj40 != null)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v115 @ X21_v15+v212 @ X20_v9*8]
											object obj41 = 0;
											// not recovered: Unmanaged memory load: [v115 @ X21_v15+v212 @ X20_v9*8]
											bool flag30 = (nint)0 == 0;
											num2 = num3;
											if (!flag30)
											{
												// not recovered: Unmanaged memory load: [v209 @ X8_v25+18]
												num = 0;
												// not recovered: Unmanaged memory load: [v209 @ X8_v25+1C]
												object obj42 = (nint)0 + (nint)1;
												_ = 0;
												// not recovered: Unmanaged memory load: [v209 @ X8_v25+18]
												if ((nint)0 >= (nint)1)
												{
													// not recovered: Unmanaged memory load: [v209 @ X8_v25+10]
													nint num4 = 0;
													// not recovered: Unmanaged memory load: [v209 @ X8_v25+18]
													Array.Clear((Array)num4, 0, 0);
													num3 = 0;
												}
												// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
												obj37 = 0;
												obj39++;
												object obj43 = obj39;
												// not recovered: Unmanaged memory load: [v53 @ X0_v6+18]
												if ((nint)obj43 >= 0)
												{
													return;
												}
												continue;
											}
											goto IL_08db;
										}
									}
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			num2 = num3;
		}
		goto IL_08db;
		IL_08e9:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_08db:
		ex = new NullReferenceException();
		goto IL_08e9;
	}

	[Token(Token = "0x60013CB")]
	[Address(RVA = "0x1A76EC8", Offset = "0x1A72EC8", Length = "0x4F8")]
	internal unsafe List<string> Lines()
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B50]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD8B58]
		object obj3 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		// not recovered: Unknown call target operand: "SzArrayNew"
		System.__Canon _Canon = (System.__Canon)(object)root;
		System.__Canon _Canon2 = (System.__Canon)obj3;
		(System.__Canon, System.__Canon) tuple = ((System.__Canon)obj3, (System.__Canon)(object)root);
		object obj4 = default;
		bool flag = obj4 == null;
		NullReferenceException ex = null;
		object obj5 = 0;
		List<System.__Canon>.Enumerator enumerator3 = default;
		string text;
		List<System.__Canon>.Enumerator enumerator4 = default;
		NullReferenceException ex2;
		List<System.__Canon>.Enumerator enumerator;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v72 @ X0_v5+18]
			bool flag2 = (nint)0 == 0;
			ex = null;
			obj5 = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD8B70]
				object obj6 = 0;
				object obj7 = obj4 + 32;
				obj7 = 0;
				// not recovered: Method not found @1833880
				_Canon = (System.__Canon)(object)hooks;
				_Canon2 = (System.__Canon)obj6;
				(System.__Canon, System.__Canon) tuple2 = ((System.__Canon)obj6, (System.__Canon)(object)hooks);
				// not recovered: Unmanaged memory load: [v279 @ X22_v9-8]
				object obj8 = 0 & 0xFFFFFFFEL;
				bool flag3 = obj8 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				ex = null;
				obj5 = 0;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8B88]
					object obj9 = 0;
					object obj10 = obj4 + 48;
					obj10 = 0;
					// not recovered: Method not found @1833880
					_Canon = (System.__Canon)(object)libs;
					_Canon2 = (System.__Canon)obj9;
					(System.__Canon, System.__Canon) tuple3 = ((System.__Canon)obj9, (System.__Canon)(object)libs);
					// not recovered: Unmanaged memory load: [v363 @ X22_v11-18]
					bool flag4 = (nint)0 < (nint)2;
					object obj11 = !flag4;
					// not recovered: Unmanaged memory load: [v363 @ X22_v11-18]
					object obj12 = -2;
					bool flag5 = obj12 == null;
					object obj13 = ~obj11;
					object obj14 = obj13 | flag5;
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex = null;
					obj5 = 0;
					if (obj14 == null)
					{
						// not recovered: Unmanaged memory load: [3CD8B78]
						object obj15 = 0;
						object obj16 = obj4 + 64;
						obj16 = 0;
						// not recovered: Method not found @1833880
						_Canon = (System.__Canon)(object)exec;
						_Canon2 = (System.__Canon)obj15;
						(System.__Canon, System.__Canon) tuple4 = ((System.__Canon)obj15, (System.__Canon)(object)exec);
						// not recovered: Unmanaged memory load: [v364 @ X22_v13-28]
						object obj17 = 0 & 0xFFFFFFFCL;
						bool flag6 = obj17 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						ex = null;
						obj5 = 0;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [3CD8B68]
							object obj18 = 0;
							object obj19 = obj4 + 80;
							obj19 = 0;
							// not recovered: Method not found @1833880
							_Canon = (System.__Canon)(object)patched;
							_Canon2 = (System.__Canon)obj18;
							(System.__Canon, System.__Canon) tuple5 = ((System.__Canon)obj18, (System.__Canon)(object)patched);
							// not recovered: Unmanaged memory load: [v365 @ X22_v15-38]
							bool flag7 = (nint)0 < (nint)4;
							object obj20 = !flag7;
							// not recovered: Unmanaged memory load: [v365 @ X22_v15-38]
							object obj21 = -4;
							bool flag8 = obj21 == null;
							object obj22 = ~obj20;
							object obj23 = obj22 | flag8;
							enumerator = (List<System.__Canon>.Enumerator)0;
							ex = null;
							obj5 = 0;
							if (obj23 == null)
							{
								// not recovered: Unmanaged memory load: [3CD8B60]
								object obj24 = 0;
								object obj25 = obj4 + 96;
								obj25 = 0;
								// not recovered: Method not found @1833880
								_Canon = (System.__Canon)(object)rules;
								_Canon2 = (System.__Canon)obj24;
								(System.__Canon, System.__Canon) tuple6 = ((System.__Canon)obj24, (System.__Canon)(object)rules);
								// not recovered: Unmanaged memory load: [v366 @ X22_v17-48]
								bool flag9 = (nint)0 < (nint)5;
								object obj26 = !flag9;
								// not recovered: Unmanaged memory load: [v366 @ X22_v17-48]
								object obj27 = -5;
								bool flag10 = obj27 == null;
								object obj28 = ~obj26;
								object obj29 = obj28 | flag10;
								enumerator = (List<System.__Canon>.Enumerator)0;
								ex = null;
								obj5 = 0;
								if (obj29 == null)
								{
									// not recovered: Unmanaged memory load: [3CD4DA8]
									object obj30 = 0;
									object obj31 = obj4 + 112;
									obj31 = 0;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v628 @ X22_v19-58]
									object obj32 = 0;
									// not recovered: Unmanaged memory load: [v628 @ X22_v19-58]
									bool flag11 = (nint)0 < (nint)1;
									enumerator = (List<System.__Canon>.Enumerator)0;
									ex = null;
									obj5 = 0;
									_Canon2 = null;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [3CD71C0]
										object obj33 = 0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										ex = null;
										obj5 = 0;
										_Canon2 = null;
										object obj34 = 0;
										bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
										object obj35 = !flag12;
										if (obj35 != null)
										{
											goto IL_09a9;
										}
										object obj36 = obj4 + obj34;
										// not recovered: Unmanaged memory load: [v256 @ X8_v20+28]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v256 @ X8_v20+28]
											List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)0).GetEnumerator();
											while (enumerator3.MoveNext())
											{
												// not recovered: Unmanaged memory load: [v256 @ X8_v20+20]
												text = (string)0 + (string)obj33 + null;
												if (list != null)
												{
													System.__Canon[] items = list._items;
													object obj37 = obj30;
													int version = list._version + 1;
													list._version = version;
													if (list._items != null)
													{
														bool flag13 = list._size < items.Length;
														object obj38 = !flag13;
														if (obj38 == null)
														{
															int size = list._size + 1;
															list._size = size;
															bool flag14 = list._size < items.Length;
															object obj39 = !flag14;
															if (obj39 == null)
															{
																object obj40 = list._items + list._size;
																object obj41 = obj40 + 32;
																obj41 = text;
																// not recovered: Method not found @1833880
																obj5 = 0;
																_Canon = null;
																continue;
															}
															goto IL_07ff;
														}
														// not recovered: Unmanaged memory load: [v708 @ X9_v16+38]
														object obj42 = 0;
														// not recovered: Unmanaged memory load: [v724 @ X8_v28+58]
														_Canon = (System.__Canon)0;
														list.AddWithResize((System.__Canon)(object)text);
														obj5 = 0;
														continue;
													}
												}
												goto IL_07c3;
											}
											// not recovered: Method not found @277284C
											enumerator = enumerator4;
											ex = (NullReferenceException)(&enumerator3);
											_Canon2 = null;
											ex2 = (NullReferenceException)(&enumerator3);
											goto IL_09c5;
										}
									}
									else
									{
										if (~(traced ? 1u : 0u) != 0)
										{
											goto IL_09a4;
										}
										if (list != null)
										{
											// not recovered: Unmanaged memory load: [3CD8B80]
											object obj43 = 0;
											System.__Canon[] items2 = list._items;
											_Canon2 = (System.__Canon)obj43;
											int version2 = list._version + 1;
											list._version = version2;
											if (list._items != null)
											{
												bool flag15 = list._size < items2.Length;
												object obj44 = !flag15;
												if (obj44 == null)
												{
													int size2 = list._size + 1;
													list._size = size2;
													bool flag16 = list._size < items2.Length;
													object obj45 = !flag16;
													if (obj45 != null)
													{
														goto IL_09a9;
													}
													object obj46 = list._items + list._size;
													object obj47 = obj46 + 32;
													obj47 = obj43;
													// not recovered: Method not found @1833880
												}
												else
												{
													list.AddWithResize((System.__Canon)obj43);
												}
												goto IL_09a4;
											}
										}
									}
									goto IL_09b7;
								}
							}
						}
					}
				}
			}
			goto IL_09a9;
		}
		goto IL_09b7;
		IL_09a4:
		return (List<string>)(object)list;
		IL_09b7:
		ex2 = new NullReferenceException();
		goto IL_09c5;
		IL_09a9:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_09b7;
		IL_09c5:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex4 = new OutOfMemoryException();
		goto IL_0a51;
		IL_0a51:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		List<string> result = default;
		return result;
		IL_07ff:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		enumerator = enumerator4;
		ex = (NullReferenceException)(&enumerator3);
		obj5 = 0;
		_Canon = null;
		_Canon2 = (System.__Canon)(object)text;
		ex4 = (OutOfMemoryException)(object)ex5;
		goto IL_0a51;
		IL_07c3:
		NullReferenceException ex6 = new NullReferenceException();
		enumerator = enumerator4;
		ex = (NullReferenceException)(&enumerator3);
		obj5 = 0;
		_Canon = null;
		_Canon2 = (System.__Canon)(object)text;
		ex4 = (OutOfMemoryException)(object)ex6;
		goto IL_0a51;
	}

	[Token(Token = "0x60013CC")]
	[Address(RVA = "0x1A81208", Offset = "0x1A7D208", Length = "0x250")]
	public Report()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD8A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD8E50]
		object obj4 = 0;
		v = 4;
		object obj5 = this + 24;
		obj5 = obj;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 40;
		obj6 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj7 = this + 48;
		obj7 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj8 = this + 56;
		obj8 = list3;
		// not recovered: Method not found @1833880
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj9 = this + 64;
		obj9 = list4;
		// not recovered: Method not found @1833880
		List<System.__Canon> list5 = new List<System.__Canon>();
		object obj10 = this + 72;
		obj10 = list5;
		// not recovered: Method not found @1833880
		List<System.__Canon> list6 = new List<System.__Canon>();
		object obj11 = this + 80;
		obj11 = list6;
		// not recovered: Method not found @1833880
		List<System.__Canon> list7 = new List<System.__Canon>();
		object obj12 = this + 88;
		obj12 = list7;
		// not recovered: Method not found @1833880
		List<System.__Canon> list8 = new List<System.__Canon>();
		object obj13 = this + 96;
		obj13 = list8;
		// not recovered: Method not found @1833880
		List<System.__Canon> list9 = new List<System.__Canon>();
		object obj14 = this + 104;
		obj14 = list9;
		// not recovered: Method not found @1833880
		HeadsetInfo headsetInfo = new HeadsetInfo();
		object obj15 = this + 112;
		obj15 = headsetInfo;
		// not recovered: Method not found @1833880
		object obj16 = this + 120;
		obj16 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
