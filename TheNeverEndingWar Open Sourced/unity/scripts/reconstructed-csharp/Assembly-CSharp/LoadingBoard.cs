using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001BD")]
public class LoadingBoard : MonoBehaviour
{
	[Token(Token = "0x20001BE")]
	public enum Tone
	{
		[Token(Token = "0x4001311")]
		Calm,
		[Token(Token = "0x4001312")]
		Trouble,
		[Token(Token = "0x4001313")]
		Stop
	}

	[Token(Token = "0x4001300")]
	private const float _0024OEUcyu = 2.6f;

	[Token(Token = "0x4001301")]
	private const float _0024DgHuOq = 1.3f;

	[Token(Token = "0x4001302")]
	private const float _0024JYJgRj = 0.035f;

	[Token(Token = "0x4001303")]
	private const float _0024UPWSQA = -0.65f;

	[Token(Token = "0x4001304")]
	private const float _0024QUmAQT = -0.725f;

	[Token(Token = "0x4001305")]
	private static readonly Color _0024GBSkKC;

	[Token(Token = "0x4001306")]
	private static readonly Color _0024DmMfRY;

	[Token(Token = "0x4001307")]
	private static readonly Color _0024Xscigk;

	[Token(Token = "0x4001308")]
	private static readonly Color _0024jJQWEZ;

	[Token(Token = "0x4001309")]
	private static readonly Color _0024NnModg;

