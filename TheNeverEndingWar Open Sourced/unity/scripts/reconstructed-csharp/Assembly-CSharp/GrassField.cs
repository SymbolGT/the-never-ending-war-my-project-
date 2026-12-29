using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[Token(Token = "0x2000014")]
public class GrassField : MonoBehaviour
{
	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x20")]
	public Material material;

	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x28")]
	public float tile;

	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x2C")]
	public float reach;

	[Token(Token = "0x4000147")]
	[FieldOffset(Offset = "0x30")]
	public float reachOnHeadset;

	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x34")]
	public int tufts;

	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x38")]
	public int tuftsOnHeadset;

	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x3C")]
	public Vector2 size;

	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x44")]
	public Vector4 area;

	[Token(Token = "0x400014C")]
	private static readonly int _0024ioUPWh;

	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0x58")]
	private Mesh _0024lPrlJC;

	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x60")]
	private int _0024WCUCuK;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x68")]
	private readonly Matrix4x4[] _0024OYIfeH;

	[Token(Token = "0x17000014")]
	private static bool _0024ZMneaX
	{
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x1939F18", Offset = "0x1935F18", Length = "0x5C")]
		get
		{
			RuntimePlatform platform = Application.platform;
			object obj = platform - 11;
			return obj == null;
		}
	}

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1939F74", Offset = "0x1935F74", Length = "0xFC")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4DE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DF0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4DF8]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object a = 0;
		Camera.CameraCallback b = new Camera.CameraCallback(this, (IntPtr)obj3);
		Delegate obj5 = Delegate.Combine((Delegate)a, b);
		if ((object)obj5 != null)
		{
			if (obj5 == obj2)
			{
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v114 @ X9_v8+98]
				object obj7 = 0;
				obj7 = obj5;
				if (obj5 == obj2)
				{
					goto IL_011b;
				}
			}
			throw new InvalidCastException();
		}
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v112 @ X9_v4+98]
		object obj9 = 0;
		obj9 = 0;
		goto IL_011b;
		IL_011b:
		object obj10 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x193A070", Offset = "0x1936070", Length = "0x150")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4DE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DF0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4DF8]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object source = 0;
		Camera.CameraCallback value = new Camera.CameraCallback(this, (IntPtr)obj3);
		Delegate obj5 = Delegate.Remove((Delegate)source, value);
		if ((object)obj5 != null)
		{
			if (obj5 == obj2)
			{
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v117 @ X9_v8+98]
				object obj7 = 0;
				obj7 = obj5;
				if (obj5 == obj2)
				{
					goto IL_0167;
				}
			}
			throw new InvalidCastException();
		}
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v115 @ X9_v4+98]
		object obj9 = 0;
		obj9 = 0;
		goto IL_0167;
		IL_0167:
		object obj10 = obj;
		// not recovered: Method not found @1833880
		object obj11 = this + 88;
		if ((bool)(UnityEngine.Object)obj11)
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)obj11);
		}
		obj11 = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x193A1C0", Offset = "0x19361C0", Length = "0x600")]
	private unsafe void _0024aBGFKP(int _1)
	{
		object obj = this + 88;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4E08]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4E10]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj)
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)obj);
		}
		System.Random random = new System.Random(5);
		int num = _1 << 3;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = _1 + _1;
		object obj8 = obj7 << 2;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Vector3[] array = default;
		Vector2[] array2 = default;
		Vector4[] array3 = default;
		int[] array4 = default;
		if (_1 >= 1)
		{
			object obj9 = array + 32;
			object obj10 = array2 + 36;
			object obj11 = array3 + 40;
			object obj13 = default;
			object obj12 = obj13;
			double num3 = default;
			double num2 = num3;
			double num5 = default;
			double num4 = num5;
			double num7 = default;
			double num6 = num7;
			double num9 = default;
			double num8 = num9;
			double num11 = default;
			double num10 = num11;
			double num13 = default;
			double num12 = num13;
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [A1DA44]
			object obj15 = 0;
			object obj16 = 0;
			object obj30 = default;
			object obj32 = default;
			object obj33 = default;
			object obj36 = default;
			object obj48 = default;
			bool flag12;
			do
			{
				nint num14 = (nint)random;
				// not recovered: Indirect call: [v529 @ X8_v29 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num15 = (nint)random;
				// not recovered: Indirect call: [v534 @ X8_v30 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num16 = (nint)random;
				// not recovered: Indirect call: [v539 @ X8_v31 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num17 = (nint)random;
				// not recovered: Indirect call: [v510 @ X8_v32 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				object obj17 = obj14 * 12;
				object obj18 = obj9 + obj17;
				object obj19 = obj16 + obj16;
				object obj20 = obj16 << 3;
				double num18 = (double)obj15 * 0.5;
				object obj21 = obj10 + obj14;
				double num19 = (double)obj15 + -0.5;
				num11 = (double)obj15 + -0.5;
				object obj22 = obj11 + obj14;
				object obj23 = obj19 << 2;
				double num20 = (double)obj15;
				// not recovered: Unmanaged memory load: [A1DE50]
				double num21 = num20 * 0.0;
				num5 = num19 * (double)tile;
				double num22 = (double)tile * num11;
				double num23 = num18 + 0.75;
				object obj24 = 0;
				num7 = num21;
				// not recovered: Unmanaged memory load: [A1DE50]
				num9 = 0.0;
				object obj25 = obj14;
				object obj35;
				do
				{
					object obj26 = obj24;
					// not recovered: Unmanaged memory load: [A1DA44]
					object obj27 = obj26 * 0;
					double num24 = num21 + (double)obj27;
					// not recovered: Method not found @3AE3E00
					object obj28 = obj20 + obj24;
					object obj29 = obj30 * size;
					object obj31 = obj32 * obj33;
					object obj34 = obj31 * 63;
					double num25 = (double)obj29 * 0.5;
					obj35 = obj34 * obj36;
					num13 = num23 * num25;
					object obj37 = obj18;
					object obj38 = obj21;
					object obj39 = obj22;
					object obj40 = 0;
					object obj69;
					while (true)
					{
						object obj41 = obj25 + obj40;
						bool flag = (nint)obj41 < array.Length;
						object obj42 = !flag;
						if (obj42 == null)
						{
							object obj43 = obj40 & 1;
							bool flag2 = obj43 == null;
							object obj44 = !flag2;
							double num26 = ((obj44 != null) ? 1.0 : (-1.0));
							bool flag3 = (nint)obj40 < 2;
							object obj45 = !flag3;
							object obj46 = ~obj45;
							object obj47 = ~obj46;
							double num27 = ((obj47 != null) ? 1.0 : 0.0);
							obj12 = obj35 * obj48;
							double num28 = num13 * num26;
							num2 = num5 + (double)obj12;
							num9 = num22 + num28;
							obj37 = num2;
							bool flag4 = (nint)obj41 < array2.Length;
							object obj49 = !flag4;
							if (obj49 == null)
							{
								double num29 = num26;
								// not recovered: Unmanaged memory load: [A1DA00]
								double num30 = num29 * 0.0;
								double num31 = num27;
								// not recovered: Unmanaged memory load: [A1DC24]
								double num32 = num31 * 0.0;
								num11 = num30 + 0.5;
								double num33 = num32;
								// not recovered: Unmanaged memory load: [A1DBB4]
								num7 = num33 + 0.0;
								obj38 = num7;
								bool flag5 = (nint)obj41 < array3.Length;
								object obj50 = !flag5;
								if (obj50 == null)
								{
									obj40++;
									obj37 += 12;
									obj38 += 8;
									obj39 = 0;
									obj39 += 16;
									if ((nint)obj40 != 4)
									{
										continue;
									}
									object obj51 = obj24 * 6;
									object obj52 = obj23 + obj51;
									bool flag6 = (nint)obj52 < array4.Length;
									object obj53 = !flag6;
									if (obj53 == null)
									{
										object obj54 = (object)array4 + obj52;
										object obj55 = obj52 | 1;
										bool flag7 = (nint)obj55 < array4.Length;
										object obj56 = !flag7;
										if (obj56 == null)
										{
											object obj57 = (object)array4 + obj55;
											object obj58 = obj28 | 2;
											object obj59 = obj52 + 2;
											bool flag8 = (nint)obj59 < array4.Length;
											object obj60 = !flag8;
											if (obj60 == null)
											{
												object obj61 = (object)array4 + obj59;
												object obj62 = obj28 | 1;
												object obj63 = obj52 + 3;
												bool flag9 = (nint)obj63 < array4.Length;
												object obj64 = !flag9;
												if (obj64 == null)
												{
													object obj65 = (object)array4 + obj63;
													object obj66 = obj52 + 4;
													bool flag10 = (nint)obj66 < array4.Length;
													object obj67 = !flag10;
													if (obj67 == null)
													{
														object obj68 = (object)array4 + obj66;
														obj69 = obj52 + 5;
														bool flag11 = (nint)obj69 < array4.Length;
														object obj70 = !flag11;
														if (obj70 == null)
														{
															break;
														}
													}
												}
											}
										}
									}
								}
							}
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						throw new NullReferenceException();
					}
					object obj71 = (object)array4 + obj69;
					obj24++;
					object obj72 = obj28 | 3;
					obj18 += 48;
					obj21 += 32;
					obj22 += 64;
					obj25 += 4;
				}
				while ((nint)obj24 != 2);
				obj16++;
				obj14 += 8;
				flag12 = (nint)obj16 != _1;
				num4 = num5;
				num6 = num7;
				num8 = num9;
				num10 = num11;
				num12 = num13;
				obj15 = obj35;
			}
			while (flag12);
		}
		// not recovered: Unmanaged memory load: [3CD4B38]
		object obj73 = 0;
		Mesh mesh = new Mesh();
		// not recovered: Unmanaged memory load: [3CD4E18]
		object obj74 = 0;
		mesh.name = (string)obj74;
		mesh.hideFlags = HideFlags.DontSave;
		obj = mesh;
		// not recovered: Method not found @1833880
		((Mesh)obj).vertices = array;
		((Mesh)obj).uv = array2;
		((Mesh)obj).SetUVs(1, array3);
		((Mesh)obj).triangles = array4;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj75 = default;
		((Mesh)obj).bounds = (Bounds)(&obj75);
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x193A7C0", Offset = "0x19367C0", Length = "0x480")]
	private unsafe void _0024yrYXJT(Camera _1)
	{
		if (!this.material)
		{
			return;
		}
		object obj2;
		object obj6 = default;
		object obj7 = default;
		float num12 = default;
		object obj9;
		if ((object)_1 != null)
		{
			CameraType cameraType = _1.cameraType;
			if (cameraType == CameraType.Preview)
			{
				return;
			}
			bool orthographic = _1.orthographic;
			bool flag = !orthographic;
			object obj = !flag;
			if (obj != null)
			{
				return;
			}
			Transform transform = _1.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				// not recovered: Unmanaged memory load: [3CD4E28]
				obj2 = 0;
				bool flag2 = _0024ZMneaX;
				bool flag3 = !flag2;
				object obj3 = !flag3;
				object obj4 = ~obj3;
				if (obj4 == null)
				{
					object obj5 = 48;
				}
				else
				{
					object obj5 = 44;
				}
				float num = (float)area;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
				float num2 = num - 0f;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
				{
					return;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+48]
				float num3 = 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
				float num4 = num3 - 0f;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4))
				{
					return;
				}
				float num5 = (float)area;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+4C]
				float num6 = num5 + 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
				float num7 = 0f + num6;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7))
				{
					return;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+50]
				float num8 = 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+48]
				float num9 = 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+50]
				float num10 = num9 + 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
				float num11 = 0f + num10;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num11) || num12 > 1.1190927E+09f)
				{
					return;
				}
				bool flag4 = _0024ZMneaX;
				bool flag5 = !flag4;
				object obj8 = !flag5;
				obj9 = ~obj8;
				if (obj9 == null)
				{
					object obj10 = 56;
				}
				else
				{
					object obj10 = 52;
				}
				if ((bool)_0024lPrlJC)
				{
					int num13 = _0024WCUCuK;
					// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v719 @ X8_v12]
					if ((nint)num13 == 0)
					{
						goto IL_02e9;
					}
				}
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v719 @ X8_v12]
				_0024aBGFKP(0);
				goto IL_02e9;
			}
		}
		goto IL_089a;
		IL_08a8:
		throw new IndexOutOfRangeException();
		IL_089a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08a8;
		IL_02e9:
		if ((object)this.material != null)
		{
			object obj11 = obj2;
			// not recovered: Unmanaged memory load: [v747 @ X8_v14+98]
			object obj12 = 0;
			Material material = this.material;
			// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
			material.SetFloat((int)obj12, 0f);
			Transform transform2 = _1.transform;
			bool flag6 = (object)transform2 == null;
			if (!flag6)
			{
				Vector3 forward = transform2.forward;
				float num14 = (float)obj6 / tile;
				// not recovered: Method not found @194AB70
				float num15 = (float)obj7 / tile;
				// not recovered: Method not found @194AB70
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
				float num16 = 0f / tile;
				// not recovered: Method not found @194AC38
				object obj14 = default;
				Matrix4x4 matrix4x = default;
				object obj13 = obj14 - matrix4x;
				object obj15 = matrix4x + obj14;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
				{
					return;
				}
				object obj17 = default;
				object obj16 = obj17 + obj17;
				object obj18 = matrix4x + matrix4x;
				object obj19 = obj17 - matrix4x;
				object obj20 = matrix4x + obj17;
				object obj21 = obj16 - obj18;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj22 = 0;
				object obj23 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+4C]
				float num17 = 0f;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num18 = 0f;
				float num19 = num12;
				object obj24 = 0;
				object obj25 = obj21;
				int num20 = 0;
				Matrix4x4[] array = default;
				Vector3 euler = default;
				Vector3 pos = default;
				Quaternion q = default;
				Vector3 s = default;
				float num35 = default;
				float num36 = default;
				while (true)
				{
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
					{
						array = array;
						object obj26 = obj19;
						object obj27 = obj21;
						object obj28 = obj23;
						object obj29 = obj9;
						object obj30 = obj24;
						Matrix4x4 matrix4x2 = matrix4x;
						bool flag7 = flag6;
						int num21 = num20;
						while (true)
						{
							num18 = tile;
							Vector3 vector = (Vector3)(tile * obj13);
							num19 = tile * (float)obj26;
							float num8 = (float)vector - (float)obj6;
							num17 = num19 - (float)obj7;
							float num22 = num8 * num8;
							float num23 = num17 * num17;
							float num24 = num22 + num23;
							float num25 = tile;
							// not recovered: Unmanaged memory load: [A1DF48]
							float num26 = num25 * 0f;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
							float num27 = 0f + num26;
							if (!(num24 > num27))
							{
								array = _0024OYIfeH;
								flag7 = _0024OYIfeH == null;
								if (flag7)
								{
									break;
								}
								obj25 = array.Length;
								if (num21 < array.Length)
								{
									float num28 = num18;
									// not recovered: Unmanaged memory load: [A1DCE0]
									num18 = num28 * 0f;
									// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+v357 @ X8_v9]
									float num29 = 0f * num8;
									// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+4C]
									float num30 = 0f * num17;
									float num31 = num24 - num18;
									bool flag8 = num31 < 0f;
									bool flag9 = num31 == 0f;
									object obj31 = num24 ^ num18;
									object obj32 = num24 ^ num31;
									object obj33 = obj31 & obj32;
									bool flag10 = (nint)obj33 < 0;
									num8 = num29 + num30;
									double num32 = (double)num24 * -0.25;
									bool flag11 = flag8 == flag10;
									object obj34 = !flag9;
									object obj35 = flag11 & obj34;
									obj29 = ~obj35;
									bool flag12;
									if (obj29 == null)
									{
										float num33 = num8 - (float)num32;
										flag12 = num33 < 0f;
									}
									else
									{
										flag12 = false;
									}
									// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+4C]
									num27 = 0f;
									num17 = (float)num32;
									if (!flag12)
									{
										object obj36 = obj27 ^ obj13;
										object obj37 = obj36 & 3;
										object obj38 = obj37 * 1119092736;
										// not recovered: Unmanaged memory load: [A1DFD0]
										Quaternion quaternion = (Quaternion)(obj38 * 0);
										Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
										object obj39 = obj22;
										// not recovered: Unmanaged memory load: [v999 @ X8_v30+98]
										object obj40 = 0;
										matrix4x2 = Matrix4x4.Internal_TRS(in pos, in q, in s);
										bool flag13 = num21 < array.Length;
										object obj41 = !flag13;
										if (obj41 != null)
										{
											goto IL_08a8;
										}
										int num34 = num21 + 1;
										obj25 = array + num21;
										// not recovered: Unmanaged memory load: [v1001 @ X8_v31+C]
										s = (Vector3)0;
										pos = vector;
										q = quaternion;
										// not recovered: Unmanaged memory load: [this @ X0 (GrassField)+4C]
										num27 = 0f;
										obj28 = (object)(&s);
										num8 = num35;
										num17 = (float)euler;
										num18 = num36;
										obj30 = (object)(&q);
										num21 = num34;
									}
								}
							}
							object obj42 = obj26 + 1;
							object obj43 = obj27 + 3;
							bool flag14 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj42) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20);
							obj23 = obj28;
							obj9 = obj29;
							obj24 = obj30;
							matrix4x = matrix4x2;
							flag6 = flag7;
							num20 = num21;
							obj26 = obj42;
							obj27 = obj43;
							if (flag14)
							{
								continue;
							}
							goto IL_07d1;
						}
						break;
					}
					goto IL_07d1;
					IL_07d1:
					obj13++;
					bool flag15 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
					obj25 = obj15;
					if (flag15)
					{
						continue;
					}
					if (num20 >= 1)
					{
						GameObject gameObject = base.gameObject;
						if ((object)gameObject == null)
						{
							break;
						}
						int layer = gameObject.layer;
						Graphics.DrawMeshInstanced(_0024lPrlJC, 0, this.material, _0024OYIfeH, num20, null, ShadowCastingMode.Off, receiveShadows: false, layer, _1, LightProbeUsage.Off);
					}
					return;
				}
			}
		}
		goto IL_089a;
	}

	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x193AC40", Offset = "0x1936C40", Length = "0x90")]
	public GrassField()
	{
		// not recovered: Unmanaged memory load: [3CD4E30]
		object obj = 0;
		reachOnHeadset = 17f;
		// not recovered: Unmanaged memory load: [A1D250]
		tile = 0f;
		// not recovered: Unmanaged memory load: [A1F9B0]
		tufts = 0;
		// not recovered: Unmanaged memory load: [A1FFA0]
		area = (Vector4)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 104;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60000B0")]
	[Address(RVA = "0x193ACD0", Offset = "0x1936CD0", Length = "0x68")]
	static GrassField()
	{
		// not recovered: Unmanaged memory load: [3CD4E38]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4E28]
		object obj2 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		obj4 = num;
	}
}
