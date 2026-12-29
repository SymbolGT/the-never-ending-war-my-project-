using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(800)]
[Token(Token = "0x20001EB")]
public class RedDot : MonoBehaviour
{
	[Token(Token = "0x4001475")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 sightCenter;

	[Token(Token = "0x4001476")]
	[FieldOffset(Offset = "0x2C")]
	public Vector2 windowSize;

	[Token(Token = "0x4001477")]
	[FieldOffset(Offset = "0x38")]
	public Material material;

	[Token(Token = "0x4001478")]
	[FieldOffset(Offset = "0x40")]
	public float zero;

	[Token(Token = "0x4001479")]
	[FieldOffset(Offset = "0x44")]
	public float eyeRange;

	[Token(Token = "0x400147A")]
	[FieldOffset(Offset = "0x48")]
	public float reticleDegrees;

	[Token(Token = "0x400147B")]
	[FieldOffset(Offset = "0x4C")]
	public float looseness;

	[Token(Token = "0x400147C")]
	[FieldOffset(Offset = "0x50")]
	public Color color;

	[Token(Token = "0x400147D")]
	private static Texture2D _0024WTKJLb;

	[Token(Token = "0x400147E")]
	[FieldOffset(Offset = "0x60")]
	private Gun _0024WJZbWi;

	[Token(Token = "0x400147F")]
	[FieldOffset(Offset = "0x68")]
	private Transform _0024vIRzzz;

	[Token(Token = "0x4001480")]
	[FieldOffset(Offset = "0x70")]
	private Material _0024dCpMkJ;

	[Token(Token = "0x600101A")]
	[Address(RVA = "0x1A04DF0", Offset = "0x1A00DF0", Length = "0x60")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5388]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 96;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x1A04E50", Offset = "0x1A00E50", Length = "0x26C")]
	private void LateUpdate()
	{
		Camera main = Camera.main;
		if ((bool)_0024WJZbWi && _0024WJZbWi._0024BJlIFZ)
		{
			Gun gun = _0024WJZbWi;
			if (~(gun._0024CDvhrV ? 1u : 0u) != 0)
			{
				if ((bool)gun.sight)
				{
					Gun gun2 = _0024WJZbWi;
					if (~(gun2._0024LvIKCD ? 1u : 0u) != 0)
					{
						goto IL_0088;
					}
				}
				if ((bool)main)
				{
					Transform transform = main.transform;
					Vector3 right = transform.right;
					Transform transform2 = main.transform;
					Vector3 position = transform2.position;
					Vector3 vector = default;
					bool flag = _0024mOzcfd(vector);
					bool flag2 = !flag;
					object obj = !flag2;
					if (obj == null)
					{
						Transform transform3 = main.transform;
						// not recovered: Unmanaged memory load: [A1DABC]
						object obj2 = vector * 0;
						Vector3 position2 = transform3.position;
						// not recovered: Unmanaged memory load: [A1DABC]
						Vector3 vector2 = (Vector3)(0 - obj2);
						bool flag3 = _0024mOzcfd(vector2);
						bool flag4 = !flag3;
						object obj3 = !flag4;
						if (obj3 == null)
						{
							Transform transform4 = main.transform;
							Vector3 position3 = transform4.position;
							Vector3 _ = obj2 + vector2;
							if (!_0024mOzcfd(_))
							{
								goto IL_0088;
							}
						}
					}
					bool flag5 = _0024vIRzzz;
					bool flag6 = !flag5;
					object obj4 = !flag6;
					if (obj4 == null)
					{
						_0024LUYgaB();
					}
					GameObject gameObject = _0024vIRzzz.gameObject;
					bool activeSelf = gameObject.activeSelf;
					bool flag7 = !activeSelf;
					object obj5 = !flag7;
					if (obj5 == null)
					{
						GameObject gameObject2 = _0024vIRzzz.gameObject;
						gameObject2.SetActive(value: true);
					}
					_0024vGjNxD();
					return;
				}
			}
		}
		goto IL_0088;
		IL_0088:
		if ((bool)_0024vIRzzz)
		{
			GameObject gameObject3 = _0024vIRzzz.gameObject;
			if (gameObject3.activeSelf)
			{
				GameObject gameObject4 = _0024vIRzzz.gameObject;
				gameObject4.SetActive(value: false);
			}
		}
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x1A05644", Offset = "0x1A01644", Length = "0x1E4")]
	private void _0024vGjNxD()
	{
		Vector4 value;
		if ((bool)_0024WJZbWi)
		{
			Gun gun = _0024WJZbWi;
			if ((bool)gun.muzzle)
			{
				Transform transform = base.transform;
				Gun gun2 = _0024WJZbWi;
				Vector3 position = gun2.muzzle.position;
				Gun gun3 = _0024WJZbWi;
				Vector3 forward = gun3.muzzle.forward;
				object obj = default;
				float num = (float)obj * zero;
				Vector3 vector = (Vector3)(obj + num);
				Vector3 vector2 = transform.InverseTransformPoint(vector);
				value = vector - sightCenter;
				goto IL_0147;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v74 @ X8_v12+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v13+48]
		value = (Vector4)(0 * zero);
		goto IL_0147;
		IL_0147:
		// not recovered: Unmanaged memory load: [3CD76A0]
		object obj5 = 0;
		_0024dCpMkJ.SetVector((string)obj5, value);
		float num2 = reticleDegrees;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num3 = num2 * 0f;
		Vector4 value2 = (Vector4)(windowSize * 63);
		double num4 = (double)num3 * 0.5;
		// not recovered: Unmanaged memory load: [3CD76A8]
		object obj6 = 0;
		// not recovered: Method not found @3AE3E60
		_0024dCpMkJ.SetVector((string)obj6, value2);
	}

	[Token(Token = "0x600101D")]
	[Address(RVA = "0x1A050BC", Offset = "0x1A010BC", Length = "0xC0")]
	private bool _0024mOzcfd(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+28]
				object obj2 = default;
				object obj = 0 - obj2;
				// not recovered: Unmanaged memory load: [A1DE4C]
				if ((nint)obj >= 0 && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)eyeRange))
				{
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					double num = (double)windowSize * 0.5;
					double num2 = num + (double)looseness;
					if (_1 < (object)num2)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+30]
						double num3 = 0.0 * 0.5;
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						double num4 = (double)looseness + num3;
						object obj3 = default;
						double num5 = (double)obj3 - num4;
						return num5 < 0.0;
					}
				}
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600101E")]
	[Address(RVA = "0x1A0517C", Offset = "0x1A0117C", Length = "0x4C8")]
	private unsafe void _0024LUYgaB()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7690]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		string text = (string)obj2;
		bool flag = (object)gameObject == null;
		bool flag2 = false;
		if (!flag)
		{
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			object obj3 = this + 104;
			obj3 = transform;
			// not recovered: Method not found @1833880
			Transform transform2 = base.transform;
			bool flag3 = obj3 == null;
			flag2 = false;
			text = null;
			if (!flag3)
			{
				((Transform)obj3).SetParent(transform2, false);
				bool flag4 = obj3 == null;
				object obj4 = 0;
				flag2 = false;
				text = (string)(object)transform2;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD4B38]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+24]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+28]
					double num = 0.0;
					Vector3 vector = sightCenter;
					((Transform)obj3).localPosition = sightCenter;
					Mesh mesh = new Mesh();
					bool flag5 = (object)mesh == null;
					obj4 = 0;
					flag2 = false;
					text = null;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CD4930]
						object obj7 = 0;
						mesh.name = (string)obj2;
						// not recovered: Unknown call target operand: "SzArrayNew"
						Vector3[] array = default;
						bool flag6 = array == null;
						obj4 = 0;
						flag2 = false;
						text = (string)4;
						if (!flag6)
						{
							bool flag7 = array.Length == 0;
							obj4 = 0;
							flag2 = false;
							text = (string)(object)array;
							if (!flag7)
							{
								bool flag8 = array.Length == 1;
								_ = 0;
								_ = 191;
								vector = (Vector3)191;
								obj4 = 0;
								flag2 = false;
								text = (string)(object)array;
								if (!flag8)
								{
									bool flag9 = array.Length < 2;
									object obj8 = !flag9;
									object obj9 = array.Length - 2;
									bool flag10 = obj9 == null;
									_ = 0;
									// not recovered: Unmanaged memory load: [A1C958]
									vector = (Vector3)0;
									// not recovered: Unmanaged memory load: [A1C958]
									_ = 0;
									object obj10 = ~obj8;
									object obj11 = obj10 | flag10;
									obj4 = 0;
									flag2 = false;
									text = (string)(object)array;
									if (obj11 == null)
									{
										bool flag11 = array.Length == 3;
										_ = 0;
										// not recovered: Unmanaged memory load: [A1D1D8]
										vector = (Vector3)0;
										// not recovered: Unmanaged memory load: [A1D1D8]
										_ = 0;
										obj4 = 0;
										flag2 = false;
										text = (string)(object)array;
										if (!flag11)
										{
											// not recovered: Unmanaged memory load: [3CD4E08]
											object obj12 = 0;
											_ = 0;
											_ = 63;
											mesh.vertices = array;
											// not recovered: Unknown call target operand: "SzArrayNew"
											Vector2[] array2 = default;
											bool flag12 = array2 == null;
											vector = (Vector3)63;
											obj4 = 0;
											flag2 = false;
											text = (string)4;
											if (flag12)
											{
												goto IL_0970;
											}
											bool flag13 = array2.Length == 0;
											vector = (Vector3)63;
											obj4 = 0;
											flag2 = false;
											text = (string)(object)array2;
											if (!flag13)
											{
												bool flag14 = array2.Length == 1;
												_ = 0;
												vector = (Vector3)63;
												obj4 = 0;
												flag2 = false;
												text = (string)(object)array2;
												if (!flag14)
												{
													bool flag15 = array2.Length < 2;
													object obj13 = !flag15;
													object obj14 = array2.Length - 2;
													bool flag16 = obj14 == null;
													// not recovered: Unmanaged memory load: [A1C710]
													vector = (Vector3)0;
													// not recovered: Unmanaged memory load: [A1C710]
													_ = 0;
													object obj15 = ~obj13;
													object obj16 = obj15 | flag16;
													obj4 = 0;
													flag2 = false;
													text = (string)(object)array2;
													if (obj16 == null)
													{
														bool flag17 = array2.Length == 3;
														// not recovered: Unmanaged memory load: [A1C6B8]
														vector = (Vector3)0;
														// not recovered: Unmanaged memory load: [A1C6B8]
														_ = 0;
														obj4 = 0;
														flag2 = false;
														text = (string)(object)array2;
														if (!flag17)
														{
															// not recovered: Unmanaged memory load: [3CD4B30]
															object obj17 = 0;
															_ = 0;
															mesh.uv = array2;
															// not recovered: Unknown call target operand: "SzArrayNew"
															int[] array3 = default;
															bool flag18 = array3 == null;
															vector = (Vector3)0;
															obj4 = 0;
															flag2 = false;
															text = (string)6;
															if (!flag18)
															{
																nint num2 = (nint)array3;
																int num3 = array3.Length;
																// not recovered: Unmanaged memory load: [v437 @ X8_v9 (Il2CppClass<System.Int32[]>)+FC]
																object obj18 = (nint)num3 * (nint)0;
																bool flag19 = (nint)obj18 < 25;
																object obj19 = !flag19;
																if (obj19 == null)
																{
																	object obj20 = array3 + 32;
																	// not recovered: Unmanaged memory load: [3CD6968]
																	object obj21 = 0;
																	// not recovered: Unmanaged memory load: [3CD4948]
																	object obj22 = 0;
																	// not recovered: Method not found @3AE3D60
																	mesh.triangles = array3;
																	// not recovered: Unmanaged memory load: [3CD4870]
																	object obj23 = 0;
																	// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																	object obj24 = obj23;
																	// not recovered: Unmanaged memory load: [v457 @ X8_v15+98]
																	object obj25 = 0;
																	// not recovered: Unmanaged memory load: [v178 @ X8_v16+C]
																	object obj26 = (nint)0 * (nint)0;
																	// not recovered: Unmanaged memory load: [v178 @ X8_v16+14]
																	nint num4 = 0;
																	// not recovered: Unmanaged memory load: [A1DDC8]
																	object obj27 = num4 * 0;
																	vector = (Vector3)(obj26 * 63);
																	num = (double)obj27 * 0.5;
																	obj6 = obj25;
																	// not recovered: Unmanaged memory load: [v178 @ X8_v16+8]
																	object obj28 = 0;
																	object obj29 = default;
																	mesh.bounds = (Bounds)(&obj29);
																	text = (string)obj22;
																	// not recovered: Method not found @1E8AC94
																	MeshFilter meshFilter = default;
																	bool flag20 = (object)meshFilter == null;
																	obj4 = 0;
																	flag2 = false;
																	if (!flag20)
																	{
																		// not recovered: Unmanaged memory load: [3CD4950]
																		object obj30 = 0;
																		meshFilter.sharedMesh = mesh;
																		// not recovered: Method not found @1E8AC94
																		Material material2;
																		if ((bool)this.material)
																		{
																			// not recovered: Unmanaged memory load: [3CD4810]
																			object obj31 = 0;
																			Material material = new Material(this.material);
																			material2 = material;
																			flag2 = false;
																		}
																		else
																		{
																			// not recovered: Unmanaged memory load: [3CD7698]
																			object obj32 = 0;
																			Shader shader = Shader.Find((string)obj32);
																			// not recovered: Unmanaged memory load: [3CD4810]
																			object obj33 = 0;
																			Material material3 = new Material(shader);
																			material2 = material3;
																			flag2 = false;
																		}
																		object obj34 = this + 112;
																		obj34 = material2;
																		// not recovered: Method not found @1833880
																		Texture2D texture2D = _0024XMHSui();
																		bool flag21 = obj34 == null;
																		obj4 = 0;
																		text = (string)(object)material2;
																		if (!flag21)
																		{
																			((Material)obj34).mainTexture = texture2D;
																			bool flag22 = obj34 == null;
																			obj4 = 0;
																			flag2 = false;
																			text = (string)(object)texture2D;
																			if (!flag22)
																			{
																				// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+58]
																				num = 0.0;
																				// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+5C]
																				obj28 = 0;
																				// not recovered: Unmanaged memory load: [this @ X0 (RedDot)+54]
																				obj6 = 0;
																				((Material)obj34).color = color;
																				Renderer renderer = default;
																				bool flag23 = (object)renderer == null;
																				vector = (Vector3)color;
																				obj4 = 0;
																				flag2 = false;
																				text = null;
																				if (!flag23)
																				{
																					renderer.sharedMaterial = (Material)obj34;
																					renderer.shadowCastingMode = ShadowCastingMode.Off;
																					renderer.receiveShadows = false;
																					return;
																				}
																			}
																		}
																	}
																	goto IL_0970;
																}
																object obj35 = 10653696 + 1401;
																object obj36 = 10645504 + 675;
																// not recovered: Method not found @1833D84
															}
															else
															{
																object obj37 = 10809344 + 1;
																// not recovered: Method not found @1833D88
															}
															throw new ArgumentNullException();
														}
													}
												}
											}
										}
									}
								}
							}
							goto IL_097e;
						}
					}
				}
			}
		}
		goto IL_0970;
		IL_0970:
		NullReferenceException ex = new NullReferenceException();
		goto IL_097e;
		IL_097e:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600101F")]
	[Address(RVA = "0x1A05828", Offset = "0x1A01828", Length = "0x41C")]
	private static Texture2D _0024XMHSui()
	{
		// not recovered: Unmanaged memory load: [3CD76B0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X8_v3+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v90 @ X8_v31+98]
			return (Texture2D)0;
		}
		// not recovered: Unmanaged memory load: [3CD6118]
		object obj5 = 0;
		Texture2D texture2D = new Texture2D(128, 128, TextureFormat.Alpha8, mipChain: false);
		if ((object)texture2D != null)
		{
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.filterMode = FilterMode.Bilinear;
			// not recovered: Unmanaged memory load: [3CD6120]
			object obj6 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Color32[] array = default;
			object obj7 = array + 32;
			object obj8 = 0;
			object obj9 = 0;
			Color32[] array2 = array;
			object obj21 = default;
			while (true)
			{
				double num = (double)obj8 + 0.5;
				double num2 = num * 60.0;
				double num3 = num2 + num2;
				double num4 = num3 + -1.0;
				double num5 = num4;
				// not recovered: Unmanaged memory load: [A1DF20]
				double num6 = num5 - 0.0;
				bool flag = num6 < 0.0;
				bool flag2 = num6 == 0.0;
				// not recovered: Unmanaged memory load: [A1DF20]
				object obj10 = num4 ^ 0;
				object obj11 = num4 ^ num6;
				object obj12 = obj10 & obj11;
				bool flag3 = (nint)obj12 < 0;
				double num7 = num4 * num4;
				bool flag4 = flag == flag3;
				object obj13 = !flag2;
				object obj14 = flag4 & obj13;
				object obj15 = ~obj14;
				bool flag5;
				if (obj15 == null)
				{
					double num8 = num4;
					// not recovered: Unmanaged memory load: [A1DA20]
					double num9 = num8 - 0.0;
					flag5 = num9 < 0.0;
				}
				else
				{
					flag5 = false;
				}
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj16 = !flag5;
				double num10 = ((obj16 != null) ? 0.0 : 1.0);
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [A1DC24]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [A1D764]
				object obj19 = 0;
				object obj54;
				while (true)
				{
					double num11 = (double)obj17 + 0.5;
					double num12 = num11 * 60.0;
					double num13 = num12 + num12;
					double num14 = num13 + -1.0;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					object obj20 = obj21;
					// not recovered: Unmanaged memory load: [A1DA20]
					object obj22 = obj20 + 0;
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					double num15 = num7;
					// not recovered: Unmanaged memory load: [A1D8D8]
					double num16 = num15 + 0.0;
					double num17 = num16 * 3263168512.0;
					double num18 = num17 + 1.0;
					bool flag6 = num18 < 0.0;
					double num19 = 0.0;
					if (!flag6)
					{
						bool flag7 = !(num18 > 1.0);
						num19 = num18;
						if (!flag7)
						{
							num19 = 1.0;
						}
					}
					object obj23 = obj21;
					// not recovered: Unmanaged memory load: [A1DE18]
					object obj24 = obj23 + 0;
					object obj25 = obj24 * 3263168512L;
					double num20 = (double)obj25 + 1.0;
					bool flag8 = num20 < 0.0;
					double num21 = 0.0;
					if (!flag8)
					{
						bool flag9 = !(num20 > 1.0);
						num21 = num20;
						if (!flag9)
						{
							num21 = 1.0;
						}
					}
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					double num22 = num20;
					// not recovered: Unmanaged memory load: [A1DFE8]
					double num23 = num22 - 0.0;
					bool flag10 = num23 < 0.0;
					object obj26 = !flag10;
					object obj27 = ~obj26;
					double num24 = ((obj27 != null) ? num10 : 0.0);
					double num25 = num4 - (double)obj19;
					bool flag11 = num25 < 0.0;
					bool flag12 = num25 == 0.0;
					object obj28 = num4 ^ obj19;
					object obj29 = num4 ^ num25;
					object obj30 = obj28 & obj29;
					bool flag13 = (nint)obj30 < 0;
					bool flag14 = flag11 == flag13;
					object obj31 = !flag12;
					object obj32 = flag14 & obj31;
					object obj33 = ~obj32;
					bool flag15;
					if (obj33 == null)
					{
						double num26 = num4 - (double)obj18;
						flag15 = num26 < 0.0;
					}
					else
					{
						flag15 = false;
					}
					object obj34 = !flag15;
					bool flag16;
					if (obj34 == null)
					{
						double num27 = num20;
						// not recovered: Unmanaged memory load: [A1DFE8]
						double num28 = num27 - 0.0;
						flag16 = num28 < 0.0;
					}
					else
					{
						flag16 = false;
					}
					object obj35 = !flag16;
					object obj36 = ~obj35;
					double num29 = ((obj36 != null) ? 1.0 : num24);
					// not recovered: Unmanaged memory load: [A1DA20]
					nint num30 = 0;
					// not recovered: Unmanaged memory load: [A1DFE8]
					bool flag17 = num30 >= 0;
					// not recovered: Unmanaged memory load: [A1DA20]
					object obj37 = 0;
					if (!flag17)
					{
						double num31 = num14;
						// not recovered: Unmanaged memory load: [A1DF20]
						double num32 = num31 - 0.0;
						bool flag18 = num32 < 0.0;
						bool flag19 = num32 == 0.0;
						// not recovered: Unmanaged memory load: [A1DF20]
						object obj38 = num14 ^ 0;
						object obj39 = num14 ^ num32;
						object obj40 = obj38 & obj39;
						bool flag20 = (nint)obj40 < 0;
						bool flag21 = flag18 == flag20;
						object obj41 = !flag19;
						object obj42 = flag21 & obj41;
						object obj43 = ~obj42;
						bool flag22;
						if (obj43 == null)
						{
							double num33 = num14;
							// not recovered: Unmanaged memory load: [A1DA20]
							double num34 = num33 - 0.0;
							flag22 = num34 < 0.0;
						}
						else
						{
							flag22 = false;
						}
						bool flag23;
						bool flag24;
						bool flag25;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18))
						{
							double num35 = num14 - (double)obj19;
							flag23 = num35 < 0.0;
							flag24 = num35 == 0.0;
							object obj44 = num14 ^ obj19;
							object obj45 = num14 ^ num35;
							object obj46 = obj44 & obj45;
							flag25 = (nint)obj46 < 0;
						}
						else
						{
							flag25 = false;
							flag24 = true;
							flag23 = false;
						}
						bool flag26 = flag23 == flag25;
						object obj47 = !flag24;
						object obj48 = flag26 & obj47;
						object obj49 = obj48 | flag22;
						bool flag27 = obj49 == null;
						object obj50 = !flag27;
						object obj51 = ~obj50;
						if (obj51 == null)
						{
							// not recovered: Unmanaged memory load: [A1DA20]
							obj37 = 0;
							num29 = 1.0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DA20]
							obj37 = 0;
						}
					}
					// not recovered: Unmanaged memory load: [A1DFE0]
					object obj52 = obj22 / 0;
					object obj53 = obj52 * obj52;
					obj54 = 0 - obj53;
					// not recovered: Method not found @3AE3DA0
					object obj55 = obj21;
					// not recovered: Unmanaged memory load: [A1D9F8]
					object obj56 = obj55 / 0;
					object obj57 = obj56 * obj56;
					object obj58 = 0 - obj57;
					// not recovered: Method not found @3AE3DA0
					double num36 = num19 - num21;
					bool flag28 = num36 < 0.0;
					bool flag29 = num36 == 0.0;
					object obj59 = num19 ^ num21;
					object obj60 = num19 ^ num36;
					object obj61 = obj59 & obj60;
					bool flag30 = (nint)obj61 < 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj62 = obj58 * 0;
					bool flag31 = flag28 == flag30;
					object obj63 = !flag29;
					object obj64 = flag31 & obj63;
					object obj65 = ~obj64;
					double num37 = ((obj65 != null) ? num21 : num19);
					double num38 = (double)obj54 * 0.25;
					double num39 = num37 - num29;
					bool flag32 = num39 < 0.0;
					bool flag33 = num39 == 0.0;
					object obj66 = num37 ^ num29;
					object obj67 = num37 ^ num39;
					object obj68 = obj66 & obj67;
					bool flag34 = (nint)obj68 < 0;
					double num40 = (double)obj62 + num38;
					bool flag35 = flag32 == flag34;
					object obj69 = !flag33;
					object obj70 = flag35 & obj69;
					object obj71 = ~obj70;
					if (obj71 != null)
					{
						num37 = num29;
					}
					double num41 = num40 + num37;
					bool flag36 = num41 < 0.0;
					double num42 = 0.0;
					if (!flag36)
					{
						bool flag37 = !(num41 > 1.0);
						num42 = num41;
						if (!flag37)
						{
							num42 = 1.0;
						}
					}
					if (array == null)
					{
						break;
					}
					object obj72 = obj9 + obj17;
					bool flag38 = (nint)obj72 < array.Length;
					object obj73 = !flag38;
					if (obj73 == null)
					{
						double num43 = num42 * 1132396544.0;
						object obj74 = 0xFFFFFF | num43;
						obj17++;
						bool flag39 = (nint)obj17 != 128;
						obj21 = obj54;
						// not recovered: Unmanaged memory load: [A1DC24]
						obj18 = 0;
						// not recovered: Unmanaged memory load: [A1D764]
						obj19 = 0;
						if (flag39)
						{
							continue;
						}
						goto IL_055e;
					}
					goto IL_0627;
				}
				break;
				IL_055e:
				obj8++;
				obj9 += 128;
				obj7 += 512;
				bool flag40 = (nint)obj8 != 128;
				obj21 = obj54;
				if (!flag40)
				{
					texture2D.SetPixels32(array);
					texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
					object obj75 = obj;
					// not recovered: Unmanaged memory load: [v940 @ X8_v26+98]
					object obj76 = 0;
					obj76 = texture2D;
					object obj77 = obj;
					// not recovered: Method not found @1833880
					return texture2D;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0627;
		IL_0627:
		return (Texture2D)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001020")]
	[Address(RVA = "0x1A05C44", Offset = "0x1A01C44", Length = "0xA4")]
	private void OnDestroy()
	{
		if ((bool)_0024vIRzzz)
		{
			GameObject obj = _0024vIRzzz.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		if ((bool)_0024dCpMkJ)
		{
			UnityEngine.Object.Destroy(_0024dCpMkJ);
		}
	}

	[Token(Token = "0x6001021")]
	[Address(RVA = "0x1A05CE8", Offset = "0x1A01CE8", Length = "0x28")]
	public RedDot()
	{
		// not recovered: Unmanaged memory load: [A1CA90]
		windowSize = (Vector2)0;
		// not recovered: Unmanaged memory load: [A1E110]
		zero = 0f;
		// not recovered: Unmanaged memory load: [A20E00]
		color = (Color)0;
		base._002Ector();
	}
}
