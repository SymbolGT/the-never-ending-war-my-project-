using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

[Token(Token = "0x200004E")]
public static class _0024VSupdm
{
	[Token(Token = "0x4000345")]
	private static Task<string[]> _0024Tkuvog;

	[Token(Token = "0x4000346")]
	private static string _0024ebPOcP;

	[Token(Token = "0x4000347")]
	private const string _0024KDgJlf = "AndroidKeyStore";

	[Token(Token = "0x4000348")]
	private const string _0024WbyYrB = "front_door";

	[Token(Token = "0x4000349")]
	private const int _0024Itxoox = 4;

	[Token(Token = "0x1700003E")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x1A4C4A8", Offset = "0x1A484A8", Length = "0x74")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8018]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			object obj4;
			if (obj3 != null)
			{
				bool isCompleted = ((Task)obj3).IsCompleted;
				obj4 = (isCompleted ? 1 : 0) ^ 1;
			}
			else
			{
				obj4 = 0;
			}
			return (byte)(obj4 & 1) != 0;
		}
	}

	[Token(Token = "0x1700003F")]
	public static string[] _0024TuhcKq
	{
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x1A4C51C", Offset = "0x1A4851C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8018]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				TaskStatus status = ((Task)obj3).Status;
				if (status == TaskStatus.RanToCompletion)
				{
					object obj4 = obj;
					// not recovered: Unmanaged memory load: [v94 @ X8_v8+98]
					object obj5 = 0;
					if (obj5 == null)
					{
						return (string[])(object)new NullReferenceException();
					}
					string[] result = (string[])(object)((Task<System.__Canon>)obj5).Result;
					if (result != null)
					{
						return result;
					}
				}
			}
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj6 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string[] result2 = default;
			return result2;
		}
	}

	[Token(Token = "0x17000040")]
	public static string _0024RNniif
	{
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x1A4C5D0", Offset = "0x1A485D0", Length = "0xA8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8018]
			object obj = 0;
			if (_0024ZMneaX)
			{
				// not recovered: Unmanaged memory load: [3CD8020]
				return (string)0;
			}
			string[] array = _0024TuhcKq;
			if (array != null)
			{
				if (array.Length != 0)
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					return (string)0;
				}
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v6+98]
				return (string)((nint)0 + (nint)8);
			}
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x6000214")]
	[Address(RVA = "0x1A4C678", Offset = "0x1A48678", Length = "0x94")]
	public static void _0024lGmtha()
	{
		// not recovered: Unmanaged memory load: [3CD8018]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3+98]
		object obj4 = 0;
		obj4 = 0;
		object obj5 = obj;
		// not recovered: Method not found @1833880
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X8_v6+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v6+98]
		object obj8 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000215")]
	[Address(RVA = "0x1A4C70C", Offset = "0x1A4870C", Length = "0x190")]
	public static void _0024KghFEc(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8028]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD8018]
		object obj3 = 0;
		object obj4 = obj2 + 16;
		obj4 = _1;
		// not recovered: Method not found @1833880
		if (!_0024ZMneaX)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj5 = 0;
			object obj6 = obj3;
			// not recovered: Unmanaged memory load: [v79 @ X9_v1+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X9_v1+98]
			object obj8 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			object obj9 = obj3;
			// not recovered: Unmanaged memory load: [v111 @ X8_v8+98]
			object obj10 = 0;
			obj10 = 0;
			object obj11 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8030]
			object obj12 = 0;
			object obj13 = default;
			Func<System.__Canon> function = new Func<System.__Canon>(obj2, (IntPtr)obj13);
			// not recovered: Unmanaged memory load: [3CD8040]
			obj13 = 0;
			Task<System.__Canon> task = Task.Run(function);
			object obj14 = obj3;
			// not recovered: Unmanaged memory load: [v137 @ X8_v20+98]
			object obj15 = 0;
			obj15 = task;
			object obj16 = obj3;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1A4C8A4", Offset = "0x1A488A4", Length = "0x258")]
	private static string[] _0024nKhdgi(string _1)
	{
		int num = AndroidJNI.AttachCurrentThread();
		bool flag = num == 0;
		object obj = !flag;
		object obj18;
		object obj3;
		if (obj == null)
		{
			int num2 = AndroidJNI.PushLocalFrame(64);
			bool flag2 = num2 == 0;
			object obj2 = !flag2;
			obj3 = 0;
			object obj6;
			object obj10;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8018]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v59 @ X0_v70+DC]
				obj6 = 0;
				string[] array = _0024keoMyn(_1);
				object obj7 = 0;
				string[] result = array;
				object obj13 = default;
				object obj15 = default;
				object obj16 = default;
				string[] result2 = default;
				object obj17 = default;
				while (true)
				{
					object obj8 = 1;
					while (true)
					{
						IntPtr intPtr = AndroidJNI.PopLocalFrame((IntPtr)0);
						bool flag3 = obj7 == null;
						object obj9 = !flag3;
						obj10 = 0;
						if (obj9 == null)
						{
							object obj11 = obj8 & 1;
							bool flag4 = obj11 == null;
							obj10 = 0;
							OutOfMemoryException ex = (OutOfMemoryException)(nint)intPtr;
							if (!flag4)
							{
								int num3 = AndroidJNI.DetachCurrentThread();
								goto IL_00e4;
							}
						}
						else
						{
							OutOfMemoryException ex = new OutOfMemoryException();
						}
						// not recovered: Method not found @186C100
						if ((nint)obj10 == 2)
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							obj8 = 0;
							obj6 = 1;
							obj7 = 0;
							result = null;
							continue;
						}
						if ((nint)obj10 == 1)
						{
							break;
						}
						// not recovered: Method not found @15D5010
						bool flag5 = (nint)obj10 == 2;
						object obj12 = obj13;
						if (!flag5)
						{
							bool flag6 = (nint)obj10 != 1;
							object obj14 = obj13;
							if (!flag6)
							{
								// not recovered: Method not found @3AE3D70
								obj12 = obj15;
								// not recovered: Method not found @3AE3D80
								int num4 = AndroidJNI.DetachCurrentThread();
								bool flag7 = obj15 == null;
								result = null;
								if (!flag7)
								{
									throw new OutOfMemoryException();
								}
								goto IL_00e4;
							}
						}
						else
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							int num5 = AndroidJNI.DetachCurrentThread();
							// not recovered: Method not found @186C100
							object obj14 = obj16;
						}
						// not recovered: Method not found @15D5044
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						return result2;
						IL_00e4:
						return result;
					}
					// not recovered: Method not found @3AE3D70
					obj7 = obj17;
					// not recovered: Method not found @3AE3D80
					result = null;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4FE8]
			obj6 = 0;
			string message = default;
			Exception ex2 = new Exception(message);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			obj18 = 0;
			object obj19 = default;
			obj10 = obj19;
			throw new ArgumentNullException();
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj20 = 0;
		string message2 = default;
		Exception ex3 = new Exception(message2);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		obj18 = 0;
		object obj21 = default;
		obj3 = obj21;
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1A4CAFC", Offset = "0x1A48AFC", Length = "0xB80")]
	private static string[] _0024keoMyn(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD80F8]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD80F0]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD8148]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD81E8]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD80A8]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CD8200]
		object obj = 0;
		IntPtr intPtr = _0024tcUMBx((string)_2);
		IntPtr intPtr2 = _0024tcUMBx((string)_3);
		IntPtr intPtr3 = _0024EbHhNe((string)_4);
		IntPtr methodID = _0024WRidvq(intPtr3, (string)_5, (string)_6);
		// not recovered: Unknown call target operand: "SzArrayNew"
		jvalue[] array = default;
		IntPtr intPtr14;
		IntPtr intPtr15;
		string[] array13 = default;
		if (array != null)
		{
			if (array.Length == 0 || array.Length == 1)
			{
				goto IL_0d0f;
			}
			// not recovered: Unmanaged memory load: [3CD80B0]
			object _7 = 0;
			// not recovered: Unmanaged memory load: [3CD8130]
			object _8 = 0;
			// not recovered: Unmanaged memory load: [3CD8108]
			object _9 = 0;
			// not recovered: Unmanaged memory load: [3CD8110]
			object _10 = 0;
			_ = 4;
			IntPtr _11 = AndroidJNI.NewObject(intPtr3, methodID, array);
			_0024ZuwJRv(_11, (string)_7);
			IntPtr clazz = _0024EbHhNe((string)_8);
			IntPtr obj2 = _0024tcUMBx((string)_9);
			IntPtr _12 = AndroidJNI.NewObjectArray(1, clazz, obj2);
			_0024ZuwJRv(_12, (string)_10);
			// not recovered: Unknown call target operand: "SzArrayNew"
			jvalue[] array2 = default;
			if (array2 != null)
			{
				if (array2.Length == 0)
				{
					goto IL_0d0f;
				}
				// not recovered: Unmanaged memory load: [3CD80C0]
				object _13 = 0;
				// not recovered: Unmanaged memory load: [3CD81C0]
				object _14 = 0;
				// not recovered: Unmanaged memory load: [3CD8178]
				object _15 = 0;
				// not recovered: Unmanaged memory load: [3CD8160]
				object _16 = 0;
				// not recovered: Unmanaged memory load: [3CD8190]
				object _17 = 0;
				IntPtr intPtr4 = _0024eSJkjs(_11, intPtr3, (string)_13, (string)_14, array2);
				IntPtr intPtr5 = _0024EbHhNe((string)_15);
				IntPtr methodID2 = _0024WRidvq(intPtr5, (string)_5, (string)_16);
				// not recovered: Unknown call target operand: "SzArrayNew"
				IntPtr intPtr6 = _0024tcUMBx((string)_17);
				jvalue[] array3 = default;
				if (array3 != null)
				{
					if (array3.Length == 0)
					{
						goto IL_0d0f;
					}
					// not recovered: Unmanaged memory load: [3CD81A8]
					object _18 = 0;
					IntPtr _19 = AndroidJNI.NewObject(intPtr5, methodID2, array3);
					_0024ZuwJRv(_19, (string)_18);
					// not recovered: Unknown call target operand: "SzArrayNew"
					jvalue[] array4 = default;
					if (array4 != null)
					{
						if (array4.Length == 0)
						{
							goto IL_0d0f;
						}
						// not recovered: Unmanaged memory load: [3CD80E8]
						object _20 = 0;
						// not recovered: Unmanaged memory load: [3CD8198]
						object obj3 = 0;
						string text = (string)obj3;
						IntPtr intPtr7 = _0024eSJkjs(_11, intPtr3, (string)_20, (string)obj3, array4);
						Encoding uTF = Encoding.UTF8;
						if (uTF != null)
						{
							nint num = (nint)uTF;
							// not recovered: Unmanaged memory load: [3CD8098]
							object obj4 = 0;
							// not recovered: Indirect call: [v603 @ X8_v21 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
							object obj5 = obj4;
							// not recovered: Unmanaged memory load: [v620 @ X8_v23+98]
							object obj6 = 0;
							// not recovered: Unmanaged memory load: [3CD8060]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v622 @ X8_v24+8]
							Converter<byte, sbyte> converter = (Converter<byte, sbyte>)0;
							// not recovered: Unmanaged memory load: [3CD8188]
							object _21 = 0;
							// not recovered: Unmanaged memory load: [v622 @ X8_v24+8]
							bool flag = (nint)0 == 0;
							object obj8 = !flag;
							if (obj8 == null)
							{
								// not recovered: Unmanaged memory load: [3CD8080]
								object obj9 = 0;
								object obj10 = default;
								Converter<byte, sbyte> converter2 = new Converter<byte, sbyte>(obj6, (IntPtr)obj10);
								// not recovered: Unmanaged memory load: [3CD8090]
								obj10 = 0;
								object obj11 = obj4;
								// not recovered: Unmanaged memory load: [v660 @ X8_v90+98]
								object obj12 = 0;
								// not recovered: Unmanaged memory load: [v660 @ X8_v90+98]
								object obj13 = (nint)0 + (nint)8;
								// not recovered: Method not found @1833880
								text = null;
								converter = converter2;
							}
							// not recovered: Method not found @1EF885C
							sbyte[] array5 = default;
							IntPtr _22 = AndroidJNI.ToSByteArray(array5);
							_0024ZuwJRv(_22, (string)_21);
							// not recovered: Unknown call target operand: "SzArrayNew"
							jvalue[] array6 = default;
							if (array6 != null)
							{
								if (array6.Length != 0)
								{
									// not recovered: Unmanaged memory load: [3CD81F8]
									object _23 = 0;
									// not recovered: Unmanaged memory load: [3CD8170]
									object _24 = 0;
									// not recovered: Unmanaged memory load: [3CD8070]
									object obj14 = 0;
									IntPtr intPtr8 = _0024eSJkjs(_11, intPtr3, (string)_23, (string)_24, array6);
									object obj15 = obj14;
									// not recovered: Unmanaged memory load: [v688 @ X21_v6+38]
									object obj16 = 0;
									// not recovered: Unmanaged memory load: [v688 @ X21_v6+38]
									bool flag2 = (nint)0 == 0;
									object obj17 = !flag2;
									if (obj17 == null)
									{
										throw new ArgumentNullException();
									}
									// not recovered: Unmanaged memory load: [3CD81A0]
									object _25 = 0;
									// not recovered: Unmanaged memory load: [3CD80D0]
									object _26 = 0;
									// not recovered: Unmanaged memory load: [3CD80A0]
									object _27 = 0;
									object obj18 = obj16;
									// not recovered: Unmanaged memory load: [3CD80D8]
									object _28 = 0;
									// not recovered: Unmanaged memory load: [3CD81D8]
									object _29 = 0;
									// not recovered: Unmanaged memory load: [3CD81C8]
									object _30 = 0;
									// not recovered: Unmanaged memory load: [v716 @ X0_v56+98]
									object _31 = 0;
									IntPtr intPtr9 = _0024eSJkjs(_11, intPtr3, (string)_25, (string)_26, (jvalue[])_31);
									IntPtr intPtr10 = _0024EbHhNe((string)_27);
									IntPtr methodID3 = _0024fNFzDU(intPtr10, (string)_28, (string)_29);
									// not recovered: Unmanaged memory load: [3CD8200]
									object obj19 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									IntPtr intPtr11 = _0024tcUMBx((string)_30);
									jvalue[] array7 = default;
									if (array7 == null)
									{
										goto IL_0d1d;
									}
									if (array7.Length != 0 && array7.Length != 1)
									{
										// not recovered: Unmanaged memory load: [3CD8158]
										object _32 = 0;
										// not recovered: Unmanaged memory load: [3CD81D0]
										object _33 = 0;
										// not recovered: Unmanaged memory load: [3CD8100]
										object _34 = 0;
										IntPtr intPtr12 = AndroidJNI.CallStaticObjectMethod(intPtr10, methodID3, array7);
										_0024ZuwJRv(intPtr12, (string)_32);
										IntPtr methodID4 = _0024WRidvq(intPtr10, (string)_33, (string)_34);
										// not recovered: Unknown call target operand: "SzArrayNew"
										jvalue[] array8 = default;
										if (array8 == null)
										{
											goto IL_0d1d;
										}
										if (array8.Length != 0)
										{
											AndroidJNI.CallVoidMethod(intPtr12, methodID4, array8);
											_0024TNpGik();
											object obj20 = obj14;
											// not recovered: Unmanaged memory load: [v783 @ X22_v7+38]
											object obj21 = 0;
											// not recovered: Unmanaged memory load: [v783 @ X22_v7+38]
											bool flag3 = (nint)0 == 0;
											object obj22 = !flag3;
											if (obj22 == null)
											{
												throw new ArgumentNullException();
											}
											// not recovered: Unmanaged memory load: [3CD80B8]
											object _35 = 0;
											object obj23 = obj21;
											// not recovered: Unmanaged memory load: [3CD81E0]
											object _36 = 0;
											// not recovered: Unmanaged memory load: [3CD8150]
											object _37 = 0;
											// not recovered: Unmanaged memory load: [3CD81F0]
											object _38 = 0;
											// not recovered: Unmanaged memory load: [v802 @ X0_v75+98]
											object _39 = 0;
											IntPtr intPtr13 = _0024eSJkjs(intPtr12, intPtr10, (string)_35, (string)_36, (jvalue[])_39);
											intPtr14 = _0024EbHhNe((string)_37);
											IntPtr methodID5 = _0024fNFzDU(intPtr14, (string)_28, (string)_38);
											// not recovered: Unknown call target operand: "SzArrayNew"
											jvalue[] array9 = default;
											if (array9 == null)
											{
												goto IL_0d1d;
											}
											if (array9.Length != 0)
											{
												// not recovered: Unmanaged memory load: [3CD8138]
												object _40 = 0;
												// not recovered: Unmanaged memory load: [3CD8128]
												object _41 = 0;
												// not recovered: Unmanaged memory load: [3CD8118]
												object _42 = 0;
												intPtr15 = AndroidJNI.CallStaticObjectMethod(intPtr14, methodID5, array9);
												_0024ZuwJRv(intPtr15, (string)_40);
												IntPtr methodID6 = _0024WRidvq(intPtr14, (string)_41, (string)_42);
												// not recovered: Unknown call target operand: "SzArrayNew"
												jvalue[] array10 = default;
												if (array10 == null)
												{
													goto IL_0d1d;
												}
												if (array10.Length != 0)
												{
													_ = 0;
													AndroidJNI.CallVoidMethod(intPtr15, methodID6, array10);
													_0024TNpGik();
													// not recovered: Unknown call target operand: "SzArrayNew"
													jvalue[] array11 = default;
													if (array11 == null)
													{
														goto IL_0d1d;
													}
													if (array11.Length != 0)
													{
														// not recovered: Unmanaged memory load: [3CD80E0]
														object _43 = 0;
														// not recovered: Unmanaged memory load: [3CD81B0]
														object obj24 = 0;
														// not recovered: Unmanaged memory load: [3CD8168]
														object _44 = 0;
														// not recovered: Unmanaged memory load: [3CD8120]
														object _45 = 0;
														// not recovered: Unmanaged memory load: [3CD80C8]
														object _46 = 0;
														// not recovered: Unmanaged memory load: [3CD4B68]
														object obj25 = 0;
														string text2 = (string)obj24;
														IntPtr array12 = _0024eSJkjs(intPtr15, intPtr14, (string)_43, (string)obj24, array11);
														IntPtr _47 = _0024EbHhNe((string)_44);
														IntPtr methodID7 = _0024WRidvq(_47, (string)_45, (string)_46);
														int arrayLength = AndroidJNI.GetArrayLength(array12);
														object obj26 = arrayLength - 8;
														bool flag4 = (nint)obj26 < 0;
														int num2 = arrayLength ^ 8;
														int num3 = arrayLength ^ obj26;
														int num4 = num2 & num3;
														bool flag5 = num4 < 0;
														bool flag6 = flag4 == flag5;
														object obj27 = !flag6;
														object obj28 = ~obj27;
														if (obj28 == null)
														{
															int num5 = arrayLength;
														}
														else
														{
															int num5 = 8;
														}
														// not recovered: Unknown call target operand: "SzArrayNew"
														if (array13 == null)
														{
															goto IL_0d1d;
														}
														if (array13.Length < 1)
														{
															goto IL_0c6a;
														}
														// not recovered: Unmanaged memory load: [3CD81B8]
														object _48 = 0;
														// not recovered: Unmanaged memory load: [3CD8068]
														object obj29 = 0;
														object obj30 = array13 + 32;
														object obj31 = obj19;
														int num6 = 8;
														string text3 = text2;
														int num7 = 0;
														object obj32 = 0;
														jvalue[] args = default;
														object obj38 = default;
														while (true)
														{
															IntPtr objectArrayElement = AndroidJNI.GetObjectArrayElement(array12, num7);
															// not recovered: Unmanaged memory load: [3CD8180]
															object _49 = 0;
															_0024ZuwJRv(objectArrayElement, (string)_49);
															// not recovered: Unknown call target operand: "SzArrayNew"
															IntPtr intPtr16 = AndroidJNI.CallObjectMethod(objectArrayElement, methodID7, args);
															_0024ZuwJRv(intPtr16, (string)_48);
															sbyte[] array14 = AndroidJNI.FromSByteArray(intPtr16);
															// not recovered: Unmanaged memory load: [3CD8098]
															object obj33 = 0;
															object obj34 = obj33;
															// not recovered: Unmanaged memory load: [v945 @ X8_v67+98]
															object obj35 = 0;
															// not recovered: Unmanaged memory load: [v946 @ X8_v68+10]
															Converter<sbyte, byte> converter3 = (Converter<sbyte, byte>)0;
															// not recovered: Unmanaged memory load: [v946 @ X8_v68+10]
															bool flag7 = (nint)0 == 0;
															object obj36 = !flag7;
															text2 = null;
															if (obj36 == null)
															{
																// not recovered: Unmanaged memory load: [3CD8078]
																object obj37 = 0;
																Converter<sbyte, byte> converter4 = new Converter<sbyte, byte>(obj35, (IntPtr)obj38);
																// not recovered: Unmanaged memory load: [3CD8088]
																obj38 = 0;
																// not recovered: Unmanaged memory load: [3CD8200]
																obj31 = 0;
																// not recovered: Unmanaged memory load: [3CD8098]
																object obj39 = 0;
																object obj40 = obj39;
																// not recovered: Unmanaged memory load: [v978 @ X8_v82+98]
																num6 = 0;
																// not recovered: Unmanaged memory load: [v978 @ X8_v82+98]
																object obj41 = (nint)0 + (nint)16;
																// not recovered: Method not found @1833880
																converter3 = converter4;
																text2 = null;
															}
															byte[] inArray = Array.ConvertAll(array14, converter3);
															bool flag8 = obj32 == null;
															object obj42 = !flag8;
															if (obj42 == null)
															{
																obj32 = 1;
															}
															string text4 = Convert.ToBase64String(inArray);
															bool flag9 = num7 < array13.Length;
															object obj43 = !flag9;
															if (obj43 != null)
															{
																break;
															}
															obj30 = text4;
															// not recovered: Method not found @1833880
															num7++;
															bool flag10 = num7 < array13.Length;
															obj19 = obj31;
															text3 = text2;
															if (flag10)
															{
																continue;
															}
															goto IL_0c6a;
														}
													}
												}
											}
										}
									}
								}
								goto IL_0d0f;
							}
						}
					}
				}
			}
		}
		goto IL_0d1d;
		IL_0d1d:
		return (string[])(object)new NullReferenceException();
		IL_0d0f:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0d1d;
		IL_0c6a:
		// not recovered: Unmanaged memory load: [3CD8140]
		object _50 = 0;
		// not recovered: Unmanaged memory load: [3CD8160]
		object _51 = 0;
		IntPtr methodID8 = _0024WRidvq(intPtr14, (string)_50, (string)_51);
		// not recovered: Unknown call target operand: "SzArrayNew"
		jvalue[] array15 = default;
		if (array15 != null)
		{
			if (array15.Length != 0)
			{
				AndroidJNI.CallVoidMethod(intPtr15, methodID8, array15);
				AndroidJNI.ExceptionClear();
				return array13;
			}
			goto IL_0d0f;
		}
		goto IL_0d1d;
	}

	[Token(Token = "0x6000218")]
	[Address(RVA = "0x1A4D804", Offset = "0x1A49804", Length = "0x4")]
	private static jvalue _0024uXTEpl(IntPtr _1)
	{
		return (jvalue)(nint)_1;
	}

	[Token(Token = "0x6000219")]
	[Address(RVA = "0x1A4D67C", Offset = "0x1A4967C", Length = "0x88")]
	private static IntPtr _0024tcUMBx(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8208]
		object _2 = 0;
		IntPtr intPtr = AndroidJNI.NewStringUTF(_1);
		_0024ZuwJRv(intPtr, (string)_2);
		return intPtr;
	}

	[Token(Token = "0x600021A")]
	[Address(RVA = "0x1A4D704", Offset = "0x1A49704", Length = "0x74")]
	private static IntPtr _0024EbHhNe(string _1)
	{
		IntPtr intPtr = AndroidJNI.FindClass(_1);
		_0024ZuwJRv(intPtr, _1);
		return intPtr;
	}

	[Token(Token = "0x600021B")]
	[Address(RVA = "0x1A4D778", Offset = "0x1A49778", Length = "0x8C")]
	private static IntPtr _0024WRidvq(IntPtr _1, string _2, string _3)
	{
		IntPtr methodID = AndroidJNI.GetMethodID(_1, _2, _3);
		_0024ZuwJRv(methodID, _2);
		return methodID;
	}

	[Token(Token = "0x600021C")]
	[Address(RVA = "0x1A4D968", Offset = "0x1A49968", Length = "0x8C")]
	private static IntPtr _0024fNFzDU(IntPtr _1, string _2, string _3)
	{
		IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(_1, _2, _3);
		_0024ZuwJRv(staticMethodID, _2);
		return staticMethodID;
	}

	[Token(Token = "0x600021D")]
	[Address(RVA = "0x1A4D8C4", Offset = "0x1A498C4", Length = "0xA4")]
	private static IntPtr _0024eSJkjs(IntPtr _1, IntPtr _2, string _3, string _4, params jvalue[] _5)
	{
		IntPtr methodID = _0024WRidvq(_2, _3, _4);
		IntPtr intPtr = AndroidJNI.CallObjectMethod(_1, methodID, _5);
		_0024ZuwJRv(intPtr, _3);
		return intPtr;
	}

	[Token(Token = "0x600021E")]
	[Address(RVA = "0x1A4D808", Offset = "0x1A49808", Length = "0xBC")]
	private static void _0024ZuwJRv(IntPtr _1, string _2)
	{
		_0024TNpGik();
		if (_1 != (IntPtr)0)
		{
			return;
		}
		// not recovered: Method not found @18338E0
		string text = default;
		string message = text + _2;
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj = 0;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600021F")]
	[Address(RVA = "0x1A4D9F4", Offset = "0x1A499F4", Length = "0x1D0")]
	private static void _0024TNpGik()
	{
		IntPtr intPtr = AndroidJNI.ExceptionOccurred();
		bool flag = intPtr == (IntPtr)0;
		object obj = !flag;
		if (obj == null)
		{
			return;
		}
		AndroidJNI.ExceptionClear();
		// not recovered: Unmanaged memory load: [3CD8238]
		object name = 0;
		IntPtr clazz = AndroidJNI.FindClass((string)name);
		// not recovered: Unmanaged memory load: [3CD8230]
		object name2 = 0;
		// not recovered: Unmanaged memory load: [3CD8220]
		object sig = 0;
		IntPtr methodID = AndroidJNI.GetMethodID(clazz, (string)name2, (string)sig);
		// not recovered: Unmanaged memory load: [3CD8228]
		object name3 = 0;
		// not recovered: Unmanaged memory load: [3CD8240]
		object obj2 = 0;
		string text = (string)obj2;
		IntPtr methodID2 = AndroidJNI.GetMethodID(clazz, (string)name3, (string)obj2);
		// not recovered: Unmanaged memory load: [3CD8200]
		object obj3 = 0;
		object obj4 = 0;
		object obj5 = 4;
		IntPtr intPtr2 = intPtr;
		jvalue[] array = default;
		IntPtr obj6;
		bool flag3;
		do
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			IntPtr intPtr3 = AndroidJNI.CallObjectMethod(intPtr2, methodID, array);
			AndroidJNI.ExceptionClear();
			bool flag2 = intPtr3 == (IntPtr)0;
			obj6 = intPtr2;
			if (flag2)
			{
				break;
			}
			obj5--;
			flag3 = (nint)obj5 != 1;
			obj6 = intPtr3;
			text = (string)(object)array;
			obj4 = 0;
			intPtr2 = intPtr3;
		}
		while (flag3);
		// not recovered: Method not found @18338E0
		// not recovered: Unknown call target operand: "SzArrayNew"
		jvalue[] args = default;
		string text2 = AndroidJNI.CallStringMethod(obj6, methodID2, args);
		AndroidJNI.ExceptionClear();
		bool flag4 = string.IsNullOrEmpty(text2);
		bool flag5 = !flag4;
		string message = text2;
		if (!flag5)
		{
			// not recovered: Method not found @18338E0
			string text3 = default;
			message = text3;
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj7 = 0;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000220")]
	[Address(RVA = "0x1A4DBC4", Offset = "0x1A49BC4", Length = "0x68")]
	static _0024VSupdm()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8018]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