	[Token(Token = "0x400130A")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<UnityEngine.Object> _0024epbLHW;

	[Token(Token = "0x400130B")]
	[FieldOffset(Offset = "0x28")]
	private Transform _0024DRLGrD;

	[Token(Token = "0x400130C")]
	[FieldOffset(Offset = "0x30")]
	private Material _0024FrzDog;

	[Token(Token = "0x400130D")]
	[FieldOffset(Offset = "0x38")]
	private TextMeshPro _0024yuPama;

	[Token(Token = "0x400130E")]
	[FieldOffset(Offset = "0x40")]
	private TextMeshPro _0024OCqdvU;

	[Token(Token = "0x400130F")]
	[FieldOffset(Offset = "0x48")]
	private TMP_FontAsset _0024WpMUyM;

	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x19E8844", Offset = "0x19E4844", Length = "0x1B4")]
	public static LoadingBoard _0024XgFnJz(Transform _1, Vector3 _2, float _3, TMP_FontAsset _4, Material _5, Material _6)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6F28]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD6F30]
			object obj3 = 0;
			// not recovered: Method not found @1E8AC94
			Component component = default;
			if ((object)component != null)
			{
				Transform transform = component.transform;
				if ((object)transform != null)
				{
					transform.SetParent(_1, worldPositionStays: false);
					Transform transform2 = component.transform;
					if ((object)transform2 != null)
					{
						transform2.localPosition = _2;
						Transform transform3 = component.transform;
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj4 = 0;
						object obj5 = obj4;
						// not recovered: Unmanaged memory load: [v192 @ X8_v8+98]
						object obj6 = 0;
						// not recovered: Unmanaged memory load: [v131 @ X8_v9+20]
						float num = 0f * _3;
						// not recovered: Unmanaged memory load: [v131 @ X8_v9+18]
						float num2 = 0f * _3;
						// not recovered: Unmanaged memory load: [v131 @ X8_v9+1C]
						float num3 = 0f * _3;
						object obj7 = default;
						float num4 = (float)obj7 - num;
						float num5 = (float)_2 - num2;
						object obj8 = default;
						float num6 = (float)obj8 - num3;
						Vector3 forward = default;
						Vector3 upwards = default;
						Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
						if ((object)transform3 != null)
						{
							// not recovered: Unmanaged memory load: [v131 @ X8_v9+18]
							transform3.localRotation = (Quaternion)0;
							object obj9 = component + 72;
							obj9 = _4;
							// not recovered: Method not found @1833880
							((LoadingBoard)component)._0024PDQUiV(_5, _6);
							return (LoadingBoard)component;
						}
					}
				}
			}
		}
		return (LoadingBoard)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0x19E89F8", Offset = "0x19E49F8", Length = "0x39C")]
	private void _0024PDQUiV(Material _1, Material _2)
	{
		// not recovered: Unmanaged memory load: [3CD6F38]
		object obj = 0;
		if ((bool)_1)
		{
			// not recovered: Unmanaged memory load: [3CD6F68]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [A1DE4C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D9A4]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DE3C]
			Transform transform = _0024SiGtmZ((string)_3, 0f, 0f, num, num2, 0f, _1);
		}
		// not recovered: Unmanaged memory load: [3CD6F40]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD6F48]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD5DD8]
		object _6 = 0;
		_0024SXcpBQ();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v120 @ X0_v9+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v6+30]
		Material _7 = _0024tRPqjr(_2, (Color)0);
		// not recovered: Unmanaged memory load: [A1D8D4]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1DE4C]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [A1D9A4]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [A1D7F0]
		Transform transform2 = _0024SiGtmZ((string)_4, 0f, num3, num4, num5, 0f, _7);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v149 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v152 @ X8_v9+20]
		Material material = _0024tRPqjr(_2, (Color)0);
		object obj6 = this + 48;
		obj6 = material;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1D8D4]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [A1D7F0]
		Transform transform3 = _0024SiGtmZ((string)_5, 0f, num6, num7, 0f, 0f, (Material)obj6);
		object obj7 = this + 40;
		obj7 = transform3;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v179 @ X8_v11+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [A1DDA4]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [A1DC7C]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [A1DAF0]
		nint num10 = 0;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num11 = 0;
		// not recovered: Unmanaged memory load: [A1DB74]
		TextMeshPro textMeshPro = _0024bpjWMs((string)_6, num8, num9, num10, num11, 0f, (Color)obj9, TextAlignmentOptions.Left);
		// not recovered: Unmanaged memory load: [3CD6F50]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD6F58]
		object _8 = 0;
		// not recovered: Unmanaged memory load: [3CD6F60]
		object _9 = 0;
		textMeshPro.fontStyle = FontStyles.Bold;
		textMeshPro.textWrappingMode = TextWrappingModes.NoWrap;
		nint num12 = (nint)textMeshPro;
		// not recovered: Indirect call: [v215 @ X8_v16 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v221 @ X8_v17+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [A1D970]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [A1D724]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [A1DEC8]
		nint num15 = 0;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num16 = 0;
		// not recovered: Unmanaged memory load: [A1DB18]
		TextMeshPro textMeshPro2 = _0024bpjWMs((string)_8, num13, num14, num15, num16, 0f, (Color)obj12, TextAlignmentOptions.TopLeft);
		object obj13 = this + 56;
		obj13 = textMeshPro2;
		// not recovered: Method not found @1833880
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v304 @ X8_v22+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [A1DFA0]
		nint num17 = 0;
		// not recovered: Unmanaged memory load: [A1D724]
		nint num18 = 0;
		// not recovered: Unmanaged memory load: [A1DF18]
		nint num19 = 0;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [A1DB18]
		TextMeshPro textMeshPro3 = _0024bpjWMs((string)_9, num17, num18, num19, num20, 0f, (Color)obj15, TextAlignmentOptions.TopRight);
		object obj16 = this + 64;
		obj16 = textMeshPro3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0x19E97C0", Offset = "0x19E57C0", Length = "0x3B4")]
	public void _0024UTzBHu(string _1, float _2, Tone _3)
	{
		bool flag = _2 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_2 > 1.0);
			num = _2;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		object obj;
		TextMeshPro textMeshPro2;
		if ((object)_0024DRLGrD != null)
		{
			double num2 = num;
			// not recovered: Unmanaged memory load: [A1D9A4]
			Vector3 localScale = (Vector3)(num2 * 0);
			_0024DRLGrD.localScale = localScale;
			if ((object)_0024DRLGrD != null)
			{
				Vector3 localPosition = _0024DRLGrD.localPosition;
				if ((object)_0024DRLGrD != null)
				{
					// not recovered: Unmanaged memory load: [3CD6F38]
					obj = 0;
					Vector3 localPosition2 = _0024DRLGrD.localPosition;
					double num3 = num + -1.0;
					double num4 = num3;
					// not recovered: Unmanaged memory load: [A1D9A4]
					double num5 = num4 * 0.0;
					Vector3 localPosition3 = (Vector3)(num5 * 0.5);
					_0024DRLGrD.localPosition = localPosition3;
					object obj2 = obj;
					object obj3;
					if (_3 == Tone.Stop)
					{
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						obj3 = (nint)0 + (nint)64;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj4 = (nint)0 + (nint)68;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj5 = (nint)0 + (nint)72;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj6 = (nint)0 + (nint)76;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						obj3 = (nint)0 + (nint)32;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj4 = (nint)0 + (nint)36;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj5 = (nint)0 + (nint)40;
						// not recovered: Unmanaged memory load: [v385 @ X0_v49+98]
						object obj6 = (nint)0 + (nint)44;
					}
					if ((object)_0024FrzDog != null)
					{
						_0024FrzDog.color = (Color)obj3;
						TextMeshPro textMeshPro = _0024yuPama;
						if ((object)_0024yuPama != null)
						{
							nint num6 = (nint)textMeshPro;
							// not recovered: Indirect call: [v394 @ X8_v9 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
							object obj7 = obj;
							textMeshPro2 = _0024yuPama;
							if (_3 != Tone.Calm)
							{
								if (_3 == Tone.Stop)
								{
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj8 = (nint)0 + (nint)64;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj9 = (nint)0 + (nint)68;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj10 = (nint)0 + (nint)72;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj11 = (nint)0 + (nint)76;
									bool flag3 = (object)_0024yuPama == null;
									object obj12 = !flag3;
									if (obj12 != null)
									{
										goto IL_036e;
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj8 = (nint)0 + (nint)32;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj9 = (nint)0 + (nint)36;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj10 = (nint)0 + (nint)40;
									// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
									object obj11 = (nint)0 + (nint)44;
									if ((object)_0024yuPama != null)
									{
										goto IL_036e;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
								object obj9 = (nint)0 + (nint)4;
								// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
								object obj10 = (nint)0 + (nint)8;
								// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
								object obj11 = (nint)0 + (nint)12;
								bool flag4 = (object)_0024yuPama == null;
								object obj13 = !flag4;
								// not recovered: Unmanaged memory load: [v397 @ X8_v10+98]
								object obj8 = 0;
								if (obj13 != null)
								{
									goto IL_036e;
								}
							}
						}
					}
				}
			}
		}
		goto IL_05f9;
		IL_0607:
		throw new IndexOutOfRangeException();
		IL_05f9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0607;
		IL_036e:
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj14 = 0;
		nint num7 = (nint)textMeshPro2;
		// not recovered: Indirect call: [v125 @ X12_v4 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
		TextMeshPro textMeshPro3 = _0024OCqdvU;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		int num8 = default;
		string text = num8.ToString();
		string[] array = default;
		if (array == null)
		{
			goto IL_05f9;
		}
		object obj15 = array + 32;
		obj15 = text;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6F88]
		object obj16 = 0;
		object obj17 = array + 40;
		obj17 = obj16;
		// not recovered: Method not found @1833880
		object obj18 = obj;
		// not recovered: Unmanaged memory load: [v441 @ X8_v23+98]
		object obj19 = 0;
		Color color = default;
		string text2 = ColorUtility.ToHtmlStringRGB(in color);
		// not recovered: Unmanaged memory load: [v301 @ X21_v8-10]
		bool flag5 = (nint)0 < (nint)2;
		object obj20 = !flag5;
		// not recovered: Unmanaged memory load: [v301 @ X21_v8-10]
		object obj21 = -2;
		bool flag6 = obj21 == null;
		object obj22 = ~obj20;
		object obj23 = obj22 | flag6;
		if (obj23 == null)
		{
			object obj24 = array + 48;
			obj24 = text2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD62F0]
			object obj25 = 0;
			object obj26 = array + 56;
			obj26 = obj25;
			// not recovered: Method not found @1833880
			string text3 = RoomManager._0024nlBMfZ;
			// not recovered: Unmanaged memory load: [v226 @ X21_v12-20]
			bool flag7 = (nint)0 < (nint)4;
			object obj27 = !flag7;
			// not recovered: Unmanaged memory load: [v226 @ X21_v12-20]
			object obj28 = -4;
			bool flag8 = obj28 == null;
			object obj29 = ~obj27;
			object obj30 = obj29 | flag8;
			if (obj30 == null)
			{
				object obj31 = array + 64;
				obj31 = text3;
				// not recovered: Method not found @1833880
				string text4 = string.Concat(array);
				if ((object)_0024OCqdvU != null)
				{
					nint num9 = (nint)textMeshPro3;
					// not recovered: Indirect call: [v354 @ X8_v30 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
					return;
				}
				goto IL_05f9;
			}
		}
		goto IL_0607;
	}

	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0x19E90C4", Offset = "0x19E50C4", Length = "0x3D4")]
	private void _0024SXcpBQ()
	{
		// not recovered: Unmanaged memory load: [3CD6110]
		object obj = 0;
		Shader shader = Shader.Find((string)obj);
		if (!shader)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4B38]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj3 = 0;
		Mesh mesh = new Mesh();
		// not recovered: Unknown call target operand: "SzArrayNew"
		Vector3[] array = default;
		bool flag = array == null;
		Vector3[] array2 = (Vector3[])4;
		if (!flag)
		{
			bool flag2 = array.Length == 0;
			array2 = array;
			if (!flag2)
			{
				bool flag3 = array.Length == 1;
				_ = 0;
				// not recovered: Unmanaged memory load: [A1CD00]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [A1CD00]
				_ = 0;
				array2 = array;
				if (!flag3)
				{
					bool flag4 = array.Length < 2;
					object obj5 = !flag4;
					object obj6 = array.Length - 2;
					bool flag5 = obj6 == null;
					_ = 0;
					// not recovered: Unmanaged memory load: [A1CF80]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [A1CF80]
					_ = 0;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag5;
					array2 = array;
					if (obj8 == null)
					{
						bool flag6 = array.Length == 3;
						_ = 0;
						// not recovered: Unmanaged memory load: [A1CF88]
						obj4 = 0;
						// not recovered: Unmanaged memory load: [A1CF88]
						_ = 0;
						array2 = array;
						if (!flag6)
						{
							_ = 0;
							// not recovered: Unmanaged memory load: [A1C6F8]
							obj4 = 0;
							// not recovered: Unmanaged memory load: [A1C6F8]
							_ = 0;
							bool flag7 = (object)mesh == null;
							array2 = array;
							if (!flag7)
							{
								mesh.vertices = array;
								// not recovered: Unmanaged memory load: [3CD6F78]
								object obj9 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								Color[] array3 = default;
								bool flag8 = array3 == null;
								Mesh mesh2 = null;
								array2 = (Vector3[])4;
								if (!flag8)
								{
									bool flag9 = array3.Length == 0;
									mesh2 = null;
									array2 = (Vector3[])(object)array3;
									if (!flag9)
									{
										bool flag10 = array3.Length == 1;
										// not recovered: Unmanaged memory load: [A1EE80]
										obj4 = 0;
										// not recovered: Unmanaged memory load: [A1EE80]
										_ = 0;
										mesh2 = null;
										array2 = (Vector3[])(object)array3;
										if (!flag10)
										{
											bool flag11 = array3.Length < 2;
											object obj10 = !flag11;
											object obj11 = array3.Length - 2;
											bool flag12 = obj11 == null;
											_ = 0;
											_ = 0;
											object obj12 = ~obj10;
											object obj13 = obj12 | flag12;
											mesh2 = null;
											array2 = (Vector3[])(object)array3;
											if (obj13 == null)
											{
												bool flag13 = array3.Length == 3;
												_ = 0;
												_ = 0;
												mesh2 = null;
												array2 = (Vector3[])(object)array3;
												if (!flag13)
												{
													// not recovered: Unmanaged memory load: [A1EE80]
													_ = 0;
													mesh.colors = array3;
													// not recovered: Unmanaged memory load: [3CD4B30]
													object obj14 = 0;
													// not recovered: Unknown call target operand: "SzArrayNew"
													int[] array4 = default;
													bool flag14 = array4 == null;
													mesh2 = null;
													array2 = (Vector3[])6;
													if (!flag14)
													{
														nint num = (nint)array4;
														int num2 = array4.Length;
														// not recovered: Unmanaged memory load: [v414 @ X8_v17 (Il2CppClass<System.Int32[]>)+FC]
														object obj15 = (nint)num2 * (nint)0;
														bool flag15 = (nint)obj15 < 25;
														object obj16 = !flag15;
														if (obj16 == null)
														{
															object obj17 = array4 + 32;
															// not recovered: Unmanaged memory load: [3CD4B40]
															object obj18 = 0;
															// not recovered: Method not found @3AE3D60
															mesh.triangles = array4;
															// not recovered: Unmanaged memory load: [3CD4810]
															object obj19 = 0;
															Material material = new Material(shader);
															bool flag16 = (object)material == null;
															mesh2 = null;
															array2 = (Vector3[])(object)shader;
															if (!flag16)
															{
																material.renderQueue = 2900;
																List<System.__Canon> list = (List<System.__Canon>)(object)_0024epbLHW;
																bool flag17 = _0024epbLHW == null;
																mesh2 = null;
																array2 = (Vector3[])2900;
																if (!flag17)
																{
																	// not recovered: Unmanaged memory load: [3CD6F70]
																	object obj20 = 0;
																	System.__Canon[] items = list._items;
																	object obj21 = obj20;
																	int version = list._version + 1;
																	list._version = version;
																	bool flag18 = list._items == null;
																	mesh2 = null;
																	array2 = (Vector3[])2900;
																	if (!flag18)
																	{
																		bool flag19 = list._size < items.Length;
																		object obj22 = !flag19;
																		if (obj22 == null)
																		{
																			int size = list._size + 1;
																			list._size = size;
																			bool flag20 = list._size < items.Length;
																			object obj23 = !flag20;
																			mesh2 = null;
																			array2 = (Vector3[])2900;
																			if (obj23 != null)
																			{
																				goto IL_084b;
																			}
																			object obj24 = list._items + list._size;
																			object obj25 = obj24 + 32;
																			obj25 = mesh;
																			// not recovered: Method not found @1833880
																			mesh2 = null;
																			array2 = (Vector3[])(object)mesh;
																		}
																		else
																		{
																			// not recovered: Unmanaged memory load: [v260 @ X9_v11+38]
																			object obj26 = 0;
																			// not recovered: Unmanaged memory load: [v443 @ X8_v31+58]
																			mesh2 = (Mesh)0;
																			((List<System.__Canon>)(object)_0024epbLHW).AddWithResize((System.__Canon)(object)mesh);
																			array2 = (Vector3[])(object)mesh;
																		}
																		List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024epbLHW;
																		if (_0024epbLHW != null)
																		{
																			System.__Canon[] items2 = list2._items;
																			int version2 = list2._version + 1;
																			list2._version = version2;
																			if (list2._items != null)
																			{
																				bool flag21 = list2._size < items2.Length;
																				object obj27 = !flag21;
																				if (obj27 == null)
																				{
																					int size2 = list2._size + 1;
																					list2._size = size2;
																					bool flag22 = list2._size < items2.Length;
																					object obj28 = !flag22;
																					if (obj28 != null)
																					{
																						goto IL_084b;
																					}
																					object obj29 = list2._items + list2._size;
																					object obj30 = obj29 + 32;
																					obj30 = material;
																					// not recovered: Method not found @1833880
																				}
																				else
																				{
																					((List<System.__Canon>)(object)_0024epbLHW).AddWithResize((System.__Canon)(object)material);
																				}
																				// not recovered: Unmanaged memory load: [3CD6F80]
																				object obj31 = 0;
																				Transform transform = _0024vNOBie((string)obj31, mesh, material);
																				bool flag23 = (object)transform == null;
																				mesh2 = mesh;
																				array2 = (Vector3[])obj31;
																				if (!flag23)
																				{
																					transform.localPosition = (Vector3)0;
																					return;
																				}
																			}
																		}
																	}
																}
															}
															goto IL_0859;
														}
														object obj32 = 10653696 + 1401;
														object obj33 = 10645504 + 675;
														// not recovered: Method not found @1833D84
													}
													else
													{
														object obj34 = 10809344 + 1;
														// not recovered: Method not found @1833D88
													}
													throw new ArgumentNullException();
												}
											}
										}
									}
									goto IL_084b;
								}
							}
							goto IL_0859;
						}
					}
				}
			}
			goto IL_084b;
		}
		goto IL_0859;
		IL_0859:
		throw new NullReferenceException();
		IL_084b:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0859;
	}

	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0x19E9498", Offset = "0x19E5498", Length = "0x12C")]
	private Material _0024tRPqjr(Material _1, Color _2)
	{
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj = 0;
		Material material = new Material(_1);
		if ((object)material != null)
		{
			material.color = _2;
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024epbLHW;
			if (_0024epbLHW != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag = list._size < items.Length;
					object obj2 = !flag;
					if (obj2 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag2 = list._size < items.Length;
						object obj3 = !flag2;
						if (obj3 != null)
						{
							goto IL_017c;
						}
						object obj4 = list._items + list._size;
						object obj5 = obj4 + 32;
						obj5 = material;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)_0024epbLHW).AddWithResize((System.__Canon)(object)material);
					}
					return material;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_017c;
		IL_017c:
		return (Material)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0x19E8D94", Offset = "0x19E4D94", Length = "0x330")]
	private Transform _0024SiGtmZ(string _1, float _2, float _3, float _4, float _5, float _6, Material _7)
	{
		// not recovered: Unmanaged memory load: [3CD4B38]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj2 = 0;
		Mesh mesh = new Mesh();
		// not recovered: Unknown call target operand: "SzArrayNew"
		Vector3[] array = default;
		bool flag = array == null;
		Material material = _7;
		float num = _2;
		Vector3[] array2 = (Vector3[])4;
		if (!flag)
		{
			bool flag2 = array.Length == 0;
			material = _7;
			num = _2;
			array2 = array;
			if (!flag2)
			{
				bool flag3 = array.Length == 1;
				_ = 0;
				_ = 191;
				material = _7;
				num = 191f;
				array2 = array;
				if (!flag3)
				{
					bool flag4 = array.Length < 2;
					object obj3 = !flag4;
					object obj4 = array.Length - 2;
					bool flag5 = obj4 == null;
					_ = 0;
					// not recovered: Unmanaged memory load: [A1D1D8]
					num = 0f;
					// not recovered: Unmanaged memory load: [A1D1D8]
					_ = 0;
					object obj5 = ~obj3;
					object obj6 = obj5 | flag5;
					material = _7;
					array2 = array;
					if (obj6 == null)
					{
						bool flag6 = array.Length == 3;
						_ = 0;
						_ = 63;
						material = _7;
						num = 63f;
						array2 = array;
						if (!flag6)
						{
							_ = 0;
							// not recovered: Unmanaged memory load: [A1C958]
							num = 0f;
							// not recovered: Unmanaged memory load: [A1C958]
							_ = 0;
							bool flag7 = (object)mesh == null;
							material = _7;
							array2 = array;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [3CD4E08]
								object obj7 = 0;
								mesh.vertices = array;
								// not recovered: Unknown call target operand: "SzArrayNew"
								Vector2[] array3 = default;
								bool flag8 = array3 == null;
								material = null;
								array2 = (Vector3[])4;
								if (!flag8)
								{
									bool flag9 = array3.Length == 0;
									material = null;
									array2 = (Vector3[])(object)array3;
									if (!flag9)
									{
										bool flag10 = array3.Length == 1;
										// not recovered: Unmanaged memory load: [3CD5B30]
										object obj8 = 0;
										object obj9 = obj8;
										// not recovered: Unmanaged memory load: [v374 @ X10_v5+98]
										object obj10 = 0;
										num = (float)obj10;
										material = null;
										array2 = (Vector3[])(object)array3;
										if (!flag10)
										{
											object obj11 = obj8;
											bool flag11 = array3.Length < 2;
											object obj12 = !flag11;
											object obj13 = array3.Length - 2;
											bool flag12 = obj13 == null;
											// not recovered: Unmanaged memory load: [v375 @ X10_v7+98]
											object obj14 = 0;
											// not recovered: Unmanaged memory load: [v209 @ X10_v8+10]
											num = 0f;
											// not recovered: Unmanaged memory load: [v209 @ X10_v8+10]
											_ = 0;
											object obj15 = ~obj12;
											object obj16 = obj15 | flag12;
											material = null;
											array2 = (Vector3[])(object)array3;
											if (obj16 == null)
											{
												object obj17 = obj8;
												bool flag13 = array3.Length == 3;
												// not recovered: Unmanaged memory load: [v378 @ X10_v9+98]
												object obj18 = 0;
												// not recovered: Unmanaged memory load: [v96 @ X10_v10+8]
												num = 0f;
												// not recovered: Unmanaged memory load: [v96 @ X10_v10+8]
												_ = 0;
												material = null;
												array2 = (Vector3[])(object)array3;
												if (!flag13)
												{
													object obj19 = obj8;
													// not recovered: Unmanaged memory load: [v380 @ X8_v11+98]
													object obj20 = 0;
													// not recovered: Unmanaged memory load: [v284 @ X8_v12+28]
													num = 0f;
													// not recovered: Unmanaged memory load: [3CD4B30]
													object obj21 = 0;
													// not recovered: Unmanaged memory load: [v284 @ X8_v12+28]
													_ = 0;
													mesh.uv = array3;
													// not recovered: Unknown call target operand: "SzArrayNew"
													int[] array4 = default;
													bool flag14 = array4 == null;
													material = null;
													array2 = (Vector3[])6;
													if (!flag14)
													{
														nint num2 = (nint)array4;
														int num3 = array4.Length;
														// not recovered: Unmanaged memory load: [v384 @ X8_v13 (Il2CppClass<System.Int32[]>)+FC]
														object obj22 = (nint)num3 * (nint)0;
														bool flag15 = (nint)obj22 < 25;
														object obj23 = !flag15;
														if (obj23 == null)
														{
															object obj24 = array4 + 32;
															// not recovered: Unmanaged memory load: [3CD4B40]
															object obj25 = 0;
															// not recovered: Method not found @3AE3D60
															mesh.triangles = array4;
															List<System.__Canon> list = (List<System.__Canon>)(object)_0024epbLHW;
															bool flag16 = _0024epbLHW == null;
															material = null;
															array2 = (Vector3[])(object)array4;
															if (!flag16)
															{
																System.__Canon[] items = list._items;
																int version = list._version + 1;
																list._version = version;
																bool flag17 = list._items == null;
																material = null;
																array2 = (Vector3[])(object)array4;
																if (!flag17)
																{
																	bool flag18 = list._size < items.Length;
																	object obj26 = !flag18;
																	if (obj26 == null)
																	{
																		int size = list._size + 1;
																		list._size = size;
																		bool flag19 = list._size < items.Length;
																		object obj27 = !flag19;
																		material = null;
																		array2 = (Vector3[])(object)array4;
																		if (obj27 != null)
																		{
																			goto IL_06c4;
																		}
																		object obj28 = list._items + list._size;
																		object obj29 = obj28 + 32;
																		obj29 = mesh;
																		// not recovered: Method not found @1833880
																	}
																	else
																	{
																		((List<System.__Canon>)(object)_0024epbLHW).AddWithResize((System.__Canon)(object)mesh);
																	}
																	Transform transform = _0024vNOBie(_1, mesh, _7);
																	bool flag20 = (object)transform == null;
																	material = (Material)(object)mesh;
																	array2 = (Vector3[])(object)_1;
																	if (!flag20)
																	{
																		transform.localPosition = (Vector3)_2;
																		transform.localScale = (Vector3)_5;
																		return transform;
																	}
																}
															}
															goto IL_06d2;
														}
														object obj30 = 10653696 + 1401;
														object obj31 = 10645504 + 675;
														// not recovered: Method not found @1833D84
													}
													else
													{
														object obj32 = 10809344 + 1;
														// not recovered: Method not found @1833D88
													}
													return (Transform)(object)new ArgumentNullException();
												}
											}
										}
									}
									goto IL_06c4;
								}
							}
							goto IL_06d2;
						}
					}
				}
			}
			goto IL_06c4;
		}
		goto IL_06d2;
		IL_06d2:
		throw new NullReferenceException();
		IL_06c4:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_06d2;
	}

	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0x19E9B74", Offset = "0x19E5B74", Length = "0x140")]
	private Transform _0024vNOBie(string _1, Mesh _2, Material _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD4948]
					object obj2 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					MeshFilter meshFilter = default;
					if ((object)meshFilter != null)
					{
						// not recovered: Unmanaged memory load: [3CD4950]
						object obj3 = 0;
						meshFilter.sharedMesh = _2;
						// not recovered: Method not found @1E8AC94
						Renderer renderer = default;
						if ((object)renderer != null)
						{
							renderer.sharedMaterial = _3;
							renderer.shadowCastingMode = ShadowCastingMode.Off;
							renderer.receiveShadows = false;
							return gameObject.transform;
						}
					}
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0x19E95C4", Offset = "0x19E55C4", Length = "0x1FC")]
	private TextMeshPro _0024bpjWMs(string _1, float _2, float _3, float _4, float _5, float _6, Color _7, TextAlignmentOptions _8)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD4970]
			object obj2 = 0;
			// not recovered: Method not found @1E8AC94
			TextMeshPro textMeshPro = default;
			if ((object)textMeshPro != null)
			{
				Transform transform = textMeshPro.transform;
				if ((object)this != null)
				{
					Transform parent = base.transform;
					if ((object)transform != null)
					{
						transform.SetParent(parent, worldPositionStays: false);
						bool flag = _0024WpMUyM;
						bool flag2 = !flag;
						bool flag3 = false;
						if (!flag2)
						{
							textMeshPro.font = _0024WpMUyM;
							flag3 = false;
						}
						textMeshPro.fontSize = _6;
						nint num = (nint)textMeshPro;
						// not recovered: Indirect call: [v127 @ X8_v7 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
						textMeshPro.alignment = _8;
						RectTransform rectTransform = textMeshPro.rectTransform;
						if ((object)rectTransform != null)
						{
							rectTransform.sizeDelta = (Vector2)_4;
							RectTransform rectTransform2 = textMeshPro.rectTransform;
							if ((object)rectTransform2 != null)
							{
								float num2 = _4 * 0.5f;
								Vector3 localPosition = (Vector3)(num2 + _2);
								rectTransform2.localPosition = localPosition;
								return textMeshPro;
							}
						}
					}
				}
			}
		}
		return (TextMeshPro)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000EE1")]
	[Address(RVA = "0x19E9CB4", Offset = "0x19E5CB4", Length = "0x160")]
	private unsafe void OnDestroy()
	{
		object obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (_0024epbLHW != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024epbLHW).GetEnumerator();
			object obj = 0;
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				if ((bool)(UnityEngine.Object)null)
				{
					UnityEngine.Object.Destroy(null);
				}
			}
			// not recovered: Method not found @277284C
			obj3 = 0;
			obj4 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00a2;
		}
		ex2 = new NullReferenceException();
		goto IL_00da;
		IL_00a2:
		bool flag2 = obj3 == null;
		object obj5 = !flag2;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00da;
		IL_024e:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_00da:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			obj6 = obj4;
		}
		else
		{
			bool flag3 = num != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag3)
			{
				goto IL_024e;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj6 == null;
		num = unchecked((nint)null);
		ex2 = ex;
		if (flag4)
		{
			goto IL_00a2;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex3 = ex5;
		goto IL_024e;
	}

	[Token(Token = "0x6000EE2")]
	[Address(RVA = "0x19E9E14", Offset = "0x19E5E14", Length = "0x88")]
	public LoadingBoard()
	{
		// not recovered: Unmanaged memory load: [3CD6F90]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 32;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0x19E9E9C", Offset = "0x19E5E9C", Length = "0x94")]
	static LoadingBoard()
	{
		// not recovered: Unmanaged memory load: [3CD6F38]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [A218D0]
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A201E0]
		_ = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [A21520]
		_ = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [A1E0E0]
		_ = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [A20350]
		_ = 0;
	}
}
