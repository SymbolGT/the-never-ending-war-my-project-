using System;
using System.Collections.Generic;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200004D")]
public class GaseousArray
{
	[Token(Token = "0x200004E")]
	public class Databomb
	{
		[Token(Token = "0x4000168")]
		[FieldOffset(Offset = "0x10")]
		private long[] data;

		[Token(Token = "0x6000247")]
		[Address(RVA = "0x1C215B8", Offset = "0x1C1D5B8", Length = "0xA0")]
		public Databomb()
		{
			// not recovered: Unmanaged memory load: [3CE3BB0]
			object obj = 0;
			base._002Ector();
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj2 = this + 16;
			object obj3 = default;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj2;
				if (obj2 != null)
				{
					object obj6 = obj4;
					// not recovered: Unmanaged memory load: [v86 @ X10_v2+18]
					bool flag = (nint)obj6 < 0;
					object obj7 = !flag;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj2 + obj4;
					obj4++;
					_ = 1;
					if ((nint)obj4 == 512)
					{
						return;
					}
					continue;
				}
				NullReferenceException ex = new NullReferenceException();
				break;
			}
			throw new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x10")]
	private List<List<Databomb>> primaryContainer;

	[Token(Token = "0x6000244")]
	[Address(RVA = "0x1C21024", Offset = "0x1C1D024", Length = "0x88")]
	public GaseousArray()
	{
		// not recovered: Unmanaged memory load: [3CE3B58]
		object obj = 0;
		base._002Ector();
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 16;
		obj2 = list;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000245")]
	[Address(RVA = "0x1C210AC", Offset = "0x1C1D0AC", Length = "0x50C")]
	public void grow(int goalGB)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		bool flag = array == null;
		string text = (string)5;
		NullReferenceException ex2;
		if (!flag)
		{
			bool flag2 = array.Length == 0;
			text = (string)5;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE3B88]
				object obj2 = 0;
				object obj3 = array + 32;
				obj3 = obj2;
				// not recovered: Method not found @1833880
				ulong num = default;
				string text2 = num.ToString();
				// not recovered: Unmanaged memory load: [v125 @ X20_v8-8]
				object obj4 = 0 & 0xFFFFFFFEL;
				bool flag3 = obj4 == null;
				text = null;
				if (!flag3)
				{
					object obj5 = array + 40;
					obj5 = text2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v171 @ X20_v10-10]
					bool flag4 = (nint)0 < (nint)2;
					object obj6 = !flag4;
					// not recovered: Unmanaged memory load: [v171 @ X20_v10-10]
					object obj7 = -2;
					bool flag5 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag5;
					text = text2;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [3CE3B98]
						object obj10 = 0;
						object obj11 = array + 48;
						obj11 = obj10;
						// not recovered: Method not found @1833880
						int num2 = default;
						string text3 = num2.ToString();
						// not recovered: Unmanaged memory load: [v172 @ X20_v12-18]
						object obj12 = 0 & 0xFFFFFFFCL;
						bool flag6 = obj12 == null;
						text = null;
						if (!flag6)
						{
							object obj13 = array + 56;
							obj13 = text3;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v173 @ X20_v14-20]
							bool flag7 = (nint)0 < (nint)4;
							object obj14 = !flag7;
							// not recovered: Unmanaged memory load: [v173 @ X20_v14-20]
							object obj15 = -4;
							bool flag8 = obj15 == null;
							object obj16 = ~obj14;
							object obj17 = obj16 | flag8;
							text = text3;
							if (obj17 == null)
							{
								// not recovered: Unmanaged memory load: [3CE3BA0]
								object obj18 = 0;
								object obj19 = array + 64;
								obj19 = obj18;
								// not recovered: Method not found @1833880
								string message = string.Concat(array);
								// not recovered: Unmanaged memory load: [3CE3B80]
								object obj20 = 0;
								// not recovered: Unmanaged memory load: [3CE3B78]
								object obj21 = 0;
								// not recovered: Unmanaged memory load: [3CE3B68]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [3CE3B70]
								object obj23 = 0;
								// not recovered: Unmanaged memory load: [3CE3B90]
								object obj24 = 0;
								Debug.Log(message);
								List<System.__Canon> list = new List<System.__Canon>();
								text = (string)obj21;
								ulong num3 = 0uL;
								string[] array2 = default;
								ulong num5 = default;
								while (true)
								{
									Databomb databomb = new Databomb();
									if (list != null)
									{
										System.__Canon[] items = list._items;
										object obj25 = obj23;
										int version = list._version + 1;
										list._version = version;
										if (list._items != null)
										{
											bool flag9 = list._size < items.Length;
											object obj26 = !flag9;
											System.__Canon _Canon;
											if (obj26 == null)
											{
												int size = list._size + 1;
												list._size = size;
												bool flag10 = list._size < items.Length;
												object obj27 = !flag10;
												if (obj27 != null)
												{
													IndexOutOfRangeException ex = new IndexOutOfRangeException();
													ex2 = (NullReferenceException)(object)ex;
													break;
												}
												object obj28 = list._items + list._size;
												object obj29 = obj28 + 32;
												obj29 = databomb;
												// not recovered: Method not found @1833880
												_Canon = (System.__Canon)(object)databomb;
											}
											else
											{
												// not recovered: Unmanaged memory load: [v474 @ X9_v6+38]
												object obj30 = 0;
												// not recovered: Unmanaged memory load: [v487 @ X8_v32+58]
												nint num4 = 0;
												list.AddWithResize((System.__Canon)(object)databomb);
												_Canon = (System.__Canon)(object)databomb;
											}
											object obj31 = num3 + 8200;
											bool flag11 = (long)obj31 < (long)num;
											object obj32 = !flag11;
											object obj33 = ~obj32;
											num3 = (ulong)(long)obj31;
											text = (string)(object)_Canon;
											if (obj33 == null)
											{
												// not recovered: Unknown call target operand: "SzArrayNew"
												if (array2 != null)
												{
													if (array2.Length != 0)
													{
														object obj34 = array2 + 32;
														obj34 = obj24;
														// not recovered: Method not found @1833880
														string text4 = num3.ToString();
														object obj35 = array2.Length & 0xFFFFFFFEL;
														if (obj35 != null)
														{
															object obj36 = array2 + 40;
															obj36 = text4;
															// not recovered: Method not found @1833880
															bool flag12 = array2.Length < 2;
															object obj37 = !flag12;
															object obj38 = array2.Length - 2;
															bool flag13 = obj38 == null;
															object obj39 = ~obj37;
															object obj40 = obj39 | flag13;
															if (obj40 == null)
															{
																object obj41 = array2 + 48;
																obj41 = obj10;
																// not recovered: Method not found @1833880
																string text5 = num5.ToString();
																object obj42 = array2.Length & 0xFFFFFFFCL;
																if (obj42 != null)
																{
																	object obj43 = array2 + 56;
																	obj43 = text5;
																	// not recovered: Method not found @1833880
																	bool flag14 = array2.Length < 4;
																	object obj44 = !flag14;
																	object obj45 = array2.Length - 4;
																	bool flag15 = obj45 == null;
																	object obj46 = ~obj44;
																	object obj47 = obj46 | flag15;
																	if (obj47 == null)
																	{
																		object obj48 = array2 + 64;
																		obj48 = obj18;
																		// not recovered: Method not found @1833880
																		string message2 = string.Concat(array2);
																		Debug.Log(message2);
																		return;
																	}
																	IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
																	text = text5;
																	ex2 = (NullReferenceException)(object)ex3;
																	break;
																}
																IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
																text = text5;
																ex2 = (NullReferenceException)(object)ex4;
																break;
															}
															IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
															text = text4;
															ex2 = (NullReferenceException)(object)ex5;
															break;
														}
														IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
														text = text4;
														ex2 = (NullReferenceException)(object)ex6;
														break;
													}
													IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
													text = (string)5;
													ex2 = (NullReferenceException)(object)ex7;
													break;
												}
												ex2 = new NullReferenceException();
												text = (string)5;
												break;
											}
											continue;
										}
									}
									ex2 = new NullReferenceException();
									break;
								}
								goto IL_0808;
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		}
		ex2 = new NullReferenceException();
		goto IL_0808;
		IL_0808:
		NullReferenceException ex9 = ex2;
		object obj50 = default;
		object obj52 = default;
		NullReferenceException ex10 = default;
		while (true)
		{
			// not recovered: Method not found @1924FDC
			if ((nint)text == 1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @18338E0
				object obj49 = obj50;
				// not recovered: Method not found @1834088
				object obj51 = obj52 & 1;
				if (obj51 != null)
				{
					break;
				}
				// not recovered: Method not found @3AE3E10
				object obj53 = obj50;
				text = (string)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num4 = unchecked((nint)null);
				ex9 = ex10;
			}
		}
		// not recovered: Method not found @3AE3D80
	}

