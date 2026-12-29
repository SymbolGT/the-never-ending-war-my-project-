using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001A8")]
public class GunHints : MonoBehaviour
{
	[Token(Token = "0x20001A9")]
	private class _0024hAQsiD
	{
		[Token(Token = "0x4001244")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024ALXwlk;

		[Token(Token = "0x4001245")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024NGXlCR;

		[Token(Token = "0x4001246")]
		[FieldOffset(Offset = "0x20")]
		public Transform _0024wYYahi;

		[Token(Token = "0x4001247")]
		[FieldOffset(Offset = "0x28")]
		public Transform _0024yhnZuX;

		[Token(Token = "0x4001248")]
		[FieldOffset(Offset = "0x30")]
		public TextMeshPro _0024nsvnMH;

		[Token(Token = "0x4001249")]
		[FieldOffset(Offset = "0x38")]
		public string _0024uQCQau;

		[Token(Token = "0x400124A")]
		[FieldOffset(Offset = "0x40")]
		public float _0024BDThnj;

		[Token(Token = "0x400124B")]
		[FieldOffset(Offset = "0x44")]
		public bool _0024JcZzpy;

		[Token(Token = "0x400124C")]
		[FieldOffset(Offset = "0x48")]
		public Vector3 _0024UybcHR;

		[Token(Token = "0x6000E61")]
		[Address(RVA = "0x19DC784", Offset = "0x19D8784", Length = "0x8")]
		public _0024hAQsiD()
		{
		}
	}

	[Token(Token = "0x4001234")]
	[FieldOffset(Offset = "0x20")]
	public float lift;

	[Token(Token = "0x4001235")]
	[FieldOffset(Offset = "0x24")]
	public float fontSize;

	[Token(Token = "0x4001236")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 screenOffset;

	[Token(Token = "0x4001237")]
	[FieldOffset(Offset = "0x34")]
	public int dotCount;

	[Token(Token = "0x4001238")]
	public const string _0024sKsMQY = "war_hints";

	[Token(Token = "0x4001239")]
	private static int _0024hnfmqF;

	[Token(Token = "0x400123A")]
	private const int _0024szfwgN = 2;

	[Token(Token = "0x400123B")]
	private const int _0024JgHTMi = 3;

	[Token(Token = "0x400123C")]
	[FieldOffset(Offset = "0x38")]
	private readonly _0024hAQsiD[] _0024XhgDsf;

	[Token(Token = "0x400123D")]
	[FieldOffset(Offset = "0x40")]
	private Transform _0024buQgxi;

	[Token(Token = "0x400123E")]
	[FieldOffset(Offset = "0x48")]
	private Transform[] _0024vIDMxY;

	[Token(Token = "0x400123F")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 _0024XiwcTb;

	[Token(Token = "0x4001240")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 _0024njkZag;

	[Token(Token = "0x4001241")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024eflnRf;

	[Token(Token = "0x4001242")]
	[FieldOffset(Offset = "0x69")]
	private bool _0024hJfLWk;

	[Token(Token = "0x4001243")]
	[FieldOffset(Offset = "0x6A")]
	private bool _0024QjxXir;

	[Token(Token = "0x170001E6")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x6000E54")]
		[Address(RVA = "0x19DBCDC", Offset = "0x19D7CDC", Length = "0xA0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4B58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			object obj4 = obj3;
			object obj5 = obj3 & 0x80000000L;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD6AE8]
				object key = 0;
				int num = PlayerPrefs.GetInt((string)key, 1);
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v9+98]
				object obj7 = 0;
				obj7 = num;
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v75 @ X8_v11+98]
				object obj9 = 0;
				obj4 = obj9;
			}
			object obj10 = obj4 - 1;
			return obj10 == null;
		}
		[Token(Token = "0x6000E55")]
		[Address(RVA = "0x19DBD7C", Offset = "0x19D7D7C", Length = "0xBC")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD4B58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [3CD6AE8]
			object key = 0;
			// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v58 @ X8_v5+98]
			object obj5 = 0;
			PlayerPrefs.SetInt((string)key, (int)obj5);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0x19DBE38", Offset = "0x19D7E38", Length = "0x3A4")]
	private unsafe void Start()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		Camera main = Camera.main;
		int num = (int)obj;
		bool flag = main;
		bool flag2 = !flag;
		Transform transform = null;
		Camera camera;
		if (!flag2)
		{
			Camera main2 = Camera.main;
			bool flag3 = (object)main2 == null;
			transform = null;
			camera = main;
			if (flag3)
			{
				goto IL_029e;
			}
			Transform transform2 = main2.transform;
			transform = transform2;
		}
		bool flag4 = (object)this == null;
		camera = main;
		_0024hAQsiD[] array = default;
		IndexOutOfRangeException ex = default;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [3CD48F8]
			object obj2 = 0;
			object obj3 = this + 64;
			obj3 = transform;
			// not recovered: Method not found @1833880
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v410 @ X0_v16+98]
			num = 0;
			camera = (Camera)((int*)num)->m_value;
			if (!(UnityEngine.Object)((int*)num)->m_value)
			{
				return;
			}
			array = _0024XhgDsf;
			bool flag5 = _0024XhgDsf == null;
			transform = null;
			if (!flag5)
			{
				int num3 = default;
				int num2 = num3;
				object obj5 = 32;
				_0024hAQsiD[] array2 = _0024XhgDsf;
				Transform transform3 = null;
				int num4 = 0;
				while (true)
				{
					num = array2.Length;
					bool flag6 = num4 >= array2.Length;
					num3 = num2;
					object obj6 = obj5;
					array = array2;
					transform = transform3;
					if (flag6)
					{
						break;
					}
					_0024hAQsiD obj7 = _0024iBejrK((GameMenu)(object)camera, num4);
					bool flag7 = obj7 == null;
					Transform transform4 = (Transform)(object)camera;
					if (!flag7)
					{
						nint num5 = (nint)array2;
						// not recovered: Unmanaged memory load: [v404 @ X8_v15 (Il2CppClass<$hAQsiD[]>)+40]
						transform4 = (Transform)0;
						// not recovered: Method not found @1833984
						bool flag8 = ex == null;
						num3 = num4;
						// not recovered: Unmanaged memory load: [v404 @ X8_v15 (Il2CppClass<$hAQsiD[]>)+40]
						transform = (Transform)0;
						if (flag8)
						{
							goto IL_09c2;
						}
					}
					bool flag9 = num4 < array2.Length;
					object obj8 = !flag9;
					num3 = num4;
					transform = transform4;
					if (obj8 == null)
					{
						num = array2 + num4;
						object obj9 = (object)array2 + obj5;
						// not recovered: Method not found @1833880
						array = _0024XhgDsf;
						int num6 = num4 + 1;
						obj6 = obj5 + 8;
						bool flag10 = _0024XhgDsf == null;
						object obj10 = !flag10;
						num3 = num4;
						transform = (Transform)(object)obj7;
						num2 = num4;
						obj5 = obj6;
						array2 = _0024XhgDsf;
						transform3 = (Transform)(object)obj7;
						num4 = num6;
						if (obj10 != null)
						{
							continue;
						}
						goto IL_029e;
					}
					goto IL_09b4;
				}
				goto IL_02ac;
			}
		}
		goto IL_029e;
		IL_029e:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02ac;
		IL_09c2:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02ac:
		bool flag11 = num < 2;
		object obj11 = !flag11;
		object obj12 = num - 2;
		bool flag12 = obj12 == null;
		object obj13 = ~obj11;
		object obj14 = obj13 | flag12;
		if (obj14 == null)
		{
			_0024hAQsiD obj15 = array[2];
			if (array[2] != null && (object)obj15._0024NGXlCR != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				array = (_0024hAQsiD[])0;
				nint num7 = (nint)array;
				// not recovered: Unmanaged memory load: [v414 @ X8_v20 (Il2CppClass<$hAQsiD[]>)+98]
				num = 0;
				// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+4]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+8]
				object obj17 = 0;
				Vector3 vector = (Vector3)((int*)num)->m_value;
				obj15._0024NGXlCR.localPosition = (Vector3)((int*)num)->m_value;
				bool flag13 = (object)obj15._0024yhnZuX == null;
				transform = null;
				if (!flag13)
				{
					GameObject gameObject = obj15._0024yhnZuX.gameObject;
					bool flag14 = (object)gameObject == null;
					transform = null;
					if (!flag14)
					{
						gameObject.SetActive(value: false);
						// not recovered: Unmanaged memory load: [3CD4D18]
						object obj18 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj19 = this + 72;
						object obj20 = default;
						obj19 = obj20;
						// not recovered: Method not found @1833880
						if (dotCount < 1)
						{
							goto IL_09a4;
						}
						// not recovered: Unmanaged memory load: [3CD6AF0]
						object obj21 = 0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						object obj22 = 32;
						int num3 = 0;
						object obj6 = 0;
						num = 10604544;
						object obj30 = default;
						object obj31 = default;
						while (true)
						{
							Transform[] array3 = _0024vIDMxY;
							Transform transform5 = base.transform;
							bool flag15 = (object)camera == null;
							transform = null;
							if (flag15)
							{
								break;
							}
							nint num8 = (nint)array;
							// not recovered: Unmanaged memory load: [v583 @ X8_v31 (Il2CppClass<$hAQsiD[]>)+98]
							num = 0;
							vector = (Vector3)((int*)num)->m_value;
							// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+4]
							obj16 = 0;
							// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+8]
							obj17 = 0;
							// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
							Transform transform6 = ((GunHints)(object)transform5)._0024chFhlh(transform5, (Material)0, (Vector3)((int*)num)->m_value);
							bool flag16 = _0024vIDMxY == null;
							// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
							num3 = 0;
							transform = transform5;
							if (flag16)
							{
								break;
							}
							bool flag17 = (object)transform6 == null;
							Transform transform7 = transform5;
							if (!flag17)
							{
								nint num9 = (nint)array3;
								// not recovered: Unmanaged memory load: [v405 @ X8_v41 (Il2CppClass<UnityEngine.Transform[]>)+40]
								transform7 = (Transform)0;
								// not recovered: Method not found @1833984
								bool flag18 = ex == null;
								// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
								num3 = 0;
								// not recovered: Unmanaged memory load: [v405 @ X8_v41 (Il2CppClass<UnityEngine.Transform[]>)+40]
								transform = (Transform)0;
								if (flag18)
								{
									goto IL_09c2;
								}
							}
							bool flag19 = (nint)obj6 < array3.Length;
							object obj23 = !flag19;
							// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
							num3 = 0;
							transform = transform7;
							if (obj23 == null)
							{
								object obj24 = (object)_0024vIDMxY + obj22;
								// not recovered: Method not found @1833880
								num = (int)obj19;
								bool flag20 = obj19 == null;
								// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
								num3 = 0;
								transform = transform6;
								if (flag20)
								{
									break;
								}
								object obj25 = obj6;
								// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+18]
								bool flag21 = (nint)obj25 < 0;
								object obj26 = !flag21;
								// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
								num3 = 0;
								transform = transform6;
								if (obj26 == null)
								{
									// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
									bool flag22 = (nint)0 == 0;
									// not recovered: Unmanaged memory load: [v280 @ X20_v11 (UnityEngine.Camera)+38]
									num3 = 0;
									transform = transform6;
									if (flag22)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
									((UnityEngine.Object)0).name = (string)obj21;
									num = (int)obj19;
									bool flag23 = obj19 == null;
									num3 = 0;
									transform = (Transform)obj21;
									if (flag23)
									{
										break;
									}
									object obj27 = obj6;
									// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+18]
									bool flag24 = (nint)obj27 < 0;
									object obj28 = !flag24;
									num3 = 0;
									transform = (Transform)obj21;
									if (obj28 == null)
									{
										// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
										bool flag25 = (nint)0 == 0;
										num3 = 0;
										transform = (Transform)obj21;
										if (flag25)
										{
											break;
										}
										nint num10 = (nint)array;
										// not recovered: Unmanaged memory load: [v591 @ X8_v37 (Il2CppClass<$hAQsiD[]>)+98]
										object obj29 = 0;
										// not recovered: Unmanaged memory load: [v592 @ X8_v38+C]
										vector = (Vector3)(0 * obj30);
										// not recovered: Unmanaged memory load: [v592 @ X8_v38+14]
										nint num11 = 0;
										// not recovered: Unmanaged memory load: [A1DA40]
										obj17 = num11 * 0;
										// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
										((Transform)0).localScale = vector;
										num = (int)obj19;
										bool flag26 = obj19 == null;
										obj16 = obj31;
										num3 = 0;
										transform = null;
										if (flag26)
										{
											break;
										}
										object obj32 = obj6;
										// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+18]
										bool flag27 = (nint)obj32 < 0;
										object obj33 = !flag27;
										obj16 = obj31;
										num3 = 0;
										transform = null;
										if (obj33 == null)
										{
											// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
											bool flag28 = (nint)0 == 0;
											obj16 = obj31;
											num3 = 0;
											transform = null;
											if (flag28)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v271 @ X8_v19 (System.Int32)+v100 @ X26_v5]
											GameObject gameObject2 = ((Component)0).gameObject;
											bool flag29 = (object)gameObject2 == null;
											obj16 = obj31;
											num3 = 0;
											transform = null;
											if (flag29)
											{
												break;
											}
											gameObject2.SetActive(value: false);
											num = dotCount;
											obj6++;
											obj22 += 8;
											bool flag30 = (nint)obj6 < dotCount;
											obj16 = obj31;
											num3 = 0;
											if (flag30)
											{
												continue;
											}
											goto IL_09a4;
										}
									}
								}
							}
							goto IL_09b4;
						}
					}
				}
			}
			goto IL_029e;
		}
		goto IL_09b4;
		IL_09b4:
		ex = new IndexOutOfRangeException();
		goto IL_09c2;
		IL_09a4:
		_0024hJfLWk = true;
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0x19DC1DC", Offset = "0x19D81DC", Length = "0x438")]
	private _0024hAQsiD _0024iBejrK(GameMenu _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD6AF8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6B00]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj3 = 0;
		object obj4 = new object();
		int num = default;
		string text = num.ToString();
		string text2 = (string)obj2 + text;
		GameObject gameObject = new GameObject(text2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if (obj4 != null)
			{
				object obj5 = obj4 + 16;
				obj5 = transform;
				// not recovered: Method not found @1833880
				if ((object)this != null)
				{
					Transform parent = base.transform;
					if (obj5 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4B48]
						object obj6 = 0;
						((Transform)obj5).SetParent(parent, false);
						GameObject gameObject2 = new GameObject((string)obj6);
						if ((object)gameObject2 != null)
						{
							Transform transform2 = gameObject2.transform;
							object obj7 = obj4 + 24;
							obj7 = transform2;
							// not recovered: Method not found @1833880
							if (obj7 != null)
							{
								((Transform)obj7).SetParent((Transform)obj5, false);
								if (obj7 != null)
								{
									((Transform)obj7).localPosition = (Vector3)0;
									if ((object)_1 != null)
									{
										// not recovered: Unmanaged memory load: [3CD4870]
										object obj8 = 0;
										object obj9 = obj8;
										// not recovered: Unmanaged memory load: [v280 @ X8_v9+98]
										object obj10 = 0;
										object obj11 = obj7;
										// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+18]
										Transform transform3 = ((GunHints)obj11)._0024chFhlh((Transform)0, _1.faceMaterial, (Vector3)obj10);
										object obj12 = obj4 + 32;
										obj12 = transform3;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+10]
										GunHints gunHints = default;
										Transform transform4 = gunHints._0024chFhlh((Transform)0, _1.darkMaterial, (Vector3)0);
										object obj13 = obj4 + 40;
										obj13 = transform4;
										// not recovered: Method not found @1833880
										if (obj13 != null)
										{
											// not recovered: Unmanaged memory load: [3CD6B08]
											object obj14 = 0;
											object obj15 = obj13;
											// not recovered: Unmanaged memory load: [A1DA8C]
											((Transform)obj15).localScale = (Vector3)0;
											GameObject gameObject3 = new GameObject((string)obj14);
											if ((object)gameObject3 != null)
											{
												Transform transform5 = gameObject3.transform;
												if ((object)transform5 != null)
												{
													transform5.SetParent((Transform)obj7, worldPositionStays: false);
													Transform transform6 = gameObject3.transform;
													if ((object)transform6 != null)
													{
														// not recovered: Unmanaged memory load: [3CD4970]
														object obj16 = 0;
														transform6.localPosition = (Vector3)0;
														// not recovered: Method not found @1E8AC94
														object obj17 = obj4 + 48;
														object obj18 = default;
														obj17 = obj18;
														// not recovered: Method not found @1833880
														bool flag = _1.font;
														bool flag2 = !flag;
														bool flag3 = false;
														if (!flag2)
														{
															if (obj17 == null)
															{
																goto IL_065b;
															}
															((TMP_Text)obj17).font = _1.font;
															flag3 = false;
														}
														if (obj17 != null)
														{
															((TMP_Text)obj17).fontSize = fontSize;
															object obj19 = obj17;
															if (obj17 != null)
															{
																object obj20 = obj19;
																// not recovered: Indirect call: [v219 @ X8_v15+2A0] (should have been resolved before IL gen)
																if (obj17 != null)
																{
																	((TMP_Text)obj17).alignment = TextAlignmentOptions.Center;
																	if (obj17 != null)
																	{
																		((TMP_Text)obj17).textWrappingMode = TextWrappingModes.NoWrap;
																		if (obj17 != null)
																		{
																			((TMP_Text)obj17).overflowMode = TextOverflowModes.Overflow;
																			if (obj17 != null)
																			{
																				RectTransform rectTransform = ((TMP_Text)obj17).rectTransform;
																				if ((object)rectTransform != null)
																				{
																					// not recovered: Unmanaged memory load: [A1DF3C]
																					rectTransform.sizeDelta = (Vector2)0;
																					if (obj17 != null)
																					{
																						// not recovered: Unmanaged memory load: [3CD4968]
																						object obj21 = 0;
																						// not recovered: Method not found @1E45870
																						Renderer renderer = default;
																						if ((object)renderer != null)
																						{
																							renderer.shadowCastingMode = ShadowCastingMode.Off;
																							if (obj5 != null)
																							{
																								GameObject gameObject4 = ((Component)obj5).gameObject;
																								if ((object)gameObject4 != null)
																								{
																									gameObject4.SetActive(value: false);
																									return (_0024hAQsiD)obj4;
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_065b;
		IL_065b:
		return (_0024hAQsiD)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000E58")]
	[Address(RVA = "0x19DC614", Offset = "0x19D8614", Length = "0x170")]
	private Transform _0024chFhlh(Transform _1, Material _2, Vector3 _3)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj2 = default;
			UnityEngine.Object.DestroyImmediate(obj2);
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD48E8]
					object obj3 = 0;
					transform2.localPosition = _3;
					// not recovered: Method not found @1E8AD04
					Renderer renderer = default;
					if ((object)renderer != null)
					{
						renderer.sharedMaterial = _2;
						renderer.shadowCastingMode = ShadowCastingMode.Off;
						renderer.receiveShadows = false;
						return gameObject.transform;
					}
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000E59")]
	[Address(RVA = "0x19DC78C", Offset = "0x19D878C", Length = "0xD8")]
	private void _0024qTuwsN(int _1, string _2, Vector3 _3)
	{
		_0024hAQsiD[] array = _0024XhgDsf;
		if (_0024XhgDsf != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_0216;
			}
			object obj5 = _0024XhgDsf + _1;
			// not recovered: Unmanaged memory load: [v70 @ X8_v4+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v70 @ X8_v4+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v70 @ X8_v4+20]
				object obj7 = (nint)0 + (nint)56;
				_ = 1;
				if ((string)obj7 == _2)
				{
					return;
				}
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v42 @ X21_v3+30]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v42 @ X21_v3+30]
				if ((nint)0 != 0)
				{
					object obj9 = obj8;
					// not recovered: Indirect call: [v72 @ X8_v6+530] (should have been resolved before IL gen)
					// not recovered: Unmanaged memory load: [v42 @ X21_v3+30]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v42 @ X21_v3+30]
						Vector2 preferredValues = ((TMP_Text)0).GetPreferredValues(_2);
						// not recovered: Unmanaged memory load: [v42 @ X21_v3+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [A1D964]
							Vector3 localScale = _3 + 0;
							// not recovered: Unmanaged memory load: [v42 @ X21_v3+20]
							((Transform)0).localScale = localScale;
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0216;
		IL_0216:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E5A")]
	[Address(RVA = "0x19DC864", Offset = "0x19D8864", Length = "0x7A0")]
	private unsafe void LateUpdate()
	{
		if (~(_0024hJfLWk ? 1u : 0u) != 0)
		{
			return;
		}
		object obj = this + 64;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				Transform transform = main2.transform;
				obj = transform;
				// not recovered: Method not found @1833880
			}
		}
		_0024hAQsiD[] array = _0024XhgDsf;
		object obj3 = array.Length;
		if (array.Length < 1)
		{
			goto IL_0159;
		}
		object obj4 = array + 32;
		object obj5 = 0;
		while (true)
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
			object obj6 = !flag3;
			if (obj6 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v522 @ X10_v5+v524 @ X9_v21*8]
			object obj7 = 0;
			int num31 = 0;
			obj5++;
			obj3 = array.Length;
			if ((nint)obj5 < array.Length)
			{
				continue;
			}
			goto IL_0159;
		}
		goto IL_0a79;
		IL_0159:
		// not recovered: Unmanaged memory load: [3CD54E0]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v753 @ X0_v16+98]
		object obj10 = 0;
		UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
		Vector3 vector = default;
		if ((bool)(UnityEngine.Object)obj10)
		{
			// not recovered: Unmanaged memory load: [v632 @ X21_v8 (UnityEngine.Object)+E0]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v632 @ X21_v8 (UnityEngine.Object)+E0]
				Vector3 position = ((Transform)0).position;
				_0024XiwcTb = vector;
			}
		}
		object obj12 = this + 92;
		obj12 = _0024XiwcTb;
		int num32 = 0;
		// not recovered: Unmanaged memory load: [v518 @ X22_v7-4]
		int num33 = 0;
		bool flag4;
		if ((bool)(UnityEngine.Object)obj10)
		{
			// not recovered: Unmanaged memory load: [v632 @ X21_v8 (UnityEngine.Object)+118]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v682 @ X8_v75+20]
			if ((nint)0 != 0)
			{
				if (_0024ZMneaX)
				{
					_0024cTGhWQ((GunHands)obj10);
					flag4 = (byte)(int)this != 0;
				}
				goto IL_026a;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4B58]
		object obj14 = 0;
		flag4 = (byte)(int)obj14 != 0;
		goto IL_026a;
		IL_026a:
		if (_0024ZMneaX && (bool)(UnityEngine.Object)obj10)
		{
			bool flag5 = ((GunHands)obj10)._0024lXMXvH(out string _, out Vector3 _2);
			bool flag6 = !flag5;
			object obj15 = 0;
			string text = (string)(&_2);
			if (!flag6)
			{
				_0024KwOvsV(_);
				obj12 = _2;
				int num34 = 0;
				obj15 = 0;
				text = (string)(&_2);
			}
		}
		if (_0024ZMneaX)
		{
			// not recovered: Unmanaged memory load: [3CD6B10]
			object obj16 = 0;
			object obj17 = obj16;
			// not recovered: Unmanaged memory load: [v856 @ X8_v56+98]
			object obj18 = 0;
			if ((bool)(UnityEngine.Object)obj18)
			{
				object obj19 = obj16;
				// not recovered: Unmanaged memory load: [v908 @ X8_v60+98]
				object obj20 = 0;
				if (((Behaviour)obj20).isActiveAndEnabled)
				{
					object obj21 = obj16;
					// not recovered: Unmanaged memory load: [v941 @ X8_v64+98]
					object obj22 = 0;
					bool flag7 = ((Stims)obj22)._0024hynEJu(out string _3, out Vector3 _4);
					bool flag8 = !flag7;
					object obj15 = 0;
					string text = (string)(&_4);
					if (!flag8)
					{
						_0024KwOvsV(_3);
						obj12 = _4;
						int num35 = 0;
						obj15 = 0;
						text = (string)(&_4);
					}
				}
			}
		}
		if (_0024ZMneaX && (bool)(UnityEngine.Object)obj && (bool)(UnityEngine.Object)obj10)
		{
			// not recovered: Unmanaged memory load: [v632 @ X21_v8 (UnityEngine.Object)+118]
			object obj23 = 0;
			// not recovered: Unmanaged memory load: [v685 @ X8_v42+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CD6588]
				object obj24 = 0;
				object obj25 = obj24;
				// not recovered: Unmanaged memory load: [v962 @ X8_v46+98]
				object obj26 = 0;
				if ((bool)(UnityEngine.Object)obj26)
				{
					object obj27 = obj24;
					// not recovered: Unmanaged memory load: [v976 @ X8_v50+98]
					object obj28 = 0;
					Vector3 position2 = ((Transform)obj).position;
					bool flag9 = ((GunParts)obj28)._0024UzKyrY((GunHands)obj10, vector, out string _5, out Vector3 _6);
					bool flag10 = !flag9;
					object obj15 = (object)(&_6);
					string text = (string)(&_5);
					if (!flag10)
					{
						_0024qTuwsN(3, _5, _6);
						double num = 0.0;
						obj15 = (object)(&_6);
					}
				}
			}
		}
		_0024hAQsiD[] array2 = _0024XhgDsf;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj29 = 0;
		double num2 = 3.0;
		double num3 = 0.0;
		double num4 = 1.0;
		object obj30 = 0;
		Vector3 forward = default;
		Vector3 upwards = default;
		while (true)
		{
			bool flag11 = (nint)obj30 < array2.Length;
			object obj31 = !flag11;
			if ((nint)obj30 >= array2.Length)
			{
				return;
			}
			if (obj31 != null)
			{
				break;
			}
			object obj32 = (object)array2 + obj30;
			// not recovered: Unmanaged memory load: [v688 @ X8_v24+20]
			_0024hAQsiD obj33 = (_0024hAQsiD)0;
			double num5 = (obj33._0024JcZzpy ? num4 : num3);
			obj33._0024BDThnj = (float)num5;
			bool flag13;
			if (num5 > 0.0)
			{
				bool flag12 = (UnityEngine.Object)obj;
				flag13 = flag12;
			}
			else
			{
				flag13 = false;
			}
			GameObject gameObject = obj33._0024ALXwlk.gameObject;
			bool activeSelf = gameObject.activeSelf;
			if (flag13 != activeSelf)
			{
				GameObject gameObject2 = obj33._0024ALXwlk.gameObject;
				gameObject2.SetActive(flag13);
				string text = null;
			}
			if ((nint)obj30 == 2)
			{
				_0024cmCOSN(obj33, flag13);
			}
			else if (flag13)
			{
				// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+50]
				double num6 = 0.0;
				obj33._0024ALXwlk.position = obj33._0024UybcHR;
				Vector3 position3 = ((Transform)obj).position;
				object obj34 = obj33._0024UybcHR - obj33._0024UybcHR;
				// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+50]
				double num7 = 0.0;
				// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+50]
				double num8 = num7 - 0.0;
				object obj35 = obj34 * obj34;
				double num9 = num8 * num8;
				double num10 = (double)obj35 + num9;
				double num11 = num10;
				// not recovered: Unmanaged memory load: [A1DF14]
				if (num11 > 0.0)
				{
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					Quaternion rotation;
					Vector3 vector2;
					if ((nint)obj35 > 0)
					{
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						rotation = (Quaternion)(num8 / obj35);
						object obj36 = obj29;
						// not recovered: Unmanaged memory load: [v1092 @ X8_v40+98]
						object obj37 = 0;
						// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+50]
						vector2 = (Vector3)((nint)0 / (nint)0);
					}
					else
					{
						object obj38 = obj29;
						// not recovered: Unmanaged memory load: [v1097 @ X8_v38+98]
						object obj37 = 0;
						vector2 = (Vector3)obj37;
						// not recovered: Unmanaged memory load: [v691 @ X8_v37+8]
						rotation = (Quaternion)0;
					}
					// not recovered: Unmanaged memory load: [v691 @ X8_v37+20]
					num6 = 0.0;
					Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
					obj33._0024ALXwlk.rotation = rotation;
					// not recovered: Unmanaged memory load: [v691 @ X8_v37+18]
					upwards = (Vector3)0;
					forward = vector2;
					string text = null;
				}
				float num12 = obj33._0024BDThnj + obj33._0024BDThnj;
				float num13 = obj33._0024BDThnj * obj33._0024BDThnj;
				double num14 = num2 - (double)num12;
				double num15 = (double)num13 * num14;
				if ((nint)obj30 == 3)
				{
					Vector3 position4 = ((Transform)obj).position;
					float num16 = (float)obj33._0024UybcHR - num13;
					// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+4C]
					double num17 = 0.0 - num14;
					// not recovered: Unmanaged memory load: [v516 @ X22_v10 (GunHints+$hAQsiD)+50]
					double num18 = 0.0 - num6;
					float num19 = num16 * num16;
					double num20 = num17 * num17;
					double num21 = num18 * num18;
					double num22 = (double)num19 + num20;
					double num23 = num21 + num22;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					double num24 = num23;
					// not recovered: Unmanaged memory load: [A1D90C]
					double num25 = num24 / 0.0;
					bool flag14 = num25 < 1.0;
					double num26 = 1.0;
					if (!flag14)
					{
						bool flag15 = !(num25 > 3.0);
						num26 = num25;
						if (!flag15)
						{
							num26 = 3.0;
						}
					}
					num15 *= num26;
					num10 = num6;
					num8 = num14;
					num2 = 3.0;
					num3 = 0.0;
					num4 = 1.0;
				}
				object obj39 = obj29;
				// not recovered: Unmanaged memory load: [v1087 @ X8_v31+98]
				object obj40 = 0;
				double num27 = num15;
				// not recovered: Unmanaged memory load: [v997 @ X8_v32+14]
				double num = num27 * 0.0;
				double num28 = num15;
				// not recovered: Unmanaged memory load: [v997 @ X8_v32+10]
				double num29 = num28 * 0.0;
				double num30 = num15;
				// not recovered: Unmanaged memory load: [v997 @ X8_v32+C]
				Vector3 localScale = (Vector3)(num30 * 0);
				obj33._0024ALXwlk.localScale = localScale;
			}
			array2 = _0024XhgDsf;
			obj30++;
			bool flag16 = _0024XhgDsf == null;
			object obj41 = !flag16;
			if (obj41 == null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_0a79;
		IL_0a79:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E5B")]
	[Address(RVA = "0x19DE414", Offset = "0x19DA414", Length = "0x44")]
	private void _0024KwOvsV(string _1)
	{
		_0024hAQsiD[] array = _0024XhgDsf;
		_0024QjxXir = false;
		if (_0024XhgDsf != null)
		{
			bool flag = array.Length < 2;
			object obj = !flag;
			object obj2 = array.Length - 2;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_00f3;
			}
			_0024hAQsiD obj5 = array[2];
			if (array[2] != null)
			{
				_0024qTuwsN(2, _1, obj5._0024UybcHR);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_00f3;
		IL_00f3:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000E5C")]
	[Address(RVA = "0x19DEB78", Offset = "0x19DAB78", Length = "0x4E0")]
	private void _0024cmCOSN(_0024hAQsiD _1, bool _2)
	{
		bool flag = default;
		if (flag)
		{
			if ((object)_0024buQgxi != null)
			{
				Vector3 vector = screenOffset;
				Vector3 vector2 = _0024buQgxi.TransformPoint(screenOffset);
				if (~(_0024eflnRf ? 1u : 0u) == 0)
				{
					if (_1 == null)
					{
						goto IL_0969;
					}
					float deltaTime = Time.deltaTime;
					float num = deltaTime * -9f;
					// not recovered: Method not found @3AE3DA0
					double num2 = 1.0 - (double)num;
					bool flag2 = num2 < 0.0;
					double num3 = 0.0;
					if (!flag2)
					{
						bool flag3 = !(num2 > 1.0);
						num3 = num2;
						if (!flag3)
						{
							num3 = 1.0;
						}
					}
					// not recovered: Unmanaged memory load: [this @ X0 (GunHints)+30]
					double num4 = 0.0;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHints+$hAQsiD)+50]
					double num5 = num4 - 0.0;
					object obj = vector - _1._0024UybcHR;
					double num6 = num5 * num3;
					object obj3 = default;
					object obj2 = obj * obj3;
					// not recovered: Unmanaged memory load: [_1 @ X1 (GunHints+$hAQsiD)+50]
					double num7 = 0.0 + num6;
					vector = _1._0024UybcHR + obj2;
				}
				else
				{
					if (_1 == null)
					{
						goto IL_0969;
					}
					// not recovered: Unmanaged memory load: [this @ X0 (GunHints)+30]
					double num7 = 0.0;
				}
				_1._0024UybcHR = vector;
				_0024eflnRf = true;
				if ((object)_1._0024ALXwlk != null)
				{
					_1._0024ALXwlk.position = _1._0024UybcHR;
					if ((object)_0024buQgxi != null)
					{
						Vector3 position = _0024buQgxi.position;
						if ((object)_0024buQgxi != null)
						{
							Vector3 up = _0024buQgxi.up;
							Vector3 vector3 = _1._0024UybcHR - _1._0024UybcHR;
							Vector3 forward = default;
							Vector3 upwards = default;
							Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
							if ((object)_1._0024ALXwlk != null)
							{
								_1._0024ALXwlk.rotation = (Quaternion)_1._0024UybcHR;
								if ((object)_1._0024ALXwlk != null)
								{
									// not recovered: Unmanaged memory load: [3CD4870]
									object obj4 = 0;
									float num8 = _1._0024BDThnj + _1._0024BDThnj;
									float num9 = _1._0024BDThnj * _1._0024BDThnj;
									object obj5 = obj4;
									// not recovered: Unmanaged memory load: [v667 @ X8_v10+98]
									object obj6 = 0;
									double num10 = 3.0 - (double)num8;
									double num11 = (double)num9 * num10;
									double num12 = num11;
									// not recovered: Unmanaged memory load: [v668 @ X8_v11+10]
									double num13 = num12 * 0.0;
									// not recovered: Unmanaged memory load: [v668 @ X8_v11+C]
									Vector3 vector4 = (Vector3)(num11 * 0);
									_1._0024ALXwlk.localScale = vector4;
									if (~(_0024QjxXir ? 1u : 0u) == 0)
									{
										Transform[] array = _0024vIDMxY;
										if (_0024vIDMxY != null)
										{
											object obj7 = array.Length;
											if (array.Length < 1)
											{
												return;
											}
											object obj8 = 0;
											while (true)
											{
												bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
												object obj9 = !flag4;
												if (obj9 != null)
												{
													break;
												}
												object obj10 = (object)_0024vIDMxY + obj8;
												// not recovered: Unmanaged memory load: [v239 @ X8_v21+20]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v239 @ X8_v21+20]
													GameObject gameObject = ((Component)0).gameObject;
													if ((object)gameObject != null)
													{
														if (gameObject.activeSelf)
														{
															// not recovered: Unmanaged memory load: [v239 @ X8_v21+20]
															GameObject gameObject2 = ((Component)0).gameObject;
															if ((object)gameObject2 == null)
															{
																goto IL_0969;
															}
															gameObject2.SetActive(value: false);
														}
														obj7 = array.Length;
														obj8++;
														if ((nint)obj8 >= array.Length)
														{
															return;
														}
														continue;
													}
												}
												goto IL_0969;
											}
											goto IL_0977;
										}
									}
									else if ((object)_1._0024ALXwlk != null)
									{
										Vector3 up2 = _1._0024ALXwlk.up;
										Transform[] array2 = _0024vIDMxY;
										if (_0024vIDMxY != null)
										{
											// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
											double num14 = (double)vector4 * num13;
											double num15 = num11;
											// not recovered: Unmanaged memory load: [A1DAEC]
											double num16 = num15 * 0.0;
											object obj11 = default;
											double num17 = num14 * (double)obj11;
											double num18 = (double)_1._0024UybcHR + num17;
											double num19 = (double)_0024njkZag - num18;
											object obj12 = 0;
											forward = vector3;
											upwards = _1._0024UybcHR;
											object obj16 = default;
											Vector3 vector5 = default;
											while (true)
											{
												if ((nint)obj12 >= array2.Length)
												{
													return;
												}
												bool flag5 = (nint)obj12 < array2.Length;
												object obj13 = !flag5;
												if (obj13 != null)
												{
													break;
												}
												object obj14 = (object)array2 + obj12;
												// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
													GameObject gameObject3 = ((Component)0).gameObject;
													if ((object)gameObject3 != null)
													{
														bool activeSelf = gameObject3.activeSelf;
														bool flag6 = !activeSelf;
														object obj15 = !flag6;
														if (obj15 == null)
														{
															// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
															GameObject gameObject4 = ((Component)0).gameObject;
															if ((object)gameObject4 == null)
															{
																goto IL_0969;
															}
															gameObject4.SetActive(value: true);
														}
														double num20 = (double)obj12 + 0.5;
														double num21 = num20 / (double)array2.Length;
														if (num21 < 0.0 || !(num21 > 1.0))
														{
															double num22 = num19 * (double)obj16;
															vector5 = (Vector3)(num18 + num22);
															// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
															((Transform)0).position = vector5;
															// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
															Vector3 position2 = ((Transform)0).position;
															if ((object)_0024buQgxi == null)
															{
																goto IL_0969;
															}
														}
														Vector3 position3 = _0024buQgxi.position;
														if ((object)_0024buQgxi != null)
														{
															Vector3 vector6 = vector5 - vector5;
															Vector3 up3 = _0024buQgxi.up;
															Quaternion quaternion2 = Quaternion.Internal_LookRotation(in forward, in upwards);
															// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
															((Transform)0).rotation = (Quaternion)vector5;
															double num23 = 1.0 - num21;
															if (num21 < num23)
															{
																num23 = num21;
															}
															double num24 = num23 * 6.0;
															bool flag7 = num24 < 0.0;
															double num25 = 0.0;
															if (!flag7)
															{
																bool flag8 = !(num24 > 1.0);
																num25 = num24;
																if (!flag8)
																{
																	num25 = 1.0;
																}
															}
															object obj17 = obj4;
															double num26 = num16 * num25;
															// not recovered: Unmanaged memory load: [v820 @ X8_v16+98]
															object obj18 = 0;
															// not recovered: Unmanaged memory load: [v822 @ X8_v17+C]
															Vector3 localScale = (Vector3)(num26 * 0);
															// not recovered: Unmanaged memory load: [v241 @ X8_v15+20]
															((Transform)0).localScale = localScale;
															array2 = _0024vIDMxY;
															obj12++;
															bool flag9 = _0024vIDMxY == null;
															object obj19 = !flag9;
															forward = vector6;
															upwards = vector5;
															if (obj19 != null)
															{
																continue;
															}
														}
													}
												}
												goto IL_0969;
											}
											goto IL_0977;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		else
		{
			Transform[] array3 = _0024vIDMxY;
			_0024eflnRf = false;
			if (_0024vIDMxY != null)
			{
				object obj20 = array3.Length;
				if (array3.Length < 1)
				{
					return;
				}
				object obj21 = 0;
				while (true)
				{
					bool flag10 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
					object obj22 = !flag10;
					if (obj22 != null)
					{
						break;
					}
					object obj23 = (object)_0024vIDMxY + obj21;
					// not recovered: Unmanaged memory load: [v236 @ X8_v6+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v236 @ X8_v6+20]
						GameObject gameObject5 = ((Component)0).gameObject;
						if ((object)gameObject5 != null)
						{
							if (gameObject5.activeSelf)
							{
								// not recovered: Unmanaged memory load: [v236 @ X8_v6+20]
								GameObject gameObject6 = ((Component)0).gameObject;
								if ((object)gameObject6 == null)
								{
									goto IL_0969;
								}
								gameObject6.SetActive(value: false);
								flag = false;
							}
							obj20 = array3.Length;
							obj21++;
							if ((nint)obj21 >= array3.Length)
							{
								return;
							}
							continue;
						}
					}
					goto IL_0969;
				}
				goto IL_0977;
			}
		}
		goto IL_0969;
		IL_0977:
		throw new IndexOutOfRangeException();
		IL_0969:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0977;
	}

	[Token(Token = "0x6000E5D")]
	[Address(RVA = "0x19DD004", Offset = "0x19D9004", Length = "0x1410")]
	private unsafe void _0024cTGhWQ(GunHands _1)
	{
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X8_v5+98]
		object obj3 = 0;
		Vector3 _2;
		nint num = default;
		object obj9;
		object obj10;
		Vector3 vector2;
		Vector3 vector = default;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v133 @ X8_v279+98]
			object obj5 = 0;
			if (obj5 == null)
			{
				goto IL_22ca;
			}
			bool flag = ((Grenades)obj5)._0024vAXoGm(out _2);
			bool flag2 = !flag;
			num = unchecked((nint)null);
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj6 = 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v718 @ X8_v283+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v720 @ X8_v284+18]
				obj9 = 0 * vector;
				// not recovered: Unmanaged memory load: [3CD6B20]
				obj10 = 0;
				vector2 = _2;
				goto IL_2319;
			}
		}
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v142 @ X8_v16+98]
		object obj12 = 0;
		if ((bool)(UnityEngine.Object)obj12)
		{
			object obj13 = obj;
			// not recovered: Unmanaged memory load: [v734 @ X8_v267+98]
			object obj14 = 0;
			if (obj14 == null)
			{
				goto IL_22ca;
			}
			bool flag3 = ((Grenades)obj14)._0024jtsSfy(out _2);
			bool flag4 = !flag3;
			num = unchecked((nint)null);
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj15 = 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj16 = obj15;
				// not recovered: Unmanaged memory load: [v1196 @ X8_v271+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v1198 @ X8_v272+18]
				obj9 = 0 * vector;
				// not recovered: Unmanaged memory load: [3CD6B40]
				obj10 = 0;
				vector2 = _2;
				goto IL_2319;
			}
		}
		bool flag5 = _0024buQgxi;
		bool flag6 = !flag5;
		Vector3 _3 = (Vector3)0;
		double num2 = default;
		object obj24;
		object obj25;
		Vector3 vector3;
		if (!flag6)
		{
			bool flag7 = Traitors._0024RNniif;
			bool flag8 = !flag7;
			_3 = (Vector3)0;
			if (!flag8)
			{
				if ((object)_0024buQgxi != null)
				{
					// not recovered: Unmanaged memory load: [3CD6238]
					object obj18 = 0;
					object obj19 = obj18;
					// not recovered: Unmanaged memory load: [v1385 @ X8_v256+98]
					object obj20 = 0;
					Vector3 position = _0024buQgxi.position;
					if (obj20 != null)
					{
						bool flag9 = ((Traitors)obj20)._0024ofUhRw(vector, 2.5f, out _3);
						bool flag10 = !flag9;
						num2 = 2.5;
						num = unchecked((nint)null);
						if (flag10)
						{
							goto IL_02db;
						}
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj21 = 0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						object obj22 = obj21;
						// not recovered: Unmanaged memory load: [v1483 @ X8_v260+98]
						object obj23 = 0;
						// not recovered: Unmanaged memory load: [v1485 @ X8_v261+18]
						obj24 = 0 * vector;
						// not recovered: Unmanaged memory load: [3CD6BE8]
						obj25 = 0;
						vector3 = _3;
						goto IL_23c9;
					}
				}
				goto IL_22ca;
			}
		}
		goto IL_02db;
		IL_28a7:
		object obj26;
		object obj27;
		object obj28;
		string text = (string)obj26 + (string)obj27 + (string)obj28;
		string _4 = text;
		goto IL_27cf;
		IL_06db:
		// not recovered: Unmanaged memory load: [v390 @ X24_v21+70]
		Component component = (Component)0;
		// not recovered: Unmanaged memory load: [v390 @ X24_v21+70]
		object obj36 = default;
		object obj35 = default;
		string text2;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v514 @ X0_v170 (UnityEngine.Component)+28]
			object obj29;
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD6B70]
				obj29 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD6B88]
				obj29 = 0;
			}
			// not recovered: Unmanaged memory load: [v390 @ X24_v21+70]
			Transform transform = ((Component)0).transform;
			if ((object)transform != null)
			{
				Vector3 position2 = transform.position;
				if ((object)this != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj30 = 0;
					object obj31 = obj30;
					// not recovered: Unmanaged memory load: [v1757 @ X8_v221+98]
					object obj32 = 0;
					// not recovered: Unmanaged memory load: [v1426 @ X8_v222+20]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj33 = num3 * 0;
					// not recovered: Unmanaged memory load: [v1426 @ X8_v222+1C]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj34 = num4 * 0;
					// not recovered: Unmanaged memory load: [v1426 @ X8_v222+18]
					double num5 = 0.0;
					// not recovered: Unmanaged memory load: [A1DE08]
					num2 = num5 * 0.0;
					obj35 += obj33;
					obj36 += obj34;
					vector += num2;
					_0024qTuwsN(1, (string)obj29, vector);
					text2 = (string)obj29;
					goto IL_0851;
				}
			}
		}
		goto IL_22ca;
		IL_28ca:
		Vector3 vector5;
		Vector3 vector4 = vector5;
		goto IL_2a13;
		IL_2a21:
		Vector3 vector6;
		vector4 = vector6;
		goto IL_283b;
		IL_29a1:
		bool flag11;
		object obj37 = !flag11;
		object obj39;
		object obj40;
		object obj38 = ((obj37 != null) ? obj39 : obj40);
		goto IL_2a06;
		IL_2a06:
		_4 = (string)obj38;
		goto IL_28ca;
		IL_14e5:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj41 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj42 = obj41;
		// not recovered: Unmanaged memory load: [v1895 @ X8_v50+98]
		object obj43 = 0;
		// not recovered: Unmanaged memory load: [v1897 @ X8_v51+18]
		GunHands._0024ZSYPRu obj44;
		obj24 = 0 * obj44._0024qEJIHU;
		// not recovered: Unmanaged memory load: [3CD6BC0]
		obj25 = 0;
		Vector3 _5;
		vector3 = _5;
		goto IL_23c9;
		IL_1da5:
		Gun gun;
		if (~(gun.hasMag ? 1u : 0u) != 0)
		{
			goto IL_204b;
		}
		bool flag12 = gun.rounds == 0;
		object obj45 = !flag12;
		object obj47;
		if (obj45 != null || gun.chamber == 1)
		{
			if (~(gun._0024plpFXp ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CD6B18]
				object obj46 = 0;
				string text3 = (string)obj46 + (string)obj47;
				_4 = text3;
				goto IL_28ca;
			}
			if (gun.action == GunAction.Bolt)
			{
				goto IL_21fb;
			}
			// not recovered: Unmanaged memory load: [3CD6BD8]
			obj40 = 0;
			// not recovered: Unmanaged memory load: [3CD6B48]
			obj39 = 0;
			flag11 = !gun.blowback;
			goto IL_29a1;
		}
		// not recovered: Unmanaged memory load: [3CD6B98]
		obj26 = 0;
		// not recovered: Unmanaged memory load: [3CD6BA0]
		obj28 = 0;
		goto IL_28a7;
		IL_06ce:
		text2 = (string)num;
		goto IL_0851;
		IL_0851:
		GunHands._0024ZSYPRu[] hands = _1.hands;
		if (_1.hands == null)
		{
			goto IL_22ca;
		}
		object obj48 = hands.Length;
		object obj50;
		GunHands._0024ZSYPRu obj49;
		if (hands.Length >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD6550]
			obj49 = (GunHands._0024ZSYPRu)0;
			obj50 = 0;
			object obj51 = 0;
			while (true)
			{
				bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj51) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj48);
				object obj52 = !flag13;
				if (obj52 != null)
				{
					break;
				}
				object obj53 = (object)_1.hands + obj51;
				// not recovered: Unmanaged memory load: [v584 @ X8_v203+20]
				object obj54 = 0;
				// not recovered: Unmanaged memory load: [v584 @ X8_v203+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v366 @ X25_v17+8D]
					if ((nint)0 != 0)
					{
						bool flag14 = obj50 == null;
						object obj55 = !flag14;
						if (obj55 == null)
						{
							obj50 = 1;
						}
						bool flag15 = Radios._0024TuhcKq;
						bool flag16 = !flag15;
						object obj56 = !flag16;
						if (obj56 == null)
						{
							bool flag17 = Radios._0024RNniif;
							bool flag18 = !flag17;
							object obj57 = !flag18;
							if (obj57 != null)
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj58 = 0;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								object obj59 = obj58;
								// not recovered: Unmanaged memory load: [v1721 @ X8_v210+98]
								object obj60 = 0;
								// not recovered: Unmanaged memory load: [v1723 @ X8_v211+18]
								object obj61 = 0 * vector;
								// not recovered: Unmanaged memory load: [v584 @ X8_v203+20]
								object obj62 = (nint)0 + (nint)260;
								num2 = (double)obj62;
								// not recovered: Unmanaged memory load: [v1723 @ X8_v211+20]
								nint num6 = 0;
								// not recovered: Unmanaged memory load: [A1DB10]
								object obj63 = num6 * 0;
								// not recovered: Unmanaged memory load: [3CD6B50]
								object obj64 = 0;
								vector = (Vector3)(obj62 + obj61);
								text2 = (string)obj64;
								// not recovered: Unmanaged memory load: [v366 @ X25_v17+10C]
								obj35 = 0 + obj63;
								_0024qTuwsN(1, (string)obj64, vector);
								goto IL_0aca;
							}
						}
					}
					obj48 = hands.Length;
					obj51++;
					if ((nint)obj51 < hands.Length)
					{
						continue;
					}
					goto IL_0aca;
				}
				goto IL_22ca;
			}
			goto IL_22d8;
		}
		obj50 = 0;
		goto IL_0aca;
		IL_02db:
		bool flag19 = Traitors._0024RNniif;
		bool flag20 = !flag19;
		obj49 = (GunHands._0024ZSYPRu)66646016;
		if (!flag20)
		{
			// not recovered: Unmanaged memory load: [3CD6238]
			object obj65 = 0;
			object obj66 = obj65;
			// not recovered: Unmanaged memory load: [v1379 @ X8_v230+98]
			object obj67 = 0;
			if (obj67 == null)
			{
				goto IL_22ca;
			}
			Traitors.Role role = ((Traitors)obj67)._0024RDPaOs;
			object obj68 = role & (Traitors.Role)0xFF;
			bool flag21 = obj68 == null;
			obj49 = (GunHands._0024ZSYPRu)66646016;
			flag19 = (byte)role != 0;
			if (!flag21)
			{
				// not recovered: Unmanaged memory load: [3CD6C68]
				object obj69 = 0;
				object obj70 = obj69;
				// not recovered: Unmanaged memory load: [v1468 @ X8_v234+98]
				object obj71 = 0;
				flag19 = (UnityEngine.Object)obj71;
				bool flag22 = !flag19;
				obj49 = (GunHands._0024ZSYPRu)66646016;
				if (!flag22)
				{
					if ((object)_1 != null)
					{
						GunHands._0024ZSYPRu[] hands2 = _1.hands;
						if (_1.hands != null)
						{
							object obj72 = hands2.Length;
							bool flag23 = hands2.Length < 1;
							obj49 = (GunHands._0024ZSYPRu)66646016;
							if (flag23)
							{
								goto IL_058c;
							}
							object obj73 = 0;
							Vector3 vector7 = vector;
							object obj74 = obj36;
							object obj75 = obj35;
							double num7 = num2;
							nint num8 = num;
							while (true)
							{
								bool flag24 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj73) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj72);
								object obj76 = !flag24;
								if (obj76 != null)
								{
									break;
								}
								object obj77 = (object)_1.hands + obj73;
								// not recovered: Unmanaged memory load: [v579 @ X8_v238+20]
								obj49 = (GunHands._0024ZSYPRu)0;
								// not recovered: Unmanaged memory load: [v579 @ X8_v238+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v579 @ X8_v238+20]
									if (((GunHands._0024ZSYPRu)0)._0024ZMneaX)
									{
										object obj78 = obj69;
										// not recovered: Unmanaged memory load: [v1768 @ X8_v242+98]
										object obj79 = 0;
										if (obj79 == null)
										{
											goto IL_22ca;
										}
										// not recovered: Unmanaged memory load: [v407 @ X22_v13 (GunHands+$ZSYPRu)+10C]
										obj75 = 0;
										// not recovered: Unmanaged memory load: [v407 @ X22_v13 (GunHands+$ZSYPRu)+108]
										obj74 = 0;
										vector7 = obj49._0024qEJIHU;
										Vector3 _6 = obj49._0024qEJIHU;
										// not recovered: Unmanaged memory load: [A1D790]
										int num9 = ((TownGuns)obj79)._0024ahlndd(_6, 0f, out _3);
										int num10 = (int)(num9 & 0x80000000L);
										bool flag25 = num10 == 0;
										// not recovered: Unmanaged memory load: [A1D790]
										num7 = 0.0;
										num8 = unchecked((nint)null);
										flag19 = (byte)num9 != 0;
										if (flag25)
										{
											goto IL_154e;
										}
									}
									obj72 = hands2.Length;
									obj73++;
									bool flag26 = (nint)obj73 < hands2.Length;
									vector = vector7;
									obj36 = obj74;
									obj35 = obj75;
									num2 = num7;
									num = num8;
									if (flag26)
									{
										continue;
									}
									goto IL_058c;
								}
								goto IL_22ca;
							}
							goto IL_22d8;
						}
					}
					goto IL_22ca;
				}
			}
		}
		goto IL_058c;
		IL_204b:
		bool flag27;
		if (!flag27)
		{
			goto IL_207d;
		}
		// not recovered: Unmanaged memory load: [3CD6C50]
		object obj80 = 0;
		goto IL_2852;
		IL_0f38:
		GunHands._0024ZSYPRu[] hands3 = _1.hands;
		object obj83;
		object obj88;
		if (_1.hands != null)
		{
			// not recovered: Unmanaged memory load: [v368 @ X25_v15+10]
			object obj81 = (nint)1 - (nint)0;
			bool flag28 = (nint)obj81 < hands3.Length;
			object obj82 = !flag28;
			if (obj82 != null)
			{
				goto IL_22d8;
			}
			// not recovered: Unmanaged memory load: [3CD6C40]
			obj27 = 0;
			// not recovered: Unmanaged memory load: [3CD4870]
			obj83 = 0;
			object obj84 = (object)_1.hands + obj81;
			// not recovered: Unmanaged memory load: [3CD6BE0]
			obj47 = 0;
			// not recovered: Unmanaged memory load: [v368 @ X25_v15+10]
			if ((nint)0 != 1)
			{
				// not recovered: Unmanaged memory load: [3CD6C20]
				obj27 = 0;
			}
			object obj85 = obj83;
			// not recovered: Unmanaged memory load: [v1789 @ X9_v21+20]
			object obj86 = 0;
			// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
			gun = (Gun)0;
			// not recovered: Unmanaged memory load: [v368 @ X25_v15+10]
			if ((nint)0 != 1)
			{
				// not recovered: Unmanaged memory load: [3CD6BF8]
				obj47 = 0;
			}
			// not recovered: Unmanaged memory load: [v155 @ X13_v7+98]
			object obj87 = 0;
			// not recovered: Unmanaged memory load: [v394 @ X24_v14+v406 @ X22_v18 (GunHands+$ZSYPRu)*8]
			obj88 = (nint)0 + (nint)260;
			if ((bool)_1.belt)
			{
				if ((object)_1.belt != null)
				{
					Vector3 position3 = _1.belt.position;
					goto IL_10a2;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v1789 @ X9_v21+20]
				if ((nint)0 != 0)
				{
					goto IL_10a2;
				}
			}
		}
		goto IL_22ca;
		IL_21fb:
		// not recovered: Unmanaged memory load: [3CD6B28]
		obj38 = 0;
		goto IL_2a06;
		IL_2884:
		object obj89;
		_4 = (string)obj89;
		Vector3 vector8;
		vector4 = vector8;
		int _7 = 1;
		goto IL_283b;
		IL_10a2:
		// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
		Vector3 vector9;
		float num15;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v464 @ X9_v22+18]
			object obj91 = default;
			object obj90 = 0 * obj91;
			vector4 = (Vector3)(obj88 + obj90);
			bool flag29 = gun.magwell;
			bool flag30 = !flag29;
			vector6 = vector4;
			if (!flag30)
			{
				if ((object)gun.magwell == null)
				{
					goto IL_22ca;
				}
				Vector3 position4 = gun.magwell.position;
				object obj92 = obj83;
				// not recovered: Unmanaged memory load: [v1984 @ X8_v191+98]
				object obj93 = 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [v1972 @ X8_v192+18]
				vector9 = 0 * vector9;
				vector6 = vector4 + vector9;
			}
			bool flag31 = gun.rack;
			bool flag32 = !flag31;
			vector5 = vector4;
			if (!flag32)
			{
				if ((object)gun.rack == null)
				{
					goto IL_22ca;
				}
				Vector3 position5 = gun.rack.position;
				object obj94 = obj83;
				// not recovered: Unmanaged memory load: [v2011 @ X8_v189+98]
				object obj95 = 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [v2000 @ X8_v190+18]
				vector9 = 0 * vector9;
				vector5 = vector4 + vector9;
			}
			// not recovered: Unmanaged memory load: [v1789 @ X9_v21+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v375 @ X26_v13+68]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [v375 @ X26_v13+68]
					bool flag33 = ((Gun)num11)._0024hcPpOT((GunMag)0);
					text2 = null;
					flag27 = flag33;
				}
				else
				{
					flag27 = false;
				}
				if (~(gun.drone ? 1u : 0u) == 0)
				{
					if (Drones._0024rBVOZE)
					{
						// not recovered: Unmanaged memory load: [3CD6B30]
						object obj96 = 0;
						_4 = (string)obj96;
					}
					else
					{
						string text4 = Drones._0024RNniif;
						_4 = text4;
					}
					goto IL_27cf;
				}
				bool flag34 = (byte)(~(gun.rocket ? 1u : 0u)) != 0;
				vector = vector5;
				if (!flag34)
				{
					// not recovered: Unmanaged memory load: [3CD52E8]
					object obj97 = 0;
					object obj98 = obj97;
					// not recovered: Unmanaged memory load: [v2097 @ X0_v130+98]
					object obj99 = 0;
					if ((nint)obj99 <= 0)
					{
						// not recovered: Unmanaged memory load: [3CD6BD0]
						object obj100 = 0;
						_4 = (string)obj100;
						goto IL_27cf;
					}
					bool flag35 = TrainingGrounds._0024TuhcKq;
					bool flag36 = !flag35;
					object obj101 = !flag36;
					vector = vector5;
					if (obj101 == null)
					{
						float time = Time.time;
						vector = (Vector3)(time - gun._0024HVLGBM);
						if (vector < (object)5.0)
						{
							object obj102 = obj97;
							// not recovered: Unmanaged memory load: [v2219 @ X8_v179+98]
							int num12 = 0;
							if (((int*)num12)->m_value == 1)
							{
								// not recovered: Unmanaged memory load: [3CD6B58]
								object obj103 = 0;
								text2 = (string)obj103;
							}
							else
							{
								string text5 = ((int*)num12)->ToString();
								// not recovered: Unmanaged memory load: [3CD6BF0]
								object obj104 = 0;
								string text6 = text5 + (string)obj104;
								text2 = text6;
							}
							_0024qTuwsN(0, text2, vector4);
							vector = vector4;
						}
					}
				}
				if (~(gun.twoHanded ? 1u : 0u) == 0 && (int)(gun._0024geXtMp & 0x80000000L) != 0)
				{
					// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
					if (((Gun)0)._0024wMcxoM)
					{
						string text7;
						if ((bool)gun.foregrip)
						{
							if ((object)gun.foregrip == null)
							{
								goto IL_22ca;
							}
							// not recovered: Unmanaged memory load: [3CD6C28]
							object obj105 = 0;
							text7 = (string)obj105;
							Vector3 position6 = gun.foregrip.position;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6C28]
							object obj106 = 0;
							// not recovered: Unmanaged memory load: [v368 @ X25_v15+104]
							vector = (Vector3)0;
							text7 = (string)obj106;
						}
						object obj107 = obj83;
						// not recovered: Unmanaged memory load: [v1948 @ X9_v78+98]
						object obj108 = 0;
						float num13 = lift;
						// not recovered: Unmanaged memory load: [A1D99C]
						float num14 = num13 + 0f;
						// not recovered: Unmanaged memory load: [v1953 @ X8_v169+18]
						num15 = 0f * num14;
						_4 = text7;
						_7 = 1;
						goto IL_29f4;
					}
				}
				// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
				if (((Gun)0)._0024wMcxoM)
				{
					bool flag37 = (byte)(~(gun.rocket ? 1u : 0u)) != 0;
					object obj109 = !flag37;
					if (obj109 == null)
					{
						float time2 = Time.time;
						float num16 = time2 - gun._0024HVLGBM;
						if ((double)num16 < 2.5)
						{
							// not recovered: Unmanaged memory load: [3CD6BA8]
							object _8 = 0;
							_0024qTuwsN(0, (string)_8, vector4);
						}
					}
					if (!flag27 || gun.feed != GunFeed.Tube)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD6BB0]
					obj80 = 0;
					goto IL_2852;
				}
				if (gun.feed > GunFeed.Tube)
				{
					if (gun.feed != GunFeed.Cylinder)
					{
						if (gun.feed == GunFeed.Internal)
						{
							float num17 = gun._0024Ywsolz;
							// not recovered: Unmanaged memory load: [A1D960]
							if (!(num17 > 0f))
							{
								goto IL_21fb;
							}
							bool flag38 = gun.rounds == 0;
							object obj110 = !flag38;
							if (obj110 != null || gun.chamber == 1)
							{
								// not recovered: Unmanaged memory load: [3CD6B60]
								obj38 = 0;
								goto IL_2a06;
							}
							if (!flag27)
							{
								goto IL_207d;
							}
							// not recovered: Unmanaged memory load: [3CD6C18]
							obj80 = 0;
							goto IL_2852;
						}
						if (gun.feed != GunFeed.Break)
						{
							return;
						}
						if (~(gun.cylinderOpen ? 1u : 0u) == 0)
						{
							if (gun.rounds < gun.capacity)
							{
								if (!flag27)
								{
									goto IL_207d;
								}
								// not recovered: Unmanaged memory load: [3CD6BB8]
								obj80 = 0;
								goto IL_2852;
							}
							// not recovered: Unmanaged memory load: [3CD6B98]
							obj26 = 0;
							// not recovered: Unmanaged memory load: [3CD6B90]
							obj28 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6B98]
							obj26 = 0;
							// not recovered: Unmanaged memory load: [3CD6B80]
							obj28 = 0;
						}
					}
					else
					{
						if (~(gun.cylinderOpen ? 1u : 0u) == 0)
						{
							if (!flag27)
							{
								goto IL_207d;
							}
							// not recovered: Unmanaged memory load: [3CD6B38]
							obj80 = 0;
							goto IL_2852;
						}
						// not recovered: Unmanaged memory load: [3CD6B98]
						obj26 = 0;
						// not recovered: Unmanaged memory load: [3CD6C58]
						obj28 = 0;
					}
				}
				else
				{
					if (gun.feed != GunFeed.Magazine)
					{
						if (gun.feed != GunFeed.Tube)
						{
							return;
						}
						if (gun.action == GunAction.Pump)
						{
							float num18 = gun._0024Ywsolz;
							// not recovered: Unmanaged memory load: [A1D960]
							if (num18 > 0f)
							{
								// not recovered: Unmanaged memory load: [3CD6C10]
								obj38 = 0;
								goto IL_2a06;
							}
						}
						if (gun.chamber != 2)
						{
							bool flag39 = gun.chamber == 0;
							object obj111 = !flag39;
							if (obj111 != null || gun.rounds < 1)
							{
								if (!flag27)
								{
									goto IL_207d;
								}
								// not recovered: Unmanaged memory load: [3CD6BB0]
								obj80 = 0;
								goto IL_2852;
							}
						}
						object obj112 = gun.action - 2;
						flag11 = obj112 == null;
						// not recovered: Unmanaged memory load: [3CD6C00]
						obj40 = 0;
						// not recovered: Unmanaged memory load: [3CD6BD8]
						obj39 = 0;
						goto IL_29a1;
					}
					if (~(gun.belted ? 1u : 0u) != 0)
					{
						if (gun.action != GunAction.Bolt)
						{
							goto IL_1da5;
						}
						if (gun.chamber != 2)
						{
							float num19 = gun._0024Ywsolz;
							// not recovered: Unmanaged memory load: [A1DAC0]
							if (!(num19 > 0f))
							{
								goto IL_1da5;
							}
						}
						float num20 = gun._0024Ywsolz;
						// not recovered: Unmanaged memory load: [A1D960]
						if (!(num20 > 0f))
						{
							goto IL_21fb;
						}
						if (~(gun.hasMag ? 1u : 0u) != 0)
						{
							goto IL_204b;
						}
						int rounds = gun.rounds;
						if (gun.chamber != 1 && gun.rounds <= 0)
						{
							// not recovered: Unmanaged memory load: [3CD6B98]
							object obj113 = 0;
							// not recovered: Unmanaged memory load: [3CD6BA0]
							object obj114 = 0;
							string text8 = (string)obj113 + (string)obj27 + (string)obj114;
							rounds = gun.rounds;
							_4 = text8;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6B60]
							object obj115 = 0;
							_4 = (string)obj115;
						}
						bool flag40 = rounds < 0;
						bool flag41 = rounds == 0;
						int num21 = rounds ^ rounds;
						int num22 = rounds & num21;
						bool flag42 = num22 < 0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
						// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
						// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
						bool flag43 = flag40 == flag42;
						object obj116 = !flag41;
						object obj117 = flag43 & obj116;
						object obj118 = ~obj117;
						if (obj118 == null)
						{
						}
						vector4 = vector5;
						goto IL_2a13;
					}
					bool flag44 = gun.coverGrip;
					bool flag45 = !flag44;
					vector8 = vector4;
					if (!flag45)
					{
						if ((object)gun.coverGrip == null)
						{
							goto IL_22ca;
						}
						Vector3 position7 = gun.coverGrip.position;
						object obj119 = obj83;
						// not recovered: Unmanaged memory load: [v2824 @ X8_v131+98]
						object obj120 = 0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						// not recovered: Unmanaged memory load: [v2693 @ X8_v132+18]
						vector9 = 0 * vector9;
						vector8 = vector4 + vector9;
					}
					if (~(gun.hasMag ? 1u : 0u) != 0)
					{
						if (!flag27)
						{
							goto IL_207d;
						}
						// not recovered: Unmanaged memory load: [3CD6C48]
						obj80 = 0;
						goto IL_2852;
					}
					if (gun.rounds != 0)
					{
						if (~(gun._0024CqJcLL ? 1u : 0u) != 0)
						{
							// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
							if (!((Gun)0)._0024TSMwcu)
							{
								// not recovered: Unmanaged memory load: [3CD6B78]
								obj89 = 0;
								goto IL_2884;
							}
							bool flag46 = (byte)(~(gun._0024CqJcLL ? 1u : 0u)) != 0;
							object obj121 = !flag46;
							if (obj121 == null)
							{
								string text9;
								Vector3 vector11;
								if ((bool)gun.tray)
								{
									if ((object)gun.tray == null)
									{
										goto IL_22ca;
									}
									// not recovered: Unmanaged memory load: [3CD6B68]
									object obj122 = 0;
									text9 = (string)obj122;
									Vector3 position8 = gun.tray.position;
									object obj123 = obj83;
									// not recovered: Unmanaged memory load: [v2956 @ X8_v123+98]
									object obj124 = 0;
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									// not recovered: Unmanaged memory load: [v2955 @ X8_v124+18]
									object obj125 = 0 * vector9;
									Vector3 vector10 = vector8 + obj125;
									vector11 = vector10;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD6B68]
									object obj126 = 0;
									text9 = (string)obj126;
									vector11 = vector6;
								}
								vector6 = vector11;
								_4 = text9;
								_7 = 1;
								goto IL_2a21;
							}
						}
						float num23 = gun._0024idRlWa;
						// not recovered: Unmanaged memory load: [A1DDC8]
						if (num23 > 0f)
						{
							// not recovered: Unmanaged memory load: [3CD6C30]
							obj89 = 0;
							goto IL_2884;
						}
						// not recovered: Unmanaged memory load: [3CD6BD8]
						obj38 = 0;
						goto IL_2a06;
					}
					// not recovered: Unmanaged memory load: [3CD6B98]
					obj26 = 0;
					// not recovered: Unmanaged memory load: [3CD6C60]
					obj28 = 0;
				}
				goto IL_28a7;
			}
		}
		goto IL_22ca;
		IL_29f4:
		vector4 = vector + num15;
		goto IL_283b;
		IL_22ca:
		NullReferenceException ex = new NullReferenceException();
		goto IL_22d8;
		IL_22d8:
		throw new IndexOutOfRangeException();
		IL_0cae:
		GunHands._0024ZSYPRu[] hands4 = _1.hands;
		if (_1.hands == null)
		{
			goto IL_22ca;
		}
		object obj127 = hands4.Length;
		if (hands4.Length < 1)
		{
			return;
		}
		_5 = (Vector3)0;
		object obj128 = 0;
		while (true)
		{
			bool flag47 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj128) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj127);
			object obj129 = !flag47;
			if (obj129 != null)
			{
				break;
			}
			object obj130 = (object)_1.hands + obj128;
			// not recovered: Unmanaged memory load: [v588 @ X8_v35+20]
			obj44 = (GunHands._0024ZSYPRu)0;
			// not recovered: Unmanaged memory load: [v588 @ X8_v35+20]
			object obj135;
			float num24;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v588 @ X8_v35+20]
				if (!((GunHands._0024ZSYPRu)0)._0024ZMneaX)
				{
					goto IL_0efd;
				}
				vector = obj44._0024qEJIHU;
				Vector3 _9 = obj44._0024qEJIHU;
				// not recovered: Unmanaged memory load: [A1DF18]
				Gun gun2 = _1._0024ffiXtA(_9, 0f);
				bool flag48 = gun2;
				bool flag49 = !flag48;
				object obj131 = !flag49;
				if (obj131 == null)
				{
					bool flag50 = obj50 == null;
					object obj132 = !flag50;
					if (obj132 == null)
					{
						obj50 = 1;
					}
					if (Radios._0024RNniif)
					{
						bool flag51 = Radios._0024wgYzKh(obj44._0024qEJIHU, out _5);
						bool flag52 = !flag51;
						object obj133 = !flag52;
						if (obj133 != null)
						{
							goto IL_14e5;
						}
					}
					vector = obj44._0024qEJIHU;
					// not recovered: Unmanaged memory load: [v611 @ X21_v20 (GunHands+$ZSYPRu)+108]
					obj36 = 0;
					// not recovered: Unmanaged memory load: [v611 @ X21_v20 (GunHands+$ZSYPRu)+10C]
					obj35 = 0;
					Vector3 _10 = obj44._0024qEJIHU;
					// not recovered: Unmanaged memory load: [A1DF18]
					VestPickup vestPickup = Helmets._0024CUzvlJ(_10, 0f);
					bool flag53 = vestPickup;
					bool flag54 = !flag53;
					object obj134 = !flag54;
					if (obj134 == null)
					{
						goto IL_0efd;
					}
					if ((object)vestPickup != null)
					{
						Transform transform2 = vestPickup.transform;
						if ((object)transform2 != null)
						{
							Vector3 position9 = transform2.position;
							// not recovered: Unmanaged memory load: [3CD4870]
							obj135 = 0;
							// not recovered: Unmanaged memory load: [A1DE08]
							num24 = 0f;
							goto IL_277a;
						}
					}
				}
				else if ((object)gun2 != null)
				{
					Transform transform3 = gun2.transform;
					if ((object)transform3 != null)
					{
						Vector3 position10 = transform3.position;
						// not recovered: Unmanaged memory load: [3CD4870]
						obj135 = 0;
						num24 = lift;
						goto IL_277a;
					}
				}
			}
			goto IL_22ca;
			IL_0efd:
			obj127 = hands4.Length;
			obj128++;
			if ((nint)obj128 >= hands4.Length)
			{
				return;
			}
			continue;
			IL_277a:
			object obj136 = obj135;
			// not recovered: Unmanaged memory load: [v1920 @ X8_v39+98]
			object obj137 = 0;
			// not recovered: Unmanaged memory load: [3CD6C38]
			object obj138 = 0;
			// not recovered: Unmanaged memory load: [v1921 @ X8_v40+18]
			num15 = 0f * num24;
			_4 = (string)obj138;
			_7 = 0;
			goto IL_29f4;
		}
		goto IL_22d8;
		IL_23c9:
		vector4 = vector3 + obj24;
		_4 = (string)obj25;
		_7 = 0;
		goto IL_283b;
		IL_27cf:
		_7 = 0;
		goto IL_283b;
		IL_207d:
		// not recovered: Unmanaged memory load: [3CD6BC8]
		object _11 = 0;
		_0024KwOvsV((string)_11);
		return;
		IL_154e:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj139 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj140 = obj139;
		// not recovered: Unmanaged memory load: [v1809 @ X8_v246+98]
		object obj141 = 0;
		// not recovered: Unmanaged memory load: [v1811 @ X8_v247+18]
		obj24 = 0 * obj49._0024qEJIHU;
		// not recovered: Unmanaged memory load: [3CD6C38]
		obj25 = 0;
		vector3 = _3;
		goto IL_23c9;
		IL_2852:
		_4 = (string)obj80;
		_7 = 1;
		goto IL_2a21;
		IL_058c:
		if ((object)_1 != null)
		{
			GunHands._0024ZSYPRu[] hands5 = _1.hands;
			if (_1.hands != null)
			{
				object obj142 = hands5.Length;
				bool flag55 = hands5.Length < 1;
				text2 = (string)num;
				if (flag55)
				{
					goto IL_0851;
				}
				object obj143 = _1.hands + 32;
				obj49 = null;
				while (true)
				{
					bool flag56 = System.Runtime.CompilerServices.Unsafe.As<GunHands._0024ZSYPRu, UIntPtr>(ref obj49) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj142);
					object obj144 = !flag56;
					if (obj144 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v380 @ X23_v26+v407 @ X22_v13 (GunHands+$ZSYPRu)*8]
					object obj145 = 0;
					// not recovered: Unmanaged memory load: [v380 @ X23_v26+v407 @ X22_v13 (GunHands+$ZSYPRu)*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v390 @ X24_v21+70]
						bool flag57 = (UnityEngine.Object)0;
						bool flag58 = !flag57;
						object obj146 = !flag58;
						if (obj146 == null)
						{
							obj142 = hands5.Length;
							obj49 = (GunHands._0024ZSYPRu)(obj49 + 1);
							if ((nint)obj49 < hands5.Length)
							{
								continue;
							}
							goto IL_06ce;
						}
						goto IL_06db;
					}
					goto IL_22ca;
				}
				goto IL_22d8;
			}
		}
		goto IL_22ca;
		IL_2319:
		vector4 = vector2 + obj9;
		_4 = (string)obj10;
		goto IL_2a13;
		IL_2a13:
		_7 = 1;
		goto IL_283b;
		IL_283b:
		_0024qTuwsN(_7, _4, vector4);
		return;
		IL_0aca:
		bool flag59 = Blades._0024TJWXmT(out var _12);
		bool flag60 = !flag59;
		vector9 = (Vector3)num2;
		if (!flag60)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj147 = 0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj148 = obj147;
			// not recovered: Unmanaged memory load: [v1617 @ X8_v198+98]
			object obj149 = 0;
			// not recovered: Unmanaged memory load: [v1619 @ X8_v199+18]
			object obj150 = 0 * vector;
			// not recovered: Unmanaged memory load: [3CD6C08]
			object obj151 = 0;
			vector = _12 + obj150;
			text2 = (string)obj151;
			_0024qTuwsN(1, (string)obj151, vector);
			vector9 = _12;
		}
		GunHands._0024ZSYPRu[] hands6 = _1.hands;
		if (_1.hands == null)
		{
			goto IL_22ca;
		}
		object obj152 = hands6.Length;
		if (hands6.Length < 1)
		{
			goto IL_0cae;
		}
		object obj153 = _1.hands + 32;
		GunHands._0024ZSYPRu obj154 = null;
		while (true)
		{
			bool flag61 = System.Runtime.CompilerServices.Unsafe.As<GunHands._0024ZSYPRu, UIntPtr>(ref obj154) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj152);
			object obj155 = !flag61;
			if (obj155 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v394 @ X24_v14+v406 @ X22_v18 (GunHands+$ZSYPRu)*8]
			object obj156 = 0;
			// not recovered: Unmanaged memory load: [v394 @ X24_v14+v406 @ X22_v18 (GunHands+$ZSYPRu)*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v368 @ X25_v15+38]
				bool flag62 = (UnityEngine.Object)0;
				bool flag63 = !flag62;
				object obj157 = !flag63;
				if (obj157 == null)
				{
					obj152 = hands6.Length;
					obj49 = (GunHands._0024ZSYPRu)(obj154 + 1);
					bool flag64 = (nint)obj49 < hands6.Length;
					obj154 = obj49;
					if (flag64)
					{
						continue;
					}
					goto IL_0cae;
				}
				goto IL_0f38;
			}
			goto IL_22ca;
		}
		goto IL_22d8;
	}

	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0x19DF320", Offset = "0x19DB320", Length = "0x14")]
	private void _0024StjAth(bool _1, string _2, Vector3 _3, string _4, Vector3 _5)
	{
		if (_1)
		{
			_0024qTuwsN(1, _2, _3);
		}
		else
		{
			_0024KwOvsV(_4);
		}
	}

	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0x19DF334", Offset = "0x19DB334", Length = "0x80")]
	public GunHints()
	{
		// not recovered: Unmanaged memory load: [3CD6C80]
		object obj = 0;
		// not recovered: Unmanaged memory load: [A20DF0]
		lift = 0f;
		_ = 69777280205L;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 56;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000E60")]
	[Address(RVA = "0x19DF3B4", Offset = "0x19DB3B4", Length = "0x4C")]
	static GunHints()
	{
		// not recovered: Unmanaged memory load: [3CD4B58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 4294967295L;
	}
}
