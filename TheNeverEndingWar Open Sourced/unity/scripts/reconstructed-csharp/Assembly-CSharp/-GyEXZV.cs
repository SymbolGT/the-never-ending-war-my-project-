using System;
using UnityEngine;

[Token(Token = "0x200001A")]
public static class _0024GyEXZV
{
	[Token(Token = "0x4000186")]
	private static string _0024cfSIsi;

	[Token(Token = "0x17000019")]
	public static string _0024ZMneaX
	{
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x193D034", Offset = "0x1939034", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4F10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			string result = (string)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				string text = _0024zulFLz();
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v50 @ X8_v6+98]
				object obj6 = 0;
				obj6 = text;
				object obj7 = obj;
				// not recovered: Method not found @1833880
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v55 @ X8_v9+98]
				object obj9 = 0;
				result = (string)obj9;
			}
			return result;
		}
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x193D0AC", Offset = "0x19390AC", Length = "0xFF0")]
	private unsafe static string _0024zulFLz()
	{
		// not recovered: Unmanaged memory load: [3CD4F18]
		object obj = 0;
		object className = default;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass((string)className);
		// not recovered: Unmanaged memory load: [3CD4FC8]
		className = 0;
		string text = (string)className;
		bool flag = androidJavaClass == null;
		long num = 0L;
		int num2 = 0;
		System.__Canon _Canon = null;
		System.__Canon _Canon2 = null;
		System.__Canon _Canon3 = null;
		System.__Canon _Canon4 = null;
		AndroidJavaClass androidJavaClass2 = null;
		nint num3 = unchecked((nint)null);
		OutOfMemoryException ex = null;
		object obj2 = default;
		nint num4 = (nint)(&obj2);
		object[] array = null;
		nint num5 = (nint)(&obj2);
		AndroidJavaClass androidJavaClass3 = androidJavaClass;
		string text2 = default;
		object obj22 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4F68]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4F48]
			object obj4 = 0;
			text = (string)obj3;
			array = (object[])obj4;
			// not recovered: Method not found @1DB2960
			object obj6 = default;
			object obj5 = obj6 - 29;
			bool flag2 = (nint)obj5 < 0;
			bool flag3 = obj5 == null;
			object obj7 = obj6 ^ 0x1D;
			object obj8 = obj6 ^ obj5;
			object obj9 = obj7 & obj8;
			bool flag4 = (nint)obj9 < 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj10 = 0;
			bool flag5 = flag2 == flag4;
			object obj11 = !flag3;
			object obj12 = flag5 & obj11;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				androidJavaClass3 = (AndroidJavaClass)(3 + 1);
			}
			else
			{
				androidJavaClass3 = (AndroidJavaClass)3;
			}
			bool flag6 = flag2 == flag4;
			object obj14 = !flag3;
			object obj15 = flag6 & obj14;
			object obj16 = ~obj15;
			text2 = (string)((obj16 != null) ? obj10 : null);
			nint num6 = (nint)(&obj2);
			object obj17 = num6;
			bool flag7 = num6 == 0;
			AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)3;
			num5 = (nint)(&obj2);
			if (!flag7)
			{
				object obj18 = obj17;
				// not recovered: Unmanaged memory load: [v645 @ X8_v207+126]
				androidJavaClass4 = (AndroidJavaClass)0;
				// not recovered: Unmanaged memory load: [3CD4D08]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v645 @ X8_v207+126]
				if ((nint)0 == 0)
				{
					goto IL_01ec;
				}
				// not recovered: Unmanaged memory load: [v645 @ X8_v207+90]
				object obj20 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v883 @ X10_v92-8]
					if (0 == (nint)obj19)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v645 @ X8_v207+126]
					androidJavaClass4 = (AndroidJavaClass)(-1);
					obj19 = obj20 + 16;
					bool flag8 = (nint)androidJavaClass4 != 1;
					obj20 = obj19;
					if (flag8)
					{
						continue;
					}
					goto IL_01ec;
				}
				androidJavaClass4 = (AndroidJavaClass)obj20;
				object obj21 = obj18 + obj20;
				obj22 = obj21 + 304;
				obj19 = obj20;
				goto IL_2b21;
			}
			goto IL_3298;
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_24bf;
		IL_3298:
		num = 0L;
		num2 = 0;
		_Canon = null;
		_Canon2 = null;
		_Canon3 = null;
		_Canon4 = null;
		androidJavaClass2 = null;
		num3 = unchecked((nint)null);
		ex = null;
		num4 = (nint)(&obj2);
		flag = true;
		goto IL_24bf;
		IL_2b21:
		num5 = (nint)obj22;
		// not recovered: Unmanaged memory load: [v970 @ X0_v309+8]
		text = (string)0;
		// not recovered: Indirect call: [v970 @ X0_v309] (should have been resolved before IL gen)
		goto IL_3298;
		IL_24bf:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		object[] array2 = array;
		NullReferenceException ex4 = new NullReferenceException();
		nint num7 = unchecked((nint)null);
		string text3 = text2;
		IntPtr intPtr2 = default;
		nint num9 = default;
		OutOfMemoryException ex21 = default;
		object obj23 = default;
		AndroidJavaClass androidJavaClass5 = default;
		nint num10 = default;
		nint num11 = default;
		AndroidJavaClass androidJavaClass6 = default;
		object obj32 = default;
		object obj33 = default;
		ArgumentNullException ex24 = default;
		object obj36 = default;
		OutOfMemoryException ex25 = default;
		object obj37 = default;
		NullReferenceException ex26 = default;
		object obj38 = default;
		object obj40 = default;
		IntPtr intPtr3 = default;
		object obj45 = default;
		IntPtr intPtr4 = default;
		object message = default;
		object obj54 = default;
		while (true)
		{
			OutOfMemoryException ex5 = new OutOfMemoryException();
			while (true)
			{
				IL_250d:
				// not recovered: Method not found @186C100
				IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
				while (true)
				{
					OutOfMemoryException ex7 = new OutOfMemoryException();
					while (true)
					{
						// not recovered: Method not found @186C100
						NullReferenceException ex8 = new NullReferenceException();
						NullReferenceException ex9 = new NullReferenceException();
						IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
						IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
						IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
						object obj24;
						object obj34;
						while (true)
						{
							IL_258d:
							OutOfMemoryException ex13 = new OutOfMemoryException();
							NullReferenceException ex14 = new NullReferenceException();
							while (true)
							{
								// not recovered: Method not found @186C100
								nint num8 = num5;
								NullReferenceException ex15 = new NullReferenceException();
								IntPtr intPtr;
								ArgumentNullException ex20;
								while (true)
								{
									IL_25ce:
									OutOfMemoryException ex16 = new OutOfMemoryException();
									while (true)
									{
										// not recovered: Method not found @186C100
										intPtr = intPtr2;
										string text4 = text;
										// not recovered: Method not found @1833D8C
										ArgumentNullException ex17 = new ArgumentNullException();
										string text5 = null;
										// not recovered: Method not found @1833D8C
										ArgumentNullException ex18 = new ArgumentNullException();
										string text6 = null;
										// not recovered: Method not found @1833D8C
										ArgumentNullException ex19 = new ArgumentNullException();
										string text7 = null;
										// not recovered: Method not found @1833D8C
										ex20 = new ArgumentNullException();
										text = null;
										// not recovered: Method not found @15D4AE8
										if ((nint)text == 2)
										{
											// not recovered: Method not found @3AE3D70
											// not recovered: Method not found @3AE3D80
											num9 = 1;
										}
										else
										{
											if ((nint)text != 1)
											{
												break;
											}
											// not recovered: Method not found @3AE3D70
											// not recovered: Method not found @3AE3D80
											ex21 = (OutOfMemoryException)obj23;
										}
										obj24 = 0;
										intPtr2 = intPtr;
										text2 = text3;
										array = array2;
										object obj25 = androidJavaClass5;
										bool flag9 = androidJavaClass5 == null;
										array2 = array;
										num8 = (nint)androidJavaClass5;
										if (flag9)
										{
											goto IL_2d54;
										}
										object obj26 = obj25;
										// not recovered: Unmanaged memory load: [v2751 @ X8_v10+126]
										AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)0;
										// not recovered: Unmanaged memory load: [3CD4D08]
										object obj19 = 0;
										// not recovered: Unmanaged memory load: [v2751 @ X8_v10+126]
										if ((nint)0 == 0)
										{
											goto IL_1e7d;
										}
										// not recovered: Unmanaged memory load: [v2751 @ X8_v10+90]
										object obj27 = (nint)0 + (nint)8;
										while (true)
										{
											// not recovered: Unmanaged memory load: [v2878 @ X10_v9-8]
											if (0 == (nint)obj19)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v2751 @ X8_v10+126]
											androidJavaClass4 = (AndroidJavaClass)(-1);
											obj19 = obj27 + 16;
											bool flag10 = (nint)androidJavaClass4 != 1;
											obj27 = obj19;
											if (flag10)
											{
												continue;
											}
											goto IL_1e7d;
										}
										androidJavaClass4 = (AndroidJavaClass)obj27;
										object obj28 = obj26 + obj27;
										object obj29 = obj28 + 304;
										obj19 = obj27;
										array2 = array;
										goto IL_2da1;
										IL_2d54:
										if (ex21 != null)
										{
											goto IL_25ce;
										}
										bool flag11 = num9 == 0;
										flag = !flag11;
										ex16 = ex21;
										num8 = num9;
										if (flag)
										{
											continue;
										}
										goto IL_1f01;
										IL_1e7d:
										// not recovered: Method not found @186D9C8
										array2 = null;
										goto IL_2da1;
										IL_2da1:
										// not recovered: Unmanaged memory load: [v2944 @ X0_v7+8]
										text = (string)0;
										// not recovered: Indirect call: [v2944 @ X0_v7] (should have been resolved before IL gen)
										goto IL_2d54;
									}
									break;
								}
								// not recovered: Method not found @15D4AE8
								string text8 = text;
								ArgumentNullException ex22 = ex20;
								while (true)
								{
									if ((nint)text8 == 2)
									{
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										num10 = 1;
									}
									else
									{
										if ((nint)text8 != 1)
										{
											// not recovered: Method not found @15D4AE8
											if ((nint)text8 == 2)
											{
												// not recovered: Method not found @3AE3D70
												// not recovered: Method not found @3AE3D80
												num11 = 1;
											}
											else
											{
												if ((nint)text8 != 1)
												{
													// not recovered: Method not found @15D4AE8
													if ((nint)text8 == 2)
													{
														// not recovered: Method not found @3AE3D70
														// not recovered: Method not found @3AE3D80
														num3 = 1;
													}
													else
													{
														if ((nint)text8 != 1)
														{
															// not recovered: Method not found @15D4AE8
															if ((nint)text8 == 1)
															{
																// not recovered: Method not found @3AE3D70
																// not recovered: Unmanaged memory load: [3CD4FE8]
																object obj30 = 0;
																nint num12 = (nint)androidJavaClass6;
																text = (string)num12;
																// not recovered: Method not found @1834088
																object obj31 = obj32 & 1;
																if (obj31 != null)
																{
																	AndroidJavaClass androidJavaClass7 = (AndroidJavaClass)(&obj33);
																	num8 = num7 + 1;
																	// not recovered: Method not found @3AE3D80
																	// not recovered: Unmanaged memory load: [v3354 @ X19_v15 (UnityEngine.AndroidJavaClass)+v3219 @ stack_-A8_v11 (Il2CppClass<System.Object[]>)*8]
																	obj34 = 0;
																	// not recovered: Unmanaged memory load: [v3354 @ X19_v15 (UnityEngine.AndroidJavaClass)+v3219 @ stack_-A8_v11 (Il2CppClass<System.Object[]>)*8]
																	flag = (nint)0 == 0;
																	num12 = (nint)androidJavaClass6;
																	androidJavaClass3 = (AndroidJavaClass)(&obj33);
																	if (!flag)
																	{
																		goto IL_2742;
																	}
																}
																else
																{
																	// not recovered: Method not found @3AE3E10
																	object obj35 = androidJavaClass6;
																	text = (string)(61775872 + 568);
																	// not recovered: Method not found @3AE3E20
																	array2 = null;
																	num8 = (nint)androidJavaClass6;
																}
																NullReferenceException ex23 = new NullReferenceException();
																// not recovered: Method not found @3AE3D80
																ex22 = (ArgumentNullException)(object)ex23;
																AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)num12;
															}
															// not recovered: Method not found @1924FDC
															text3 = text2;
															text8 = text;
															ex22 = ex24;
															continue;
														}
														// not recovered: Method not found @3AE3D70
														// not recovered: Method not found @3AE3D80
														ex = (OutOfMemoryException)obj36;
													}
													intPtr2 = intPtr;
													text2 = text3;
													obj24 = 0;
													goto end_IL_25a9;
												}
												// not recovered: Method not found @3AE3D70
												// not recovered: Method not found @3AE3D80
												ex25 = (OutOfMemoryException)obj37;
											}
											intPtr2 = intPtr;
											text2 = text3;
											obj24 = 0;
											goto IL_2e39;
										}
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										ex26 = (NullReferenceException)obj38;
									}
									intPtr2 = intPtr;
									text2 = text3;
									obj24 = 0;
									break;
								}
								goto IL_2dc0;
								IL_218b:
								// not recovered: Method not found @186D9C8
								array2 = null;
								goto IL_2e8b;
								IL_1f01:
								if ((nint)obj24 != 11)
								{
									bool flag12 = obj24 == null;
									object obj39 = !flag12;
									if (obj39 != null)
									{
										goto IL_2dc0;
									}
								}
								obj24 = 12;
								goto IL_2dc0;
								IL_2e12:
								num5 = (nint)obj40;
								// not recovered: Unmanaged memory load: [v3081 @ X0_v34+8]
								text = (string)0;
								// not recovered: Indirect call: [v3081 @ X0_v34] (should have been resolved before IL gen)
								goto IL_3220;
								IL_2008:
								// not recovered: Method not found @186D9C8
								array2 = null;
								goto IL_2e12;
								IL_2e39:
								object obj41 = (nint)intPtr3;
								bool flag13 = intPtr3 == (IntPtr)0;
								num5 = intPtr3;
								if (!flag13)
								{
									object obj42 = obj41;
									// not recovered: Unmanaged memory load: [v3085 @ X8_v26+126]
									AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)0;
									// not recovered: Unmanaged memory load: [3CD4D08]
									object obj19 = 0;
									// not recovered: Unmanaged memory load: [v3085 @ X8_v26+126]
									if ((nint)0 == 0)
									{
										goto IL_218b;
									}
									// not recovered: Unmanaged memory load: [v3085 @ X8_v26+90]
									object obj43 = (nint)0 + (nint)8;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v3165 @ X10_v29-8]
										if (0 == (nint)obj19)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v3085 @ X8_v26+126]
										androidJavaClass4 = (AndroidJavaClass)(-1);
										obj19 = obj43 + 16;
										bool flag14 = (nint)androidJavaClass4 != 1;
										obj43 = obj19;
										if (flag14)
										{
											continue;
										}
										goto IL_218b;
									}
									androidJavaClass4 = (AndroidJavaClass)obj43;
									object obj44 = obj42 + obj43;
									obj45 = obj44 + 304;
									obj19 = obj43;
									goto IL_2e8b;
								}
								goto IL_3248;
								IL_2e8b:
								num5 = (nint)obj45;
								// not recovered: Unmanaged memory load: [v3239 @ X0_v25+8]
								text = (string)0;
								// not recovered: Indirect call: [v3239 @ X0_v25] (should have been resolved before IL gen)
								goto IL_3248;
								IL_2dc0:
								object obj46 = (nint)intPtr4;
								bool flag15 = intPtr4 == (IntPtr)0;
								num5 = intPtr4;
								if (!flag15)
								{
									object obj47 = obj46;
									// not recovered: Unmanaged memory load: [v2899 @ X8_v34+126]
									AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)0;
									// not recovered: Unmanaged memory load: [3CD4D08]
									object obj19 = 0;
									// not recovered: Unmanaged memory load: [v2899 @ X8_v34+126]
									if ((nint)0 == 0)
									{
										goto IL_2008;
									}
									// not recovered: Unmanaged memory load: [v2899 @ X8_v34+90]
									object obj48 = (nint)0 + (nint)8;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v3015 @ X10_v39-8]
										if (0 == (nint)obj19)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v2899 @ X8_v34+126]
										androidJavaClass4 = (AndroidJavaClass)(-1);
										obj19 = obj48 + 16;
										bool flag16 = (nint)androidJavaClass4 != 1;
										obj48 = obj19;
										if (flag16)
										{
											continue;
										}
										goto IL_2008;
									}
									androidJavaClass4 = (AndroidJavaClass)obj48;
									object obj49 = obj47 + obj48;
									obj40 = obj49 + 304;
									obj19 = obj48;
									goto IL_2e12;
								}
								goto IL_3220;
								IL_3220:
								if (ex26 != null)
								{
									goto IL_258d;
								}
								bool flag17 = num10 == 0;
								flag = !flag17;
								ex14 = ex26;
								num5 = num10;
								if (flag)
								{
									continue;
								}
								if ((nint)obj24 != 12)
								{
									bool flag18 = obj24 == null;
									object obj50 = !flag18;
									if (obj50 != null)
									{
										goto IL_2e39;
									}
								}
								obj24 = 13;
								goto IL_2e39;
								continue;
								end_IL_25a9:
								break;
							}
							break;
						}
						goto IL_2eb2;
						IL_2742:
						object obj51 = obj34;
						// not recovered: Indirect call: [v3398 @ X8_v53+180] (should have been resolved before IL gen)
						// not recovered: Method not found @18338E0
						Debug.LogWarning(message);
						goto IL_23c7;
						IL_3248:
						if (ex25 != null)
						{
							break;
						}
						bool flag19 = num11 == 0;
						flag = !flag19;
						ex7 = ex25;
						num5 = num11;
						if (flag)
						{
							continue;
						}
						if ((nint)obj24 != 13)
						{
							bool flag20 = obj24 == null;
							object obj52 = !flag20;
							if (obj52 != null)
							{
								goto IL_2eb2;
							}
						}
						obj24 = 14;
						goto IL_2eb2;
						IL_23c7:
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj53 = 0;
						text2 = (string)obj53;
						goto IL_2b48;
						IL_2b48:
						return text2;
						IL_2f03:
						num5 = (nint)obj54;
						// not recovered: Unmanaged memory load: [v3367 @ X0_v16+8]
						text = (string)0;
						// not recovered: Indirect call: [v3367 @ X0_v16] (should have been resolved before IL gen)
						goto IL_3270;
						IL_230e:
						// not recovered: Method not found @186D9C8
						array2 = null;
						goto IL_2f03;
						IL_2eb2:
						object obj55 = num4;
						bool flag21 = num4 == 0;
						num5 = num4;
						if (!flag21)
						{
							object obj56 = obj55;
							// not recovered: Unmanaged memory load: [v3243 @ X8_v18+126]
							AndroidJavaClass androidJavaClass4 = (AndroidJavaClass)0;
							// not recovered: Unmanaged memory load: [3CD4D08]
							object obj19 = 0;
							// not recovered: Unmanaged memory load: [v3243 @ X8_v18+126]
							if ((nint)0 == 0)
							{
								goto IL_230e;
							}
							// not recovered: Unmanaged memory load: [v3243 @ X8_v18+90]
							object obj57 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v3332 @ X10_v19-8]
								if (0 == (nint)obj19)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v3243 @ X8_v18+126]
								androidJavaClass4 = (AndroidJavaClass)(-1);
								obj19 = obj57 + 16;
								bool flag22 = (nint)androidJavaClass4 != 1;
								obj57 = obj19;
								if (flag22)
								{
									continue;
								}
								goto IL_230e;
							}
							androidJavaClass4 = (AndroidJavaClass)obj57;
							object obj58 = obj56 + obj57;
							obj54 = obj58 + 304;
							obj19 = obj57;
							goto IL_2f03;
						}
						goto IL_3270;
						IL_3270:
						if (ex != null)
						{
							goto end_IL_252a;
						}
						bool flag23 = num3 == 0;
						flag = !flag23;
						ex5 = ex;
						num5 = num3;
						if (flag)
						{
							goto IL_250d;
						}
						if (obj24 == null || (nint)obj24 == 14)
						{
							goto IL_23c7;
						}
						goto IL_2b48;
					}
					continue;
					end_IL_252a:
					break;
				}
				break;
			}
		}
		IL_01ec:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_2b21;
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x193E09C", Offset = "0x193A09C", Length = "0x9C")]
	private static string _0024XmvJmZ(int _1)
	{
		object obj = _1 - 3;
		bool flag = (nint)obj < 6;
		object obj2 = !flag;
		object obj3 = obj - 6;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 == null)
		{
			object obj6 = 61775872 + 584;
			// not recovered: Unmanaged memory load: [v51 @ X9_v3+v35 @ X8_v3*8]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD4A78]
		return (string)0;
	}
}
