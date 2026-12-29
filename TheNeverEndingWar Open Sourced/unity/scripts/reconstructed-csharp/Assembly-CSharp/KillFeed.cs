using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001BB")]
public class KillFeed : MonoBehaviour
{
	[Token(Token = "0x20001BC")]
	private class _0024DGjJDP
	{
		[Token(Token = "0x40012FE")]
		[FieldOffset(Offset = "0x10")]
		public string _0024caFmCh;

		[Token(Token = "0x40012FF")]
		[FieldOffset(Offset = "0x18")]
		public float _0024eLFBOr;

		[Token(Token = "0x6000ED8")]
		[Address(RVA = "0x19E80BC", Offset = "0x19E40BC", Length = "0x8")]
		public _0024DGjJDP()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40012EC")]
	private static KillFeed _0024XPYpIN;

	[Token(Token = "0x40012ED")]
	[FieldOffset(Offset = "0x20")]
	public Material textMaterial;

	[Token(Token = "0x40012EE")]
	[FieldOffset(Offset = "0x28")]
	public Material plateMaterial;

	[Token(Token = "0x40012EF")]
	[FieldOffset(Offset = "0x30")]
	public Vector3 spot;

	[Token(Token = "0x40012F0")]
	[FieldOffset(Offset = "0x3C")]
	public float fontSize;

	[Token(Token = "0x40012F1")]
	[FieldOffset(Offset = "0x40")]
	public float showFor;

	[Token(Token = "0x40012F2")]
	[FieldOffset(Offset = "0x44")]
	public float fadeFor;

	[Token(Token = "0x40012F3")]
	[FieldOffset(Offset = "0x48")]
	public int lines;

	[Token(Token = "0x40012F4")]
	private static readonly int _0024WCiCQw;