	[Token(Token = "0x6000246")]
	[Address(RVA = "0x1C21658", Offset = "0x1C1D658", Length = "0x1B0")]
	unsafe ~GaseousArray()
	{
		// not recovered: Unmanaged memory load: [3CE3BB8]
		object message = 0;
		Debug.Log(message);
		// not recovered: Unmanaged memory load: [v39 @ stack_-18_v2+10]
		List<System.__Canon> list = (List<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v39 @ stack_-18_v2+10]
		bool flag = (nint)0 == 0;
		int num = 0;
		if (flag)
		{
			goto IL_019e;
		}
		object obj2 = default;
		object obj = obj2;
		int num2 = 0;
		int num3 = 0;
		NullReferenceException ex;
		int num4 = default;
		while (true)
		{
			num4 = list._size;
			bool flag2 = num3 >= list._size;
			obj2 = obj;
			num = num2;
			ex = (NullReferenceException)(object)list;
			if (flag2)
			{
				break;
			}
			System.__Canon _Canon = list[num3];
			if (_Canon != null)
			{
				// not recovered: Unmanaged memory load: [v158 @ X0_v31 (System.__Canon)+18]
				num4 = 0;
				// not recovered: Unmanaged memory load: [v158 @ X0_v31 (System.__Canon)+1C]
				object obj3 = (nint)0 + (nint)1;
				_ = 0;
				// not recovered: Unmanaged memory load: [v158 @ X0_v31 (System.__Canon)+18]
				bool flag3 = (nint)0 < (nint)1;
				num = num3;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v158 @ X0_v31 (System.__Canon)+10]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v158 @ X0_v31 (System.__Canon)+18]
					Array.Clear((Array)num5, 0, 0);
					obj = 0;
					num = 0;
				}
				num3++;
				// not recovered: Unmanaged memory load: [v39 @ stack_-18_v2+10]
				list = (List<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v39 @ stack_-18_v2+10]
				bool flag4 = (nint)0 == 0;
				object obj4 = !flag4;
				obj2 = obj;
				num2 = num;
				if (obj4 != null)
				{
					continue;
				}
				goto IL_019e;
			}
			goto IL_02d1;
		}
		goto IL_01ac;
		IL_019e:
		ex = new NullReferenceException();
		goto IL_01ac;
		IL_01ac:
		// not recovered: Unmanaged memory load: [v139 @ X0_v26 (System.NullReferenceException)+1C]
		object obj5 = (nint)0 + (nint)1;
		((Exception)ex)._message = null;
		bool flag5 = num4 < 1;
		OutOfMemoryException ex2 = null;
		object obj6 = 0;
		if (!flag5)
		{
			Array.Clear((Array)(object)((Exception)ex)._className, 0, num4);
			ex2 = null;
			obj6 = 0;
			obj2 = 0;
			num = 0;
		}
		goto IL_0238;
		IL_0238:
		object obj8 = default;
		object obj7 = (object)(&obj8);
		if (obj7 == null)
		{
			goto IL_0306;
		}
		obj7.Finalize();
		bool flag6 = ex2 == null;
		object obj9 = !flag6;
		num = 0;
		if (obj9 != null)
		{
			goto IL_0314;
		}
		bool flag7 = obj6 == null;
		object obj10 = !flag7;
		num = 0;
		OutOfMemoryException ex3 = ex2;
		if (obj10 == null)
		{
			return;
		}
		goto IL_0322;
		IL_02d1:
		NullReferenceException ex4 = new NullReferenceException();
		ex2 = null;
		obj6 = 0;
		obj2 = obj;
		num4 = 0;
		num = num3;
		goto IL_0306;
		IL_0306:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0314;
		IL_0322:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @1603254
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj11 = default;
			ex2 = (OutOfMemoryException)obj11;
		}
		goto IL_0238;
		IL_0314:
		ex3 = new OutOfMemoryException();
		goto IL_0322;
	}
}