	[Token(Token = "0x40012F5")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<_0024DGjJDP> _0024QQNEiu;

	[Token(Token = "0x40012F6")]
	[FieldOffset(Offset = "0x58")]
	private readonly StringBuilder _0024GvpqkQ;

	[Token(Token = "0x40012F7")]
	[FieldOffset(Offset = "0x60")]
	private Transform _0024hJxSCa;

	[Token(Token = "0x40012F8")]
	[FieldOffset(Offset = "0x68")]
	private Transform _0024lyyoAs;

	[Token(Token = "0x40012F9")]
	[FieldOffset(Offset = "0x70")]
	private Renderer _0024icFVTG;

	[Token(Token = "0x40012FA")]
	[FieldOffset(Offset = "0x78")]
	private TextMeshPro _0024RVmtil;

	[Token(Token = "0x40012FB")]
	[FieldOffset(Offset = "0x80")]
	private MaterialPropertyBlock _0024ydAUkE;

	[Token(Token = "0x40012FC")]
	[FieldOffset(Offset = "0x88")]
	private Color _0024jhWPQB;

	[Token(Token = "0x40012FD")]
	[FieldOffset(Offset = "0x98")]
	private int _0024kKPOdi;

	[Token(Token = "0x170001EF")]
	public static KillFeed _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x19E788C", Offset = "0x19E388C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6EC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (KillFeed)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0x19E78E4", Offset = "0x19E38E4", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6EC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0x19E794C", Offset = "0x19E394C", Length = "0xD0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6EC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 128;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000ED2")]
	[Address(RVA = "0x19E7A1C", Offset = "0x19E3A1C", Length = "0x208")]
	public void _0024dkGRVP(string _1, bool _2, int _3)
	{
		bool flag = _0024hJxSCa;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && !_0024BaXUJC())
		{
			return;
		}
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024QQNEiu;
		_0024kKPOdi = _3;
		if (_0024QQNEiu != null)
		{
			bool flag3 = list._size < lines;
			bool flag4 = _2;
			if (!flag3)
			{
				((List<System.__Canon>)(object)_0024QQNEiu).RemoveAt(0);
				flag4 = false;
			}
			string text;
			if (string.IsNullOrEmpty(_1))
			{
				// not recovered: Unmanaged memory load: [3CD6EE0]
				object obj2 = 0;
				text = (string)obj2;
			}
			else
			{
				if (_1 == null)
				{
					goto IL_0302;
				}
				string text2 = _1.ToUpperInvariant();
				text = text2;
			}
			// not recovered: Unmanaged memory load: [3CD6ED0]
			object obj3 = 0;
			List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024QQNEiu;
			object obj4 = new object();
			if (_2)
			{
				// not recovered: Unmanaged memory load: [3CD6ED8]
				object obj5 = 0;
				string text3 = text + (string)obj5;
				flag4 = false;
				text = text3;
			}
			if (obj4 != null)
			{
				object obj6 = obj4 + 16;
				obj6 = text;
				// not recovered: Method not found @1833880
				_ = showFor;
				if (_0024QQNEiu != null)
				{
					System.__Canon[] items = list2._items;
					int version = list2._version + 1;
					list2._version = version;
					if (list2._items != null)
					{
						bool flag5 = list2._size < items.Length;
						object obj7 = !flag5;
						if (obj7 == null)
						{
							int size = list2._size + 1;
							list2._size = size;
							bool flag6 = list2._size < items.Length;
							object obj8 = !flag6;
							if (obj8 != null)
							{
								goto IL_0310;
							}
							object obj9 = list2._items + list2._size;
							object obj10 = obj9 + 32;
							obj10 = obj4;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)_0024QQNEiu).AddWithResize((System.__Canon)obj4);
						}
						_0024bySkzQ();
						return;
					}
				}
			}
		}
		goto IL_0302;
		IL_0302:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0310;
		IL_0310:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0x19E80C4", Offset = "0x19E40C4", Length = "0x310")]
	private unsafe void _0024bySkzQ()
	{
		bool flag = _0024GvpqkQ == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		object obj4 = default;
		object obj5 = default;
		object obj6 = default;
		Vector3 vector2 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			_0024GvpqkQ.Length = 0;
			bool flag2 = _0024QQNEiu == null;
			obj = obj2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			object obj3 = 0;
			num = 0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD6F00]
				obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD6F08]
				obj5 = 0;
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024QQNEiu).GetEnumerator();
				obj3 = 0;
				Vector3 vector = default;
				while (enumerator.MoveNext())
				{
					bool flag3 = obj2 == null;
					string text = null;
					if (!flag3)
					{
						bool flag4 = _0024GvpqkQ == null;
						num = 0;
						if (flag4)
						{
							goto IL_0523;
						}
						// not recovered: Unmanaged memory load: [v131 @ stack_-78+10]
						text = (string)0;
						StringBuilder stringBuilder = _0024GvpqkQ;
						// not recovered: Unmanaged memory load: [v131 @ stack_-78+10]
						StringBuilder stringBuilder2 = stringBuilder.Append((string)0);
						if (stringBuilder2 != null)
						{
							StringBuilder stringBuilder3 = stringBuilder2.Append('\n');
							obj3 = 0;
							continue;
						}
						NullReferenceException ex = new NullReferenceException();
						obj3 = 0;
					}
					NullReferenceException ex2 = new NullReferenceException();
					num = (int)text;
					goto IL_0523;
					IL_0523:
					NullReferenceException ex3 = new NullReferenceException();
					obj = 0;
					enumerator = (List<System.__Canon>.Enumerator)vector;
					obj6 = 0;
					vector2 = vector;
					ex4 = (NullReferenceException)(&enumerator);
					goto IL_055c;
				}
				// not recovered: Method not found @277284C
				obj = 0;
				enumerator = (List<System.__Canon>.Enumerator)vector;
				obj6 = 0;
				vector2 = vector;
				ex4 = (NullReferenceException)(&enumerator);
				num = 0;
				ex5 = (NullReferenceException)(&enumerator);
				goto IL_0192;
			}
		}
		goto IL_055c;
		IL_0192:
		bool flag5 = obj == null;
		object obj7 = !flag5;
		if (obj7 == null)
		{
			if (_0024GvpqkQ != null)
			{
				StringBuilder stringBuilder4 = _0024GvpqkQ.Append((string)obj4);
				bool flag6 = stringBuilder4 == null;
				object obj3 = 0;
				num = (int)obj4;
				if (!flag6)
				{
					num = _0024kKPOdi;
					StringBuilder stringBuilder5 = stringBuilder4.Append(_0024kKPOdi);
					bool flag7 = stringBuilder5 == null;
					obj3 = 0;
					if (!flag7)
					{
						object obj8;
						if (_0024kKPOdi == 1)
						{
							// not recovered: Unmanaged memory load: [3CD6EF8]
							obj8 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6EF0]
							obj8 = 0;
						}
						StringBuilder stringBuilder6 = stringBuilder5.Append((string)obj8);
						bool flag8 = stringBuilder6 == null;
						obj3 = 0;
						num = (int)obj8;
						if (!flag8)
						{
							StringBuilder stringBuilder7 = stringBuilder6.Append((string)obj5);
							bool flag9 = (object)_0024RVmtil == null;
							obj3 = 0;
							num = (int)obj5;
							if (!flag9)
							{
								_0024RVmtil.SetText(_0024GvpqkQ);
								bool flag10 = (object)_0024RVmtil == null;
								obj3 = 0;
								num = (int)_0024GvpqkQ;
								if (!flag10)
								{
									Vector2 preferredValues = _0024RVmtil.GetPreferredValues();
									bool flag11 = (object)_0024lyyoAs == null;
									obj3 = 0;
									num = 0;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [A1DF98]
										object obj9 = 0;
										double num3 = default;
										double num2 = num3;
										// not recovered: Unmanaged memory load: [A1DF98]
										double num4 = num2 + 0.0;
										Vector3 vector3 = vector2;
										// not recovered: Unmanaged memory load: [A1DCAC]
										vector2 = vector3 + 0;
										_0024lyyoAs.localScale = vector2;
										bool flag12 = (object)_0024lyyoAs == null;
										num3 = num4;
										double num5 = 1.0;
										obj3 = 0;
										num = 0;
										if (!flag12)
										{
											// not recovered: Unmanaged memory load: [3CD4870]
											object obj10 = 0;
											double num6 = num4 * 0.5;
											object obj11 = obj10;
											// not recovered: Unmanaged memory load: [v441 @ X8_v16+98]
											object obj12 = 0;
											double num7 = num6;
											// not recovered: Unmanaged memory load: [A1DA1C]
											double num8 = num7 + 0.0;
											// not recovered: Unmanaged memory load: [v220 @ X8_v17+24]
											obj9 = 0;
											if (num8 < 0.0)
											{
												num8 = 0.0;
											}
											double num9 = num8;
											// not recovered: Unmanaged memory load: [v220 @ X8_v17+2C]
											num4 = num9 * 0.0;
											double num10 = num8;
											// not recovered: Unmanaged memory load: [v220 @ X8_v17+28]
											double num11 = num10 * 0.0;
											double num12 = num8 * (double)obj9;
											_0024lyyoAs.localPosition = (Vector3)num12;
											bool flag13 = (object)_0024RVmtil == null;
											num3 = num11;
											num5 = num4;
											vector2 = (Vector3)num12;
											obj3 = 0;
											num = 0;
											if (!flag13)
											{
												Transform transform = _0024RVmtil.transform;
												bool flag14 = (object)transform == null;
												num3 = num11;
												num5 = num4;
												vector2 = (Vector3)num12;
												obj3 = 0;
												num = 0;
												if (!flag14)
												{
													transform.localPosition = (Vector3)num12;
													return;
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
			goto IL_055c;
		}
		goto IL_056a;
		IL_07ae:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_055c:
		ex5 = new NullReferenceException();
		goto IL_056a;
		IL_056a:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex6;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj13 = obj6;
		}
		else
		{
			bool flag15 = num != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag15)
			{
				goto IL_07ae;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj6 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag16 = obj13 == null;
		num = 0;
		ex5 = ex4;
		if (flag16)
		{
			goto IL_0192;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		num = 0;
		ex6 = ex8;
		goto IL_07ae;
	}

	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0x19E7C24", Offset = "0x19E3C24", Length = "0x498")]
	private bool _0024BaXUJC()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		Camera main = Camera.main;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)main && (bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			object obj6 = default;
			GameObject gameObject = new GameObject((string)obj6);
			// not recovered: Unmanaged memory load: [3CD6EE8]
			obj6 = 0;
			if ((object)gameObject != null)
			{
				Transform transform = gameObject.transform;
				object obj7 = this + 96;
				obj7 = transform;
				// not recovered: Method not found @1833880
				if ((object)main != null)
				{
					Transform parent = main.transform;
					if (obj7 != null)
					{
						((Transform)obj7).SetParent(parent, false);
						if (obj7 != null)
						{
							((Transform)obj7).localPosition = spot;
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj8 = 0;
							object obj9 = obj8;
							// not recovered: Unmanaged memory load: [v333 @ X8_v14+98]
							object obj10 = 0;
							Vector3 forward = default;
							Vector3 upwards = default;
							Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
							if ((object)_0024hJxSCa != null)
							{
								Transform transform2 = _0024hJxSCa;
								// not recovered: Unmanaged memory load: [v314 @ X8_v15+18]
								transform2.localRotation = (Quaternion)0;
								GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
								if ((object)gameObject2 != null)
								{
									// not recovered: Unmanaged memory load: [3CD48E0]
									object obj11 = 0;
									// not recovered: Method not found @1E8AD04
									UnityEngine.Object obj12 = default;
									UnityEngine.Object.Destroy(obj12);
									Transform transform3 = gameObject2.transform;
									object obj13 = this + 104;
									obj13 = transform3;
									// not recovered: Method not found @1833880
									if (obj13 != null)
									{
										((Transform)obj13).SetParent(_0024hJxSCa, false);
										// not recovered: Unmanaged memory load: [3CD48E8]
										object obj14 = 0;
										// not recovered: Method not found @1E8AD04
										object obj15 = this + 112;
										object obj16 = default;
										obj15 = obj16;
										// not recovered: Method not found @1833880
										if (obj15 != null)
										{
											((Renderer)obj15).sharedMaterial = plateMaterial;
											if ((object)_0024icFVTG != null)
											{
												_0024icFVTG.shadowCastingMode = ShadowCastingMode.Off;
												if ((object)plateMaterial != null)
												{
													Color color = plateMaterial.color;
													// not recovered: Unmanaged memory load: [v314 @ X8_v15+18]
													_0024jhWPQB = (Color)0;
													// not recovered: Unmanaged memory load: [v314 @ X8_v15+20]
													_ = 0;
													// not recovered: Unmanaged memory load: [this @ X0 (KillFeed)+38]
													_ = 0;
													object obj17 = default;
													GameObject gameObject3 = new GameObject((string)obj17);
													// not recovered: Unmanaged memory load: [3CD6B08]
													obj17 = 0;
													if ((object)gameObject3 != null)
													{
														Transform transform4 = gameObject3.transform;
														if ((object)transform4 != null)
														{
															transform4.SetParent(_0024hJxSCa, worldPositionStays: false);
															// not recovered: Unmanaged memory load: [3CD4970]
															object obj18 = 0;
															// not recovered: Method not found @1E8AC94
															object obj19 = this + 120;
															object obj20 = default;
															obj19 = obj20;
															// not recovered: Method not found @1833880
															if (obj3 != null && obj19 != null)
															{
																object obj21 = obj19;
																// not recovered: Unmanaged memory load: [v89 @ X21_v5 (UnityEngine.Object)+20]
																((TMP_Text)obj21).font = (TMP_FontAsset)0;
																bool flag = textMaterial;
																bool flag2 = !flag;
																object obj22 = 0;
																if (!flag2)
																{
																	object obj23 = obj19;
																	if (obj19 == null)
																	{
																		goto IL_06dc;
																	}
																	object obj24 = obj23;
																	// not recovered: Unmanaged memory load: [v378 @ X8_v27+558]
																	obj22 = 0;
																	// not recovered: Indirect call: [v378 @ X8_v27+550] (should have been resolved before IL gen)
																}
																if (obj19 != null)
																{
																	((TMP_Text)obj19).fontSize = fontSize;
																	TextMeshPro textMeshPro = _0024RVmtil;
																	if ((object)_0024RVmtil != null)
																	{
																		nint num = (nint)textMeshPro;
																		// not recovered: Indirect call: [v320 @ X8_v25 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
																		if (obj19 != null)
																		{
																			((TMP_Text)obj19).alignment = TextAlignmentOptions.Center;
																			if (obj19 != null)
																			{
																				((TMP_Text)obj19).textWrappingMode = TextWrappingModes.NoWrap;
																				if (obj19 != null)
																				{
																					RectTransform rectTransform = ((TMP_Text)obj19).rectTransform;
																					if ((object)rectTransform != null)
																					{
																						// not recovered: Unmanaged memory load: [A1D90C]
																						rectTransform.sizeDelta = (Vector2)0;
																						if (obj19 != null)
																						{
																							((TextMeshPro)obj19).sortingOrder = 1;
																							gameObject2.layer = 2;
																							gameObject3.layer = 2;
																							if (obj7 != null)
																							{
																								GameObject gameObject4 = ((Component)obj7).gameObject;
																								if ((object)gameObject4 != null)
																								{
																									gameObject4.SetActive(value: false);
																									return true;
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
			goto IL_06dc;
		}
		return false;
		IL_06dc:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000ED5")]
	[Address(RVA = "0x19E83D4", Offset = "0x19E43D4", Length = "0x334")]
	private void Update()
	{
		if (!_0024hJxSCa)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v158 @ X8_v7+98]
		object obj3 = 0;
		bool flag;
		if (!(UnityEngine.Object)obj3)
		{
			flag = false;
		}
		else
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v273 @ X8_v23+98]
			object obj5 = 0;
			bool flag2 = ((Vehicles)obj5)._0024vnTxuA;
			flag = flag2;
		}
		List<_0024DGjJDP> list = _0024QQNEiu;
		bool flag3 = list._size < 0;
		bool flag4 = list._size == 0;
		int num = list._size ^ list._size;
		int num2 = list._size & num;
		bool flag5 = num2 < 0;
		bool flag6 = flag3 == flag5;
		object obj6 = !flag4;
		object obj7 = flag6 & obj6;
		GameObject gameObject = _0024hJxSCa.gameObject;
		object obj8 = (flag ? 1 : 0) ^ 1;
		bool flag7 = (byte)(obj7 & obj8) != 0;
		bool activeSelf = gameObject.activeSelf;
		if (flag7 != activeSelf)
		{
			GameObject gameObject2 = _0024hJxSCa.gameObject;
			gameObject2.SetActive(flag7);
		}
		if (!flag7)
		{
			return;
		}
		List<_0024DGjJDP> list2 = _0024QQNEiu;
		int num3 = list2._size;
		if (list2._size >= 1)
		{
			object obj9 = 0;
			do
			{
				num3--;
				System.__Canon _Canon = ((List<System.__Canon>)(object)_0024QQNEiu)[num3];
				float deltaTime = Time.deltaTime;
				// not recovered: Unmanaged memory load: [v381 @ X0_v19 (System.__Canon)+18]
				float num4 = 0f - deltaTime;
				System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024QQNEiu)[num3];
				object obj10 = obj9;
				// not recovered: Unmanaged memory load: [v383 @ X0_v22 (System.__Canon)+18]
				object obj11 = obj10 - 0;
				bool flag8 = (nint)obj11 < 0;
				bool flag9 = obj11 == null;
				object obj12 = obj9;
				// not recovered: Unmanaged memory load: [v383 @ X0_v22 (System.__Canon)+18]
				object obj13 = obj12 ^ 0;
				object obj14 = obj9 ^ obj11;
				object obj15 = obj13 & obj14;
				bool flag10 = (nint)obj15 < 0;
				bool flag11 = flag8 == flag10;
				object obj16 = !flag9;
				object obj17 = flag11 & obj16;
				object obj18 = ~obj17;
				if (obj18 != null)
				{
					// not recovered: Unmanaged memory load: [v383 @ X0_v22 (System.__Canon)+18]
					obj9 = 0;
				}
			}
			while (num3 > 0);
			bool flag12 = (nint)obj9 < 0;
			object obj19 = !flag12;
			bool flag13 = obj9 == null;
			object obj20 = ~obj19;
			object obj21 = obj20 | flag13;
			if (obj21 == null)
			{
				List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024QQNEiu;
				if (list3._size >= 2)
				{
					System.__Canon _Canon3 = list3[0];
					// not recovered: Unmanaged memory load: [v385 @ X0_v31 (System.__Canon)+18]
					bool flag14 = (nint)0 < (nint)0;
					object obj22 = !flag14;
					// not recovered: Unmanaged memory load: [v385 @ X0_v31 (System.__Canon)+18]
					bool flag15 = (nint)0 == 0;
					object obj23 = !flag15;
					object obj24 = obj22 & obj23;
					if (obj24 == null)
					{
						((List<System.__Canon>)(object)_0024QQNEiu).RemoveAt(0);
						_0024bySkzQ();
					}
				}
				float num5 = (float)obj9 / fadeFor;
				bool flag16 = num5 < 0f;
				double num6 = 0.0;
				if (!flag16)
				{
					bool flag17 = !((double)num5 > 1.0);
					num6 = num5;
					if (!flag17)
					{
						num6 = 1.0;
					}
				}
				_0024RVmtil.alpha = (float)num6;
				// not recovered: Unmanaged memory load: [3CD6EC0]
				object obj25 = 0;
				object obj26 = obj25;
				// not recovered: Unmanaged memory load: [v517 @ X8_v18+98]
				object obj27 = 0;
				MaterialPropertyBlock materialPropertyBlock = _0024ydAUkE;
				// not recovered: Unmanaged memory load: [v248 @ X8_v19+8]
				materialPropertyBlock.SetColor(0, _0024jhWPQB);
				_0024icFVTG.SetPropertyBlock(_0024ydAUkE);
				return;
			}
		}
		List<_0024DGjJDP> list4 = _0024QQNEiu;
		int version = list4._version + 1;
		list4._size = 0;
		list4._version = version;
		if (list4._size >= 1)
		{
			Array.Clear(list4._items, 0, list4._size);
		}
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0x19E8708", Offset = "0x19E4708", Length = "0xD4")]
	public KillFeed()
	{
		// not recovered: Unmanaged memory load: [3CD6F10]
		object obj = 0;
		lines = 3;
		// not recovered: Unmanaged memory load: [A1F230]
		spot = (Vector3)0;
		// not recovered: Unmanaged memory load: [A1D078]
		showFor = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 80;
		obj2 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj3 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		object obj4 = this + 88;
		obj4 = stringBuilder;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0x19E87DC", Offset = "0x19E47DC", Length = "0x68")]
	static KillFeed()
	{
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6EC0]
		object obj2 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
	}
}
