using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[Token(Token = "0x20001E9")]
public class Rain : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001EA")]
	public class Cover
	{
		[Token(Token = "0x4001472")]
		[FieldOffset(Offset = "0x10")]
		public WarZone zone;

		[Token(Token = "0x4001473")]
		[FieldOffset(Offset = "0x18")]
		public Texture2D heights;

		[Token(Token = "0x4001474")]
		[FieldOffset(Offset = "0x20")]
		public Vector4 area;

		[Token(Token = "0x6001019")]
		[Address(RVA = "0x1A04DE8", Offset = "0x1A00DE8", Length = "0x8")]
		public Cover()
		{
		}
	}

	[Token(Token = "0x4001458")]
	[FieldOffset(Offset = "0x20")]
	public WarZone zone;

	[Token(Token = "0x4001459")]
	[FieldOffset(Offset = "0x28")]
	public Cover[] covers;

	[Token(Token = "0x400145A")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x400145B")]
	[FieldOffset(Offset = "0x38")]
	public float volume;

	[Range(0f, 1f)]
	[Token(Token = "0x400145C")]
	[FieldOffset(Offset = "0x3C")]
	public float shelteredVolume;

	[Token(Token = "0x400145D")]
	[FieldOffset(Offset = "0x40")]
	public float shelteredCutoff;

	[Token(Token = "0x400145E")]
	[FieldOffset(Offset = "0x44")]
	public int drops;

	[Token(Token = "0x400145F")]
	[FieldOffset(Offset = "0x48")]
	public int sheets;

	[Token(Token = "0x4001460")]
	[FieldOffset(Offset = "0x4C")]
	public int splashes;

	[Token(Token = "0x4001461")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 wind;

	[Token(Token = "0x4001462")]
	[FieldOffset(Offset = "0x5C")]
	public float fadeTime;

	[Token(Token = "0x4001463")]
	private static readonly int _0024nXmHnV;

	[Token(Token = "0x4001464")]
	private static readonly int _0024lGBLTs;

	[Token(Token = "0x4001465")]
	private static readonly int _0024pQqBOp;

	[Token(Token = "0x4001466")]
	private static readonly int _0024tKhKjt;

	[Token(Token = "0x4001467")]
	private static readonly int _0024YgXHUV;

	[Token(Token = "0x4001468")]
	[FieldOffset(Offset = "0x60")]
	private Transform _0024ZtotNj;

	[Token(Token = "0x4001469")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024bAqgeZ;

	[Token(Token = "0x400146A")]
	[FieldOffset(Offset = "0x70")]
	private MaterialPropertyBlock _0024KGZJAL;

	[Token(Token = "0x400146B")]
	[FieldOffset(Offset = "0x78")]
	private WarZone _0024FGQeVw;

	[Token(Token = "0x400146C")]
	[FieldOffset(Offset = "0x80")]
	private AudioSource _0024sKuidP;

	[Token(Token = "0x400146D")]
	[FieldOffset(Offset = "0x88")]
	private AudioLowPassFilter _0024PLyezO;

	[Token(Token = "0x400146E")]
	[FieldOffset(Offset = "0x90")]
	private float _0024anyXqY;

	[Token(Token = "0x400146F")]
	[FieldOffset(Offset = "0x94")]
	private float _0024CGRKzA;

	[Token(Token = "0x4001470")]
	[FieldOffset(Offset = "0x98")]
	private float _0024RbCDYO;

	[Token(Token = "0x4001471")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024PSvtlW;

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x1A03C90", Offset = "0x19FFC90", Length = "0x218")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 104;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((Renderer)obj2).enabled = false;
		// not recovered: Unmanaged memory load: [3CD5D98]
		object obj4 = 0;
		((Renderer)obj2).allowOcclusionWhenDynamic = false;
		// not recovered: Method not found @1E45870
		Mesh sharedMesh = _0024WNuynb(drops, sheets, splashes);
		MeshFilter meshFilter = default;
		meshFilter.sharedMesh = sharedMesh;
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj5 = 0;
		// not recovered: Method not found @1E8AC94
		object obj6 = this + 128;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		((AudioSource)obj6).clip = clip;
		_0024sKuidP.loop = true;
		((AudioSource)obj6).playOnAwake = false;
		((AudioSource)obj6).spatialBlend = 0f;
		((AudioSource)obj6).bypassReverbZones = true;
		((AudioSource)obj6).volume = 0f;
		GameObject gameObject2 = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD5200]
		object obj8 = 0;
		// not recovered: Method not found @1E8AC94
		object obj9 = this + 136;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [A1D96C]
		((AudioLowPassFilter)obj11).cutoffFrequency = 0f;
	}

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x1A0430C", Offset = "0x1A0030C", Length = "0x15C")]
	private bool _0024DGNDts(Vector3 _1)
	{
		Vector3 _2 = default;
		WarZone _3;
		if ((bool)zone)
		{
			if ((object)zone == null)
			{
				goto IL_02a2;
			}
			if (zone._0024OuRpsO(_2))
			{
				_3 = zone;
				goto IL_02ef;
			}
		}
		if (Weather._0024RNniif)
		{
			Cover[] array = covers;
			if (covers != null)
			{
				object obj = array.Length;
				if (array.Length >= 1)
				{
					object obj2 = covers + 32;
					object obj3 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						object obj4 = !flag;
						if (obj4 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v82 @ X22_v7+v133 @ X21_v9*8]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v82 @ X22_v7+v133 @ X21_v9*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
								if ((nint)0 == 0)
								{
									goto IL_02a2;
								}
								// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
								if (((Behaviour)0).isActiveAndEnabled)
								{
									// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
									if ((nint)0 == 0)
									{
										goto IL_02a2;
									}
									// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
									bool flag2 = ((WarZone)0)._0024OuRpsO(_2);
									bool flag3 = !flag2;
									object obj6 = !flag3;
									if (obj6 != null)
									{
										goto IL_028d;
									}
								}
							}
							obj = array.Length;
							obj3++;
							if ((nint)obj3 < array.Length)
							{
								continue;
							}
							goto IL_027f;
						}
						goto IL_02a2;
					}
					goto IL_02b0;
				}
			}
		}
		goto IL_027f;
		IL_02a2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02b0;
		IL_02ef:
		_0024GOlEOX(_3);
		return true;
		IL_028d:
		// not recovered: Unmanaged memory load: [v80 @ X23_v8+10]
		_3 = (WarZone)0;
		goto IL_02ef;
		IL_027f:
		return false;
		IL_02b0:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x1A04468", Offset = "0x1A00468", Length = "0x200")]
	private void _0024GOlEOX(WarZone _1)
	{
		object obj = this + 120;
		if ((UnityEngine.Object)obj == _1)
		{
			return;
		}
		_0024FGQeVw = _1;
		// not recovered: Method not found @1833880
		object obj2 = this + 112;
		MaterialPropertyBlock materialPropertyBlock = (MaterialPropertyBlock)obj2;
		bool flag = obj2 == null;
		object obj3 = !flag;
		MaterialPropertyBlock materialPropertyBlock2 = (MaterialPropertyBlock)obj;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4988]
			object obj4 = 0;
			MaterialPropertyBlock materialPropertyBlock3 = new MaterialPropertyBlock();
			obj2 = materialPropertyBlock3;
			// not recovered: Method not found @1833880
			materialPropertyBlock = (MaterialPropertyBlock)obj2;
			bool flag2 = obj2 == null;
			materialPropertyBlock2 = materialPropertyBlock3;
			if (flag2)
			{
				goto IL_0398;
			}
		}
		materialPropertyBlock.Clear();
		Cover[] array = covers;
		if (covers != null)
		{
			object obj5 = array.Length;
			if (array.Length >= 1)
			{
				// not recovered: Unmanaged memory load: [3CD7658]
				object obj6 = 0;
				object obj7 = covers + 32;
				object obj8 = 0;
				object obj9 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
					object obj10 = !flag3;
					if (obj10 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v240 @ X26_v5+v294 @ X24_v6*8]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v240 @ X26_v5+v294 @ X24_v6*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v236 @ X28_v6+10]
						bool flag4 = (UnityEngine.Object)0 != _1;
						bool flag5 = !flag4;
						object obj12 = !flag5;
						if (obj12 == null)
						{
							// not recovered: Unmanaged memory load: [v236 @ X28_v6+18]
							if ((bool)(UnityEngine.Object)0)
							{
								materialPropertyBlock2 = (MaterialPropertyBlock)obj2;
								bool flag6 = obj8 == null;
								object obj13 = !flag6;
								if (obj13 == null)
								{
									obj8 = 1;
								}
								if (materialPropertyBlock2 != null)
								{
									object obj14 = obj6;
									// not recovered: Unmanaged memory load: [v361 @ X8_v13+98]
									object obj15 = 0;
									MaterialPropertyBlock materialPropertyBlock4 = materialPropertyBlock2;
									// not recovered: Unmanaged memory load: [v313 @ X8_v14+C]
									nint num = 0;
									// not recovered: Unmanaged memory load: [v236 @ X28_v6+18]
									materialPropertyBlock4.SetTexture((int)num, (Texture)0);
									if (obj2 != null)
									{
										object obj16 = obj6;
										// not recovered: Unmanaged memory load: [v236 @ X28_v6+28]
										object obj17 = 0;
										// not recovered: Unmanaged memory load: [v236 @ X28_v6+2C]
										object obj18 = 0;
										// not recovered: Unmanaged memory load: [v236 @ X28_v6+24]
										object obj19 = 0;
										// not recovered: Unmanaged memory load: [v363 @ X8_v15+98]
										object obj20 = 0;
										object obj21 = obj2;
										// not recovered: Unmanaged memory load: [v347 @ X8_v16+10]
										nint num2 = 0;
										// not recovered: Unmanaged memory load: [v236 @ X28_v6+20]
										((MaterialPropertyBlock)obj21).SetVector((int)num2, (Vector4)0);
										object obj22 = 0;
										goto IL_0333;
									}
								}
								goto IL_0398;
							}
						}
						goto IL_0333;
					}
					goto IL_0398;
					IL_0333:
					obj5 = array.Length;
					obj9++;
					if ((nint)obj9 < array.Length)
					{
						continue;
					}
					goto IL_0369;
				}
				goto IL_03a6;
			}
		}
		goto IL_0369;
		IL_0369:
		if ((object)_0024bAqgeZ != null)
		{
			_0024bAqgeZ.SetPropertyBlock((MaterialPropertyBlock)obj2);
			return;
		}
		goto IL_0398;
		IL_0398:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03a6;
		IL_03a6:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x1A03EA8", Offset = "0x19FFEA8", Length = "0x464")]
	public unsafe static Mesh _0024WNuynb(int _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD4E10]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj4 = 0;
		object obj5 = _2 + _1;
		object obj6 = obj5 + _3;
		object obj7 = obj6 << 2;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj8 = obj6 + obj6;
		object obj9 = obj8 << 1;
		// not recovered: Unknown call target operand: "SzArrayNew"
		System.Random random = new System.Random(12);
		if ((nint)obj6 < 1)
		{
			goto IL_0554;
		}
		Vector3[] array = default;
		Vector4[] array2 = default;
		Vector3[] array3 = default;
		int[] array4 = default;
		if (random != null)
		{
			object obj10 = array + 40;
			object obj11 = array2 + 44;
			object obj12 = 0;
			object obj13 = 0;
			object obj31 = default;
			while (true)
			{
				object obj14 = obj12 - obj5;
				bool flag = (nint)obj14 < 0;
				object obj15 = obj12 ^ obj5;
				object obj16 = obj12 ^ obj14;
				object obj17 = obj15 & obj16;
				bool flag2 = (nint)obj17 < 0;
				nint num = (nint)random;
				bool flag3 = flag == flag2;
				object obj18 = !flag3;
				object obj19 = ~obj18;
				double num2 = ((obj19 != null) ? 2.0 : 1.0);
				// not recovered: Indirect call: [v397 @ X8_v20 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num3 = (nint)random;
				// not recovered: Indirect call: [v499 @ X8_v21 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num4 = (nint)random;
				// not recovered: Indirect call: [v504 @ X8_v22 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				nint num5 = (nint)random;
				// not recovered: Indirect call: [v359 @ X8_v23 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				object obj20 = obj12 - _1;
				bool flag4 = (nint)obj20 < 0;
				int num6 = obj12 ^ _1;
				object obj21 = obj12 ^ obj20;
				int num7 = num6 & obj21;
				bool flag5 = num7 < 0;
				bool flag6 = flag4 == flag5;
				object obj22 = !flag6;
				object obj23 = ~obj22;
				if (obj23 == null)
				{
					double num8 = 0.0;
				}
				else
				{
					double num8 = num2;
				}
				if (array2 == null)
				{
					break;
				}
				object obj24 = obj13 * 12;
				object obj25 = obj10 + obj24;
				object obj26 = obj11 + obj13;
				object obj27 = obj12 << 2;
				// not recovered: Not implemented instruction: "Instruction BFI not yet implemented."
				object obj28 = 0;
				object obj58;
				while (true)
				{
					object obj29 = obj13 + obj28;
					bool flag7 = (nint)obj29 < array2.Length;
					object obj30 = !flag7;
					if (obj30 == null)
					{
						obj26 = obj31;
						if (array == null)
						{
							break;
						}
						bool flag8 = (nint)obj29 < array.Length;
						object obj32 = !flag8;
						if (obj32 == null)
						{
							bool flag9 = (nint)obj28 == 1;
							obj25 = obj31;
							if (!flag9)
							{
								if ((nint)obj28 == 2)
								{
									double num9 = 1.0;
								}
								else
								{
									double num9 = 0.0;
								}
							}
							else
							{
								obj29 = 1;
								double num9 = 1.0;
							}
							bool flag10 = (nint)obj28 < 1;
							object obj33 = !flag10;
							object obj34 = obj28 - 1;
							bool flag11 = obj34 == null;
							object obj35 = !flag11;
							object obj36 = obj33 & obj35;
							object obj37 = ~obj36;
							if (obj37 == null)
							{
								double num10 = 1.0;
							}
							else
							{
								double num10 = 0.0;
							}
							if (array3 == null)
							{
								break;
							}
							bool flag12 = (nint)obj29 < array3.Length;
							object obj38 = !flag12;
							if (obj38 == null)
							{
								object obj39 = obj29 * 12;
								object obj40 = (object)array3 + obj39;
								obj28++;
								obj25 += 12;
								obj26 += 16;
								if ((nint)obj28 != 4)
								{
									continue;
								}
								if (array4 == null)
								{
									break;
								}
								object obj41 = obj12 + obj12;
								object obj42 = obj41 << 1;
								bool flag13 = (nint)obj42 < array4.Length;
								object obj43 = !flag13;
								if (obj43 == null)
								{
									object obj44 = (object)array4 + obj42;
									object obj45 = obj42 | 1;
									bool flag14 = (nint)obj45 < array4.Length;
									object obj46 = !flag14;
									if (obj46 == null)
									{
										object obj47 = (object)array4 + obj45;
										_ = 1;
										object obj48 = obj42 + 2;
										bool flag15 = (nint)obj48 < array4.Length;
										object obj49 = !flag15;
										if (obj49 == null)
										{
											object obj50 = (object)array4 + obj48;
											object obj51 = obj27 | 2;
											object obj52 = obj42 + 3;
											bool flag16 = (nint)obj52 < array4.Length;
											object obj53 = !flag16;
											if (obj53 == null)
											{
												object obj54 = (object)array4 + obj52;
												object obj55 = obj42 + 4;
												bool flag17 = (nint)obj55 < array4.Length;
												object obj56 = !flag17;
												if (obj56 == null)
												{
													object obj57 = (object)array4 + obj55;
													obj58 = obj42 + 5;
													bool flag18 = (nint)obj58 < array4.Length;
													object obj59 = !flag18;
													if (obj59 == null)
													{
														goto IL_04f9;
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
					break;
				}
				break;
				IL_04f9:
				object obj60 = (object)array4 + obj58;
				obj12++;
				object obj61 = obj27 | 3;
				obj13 += 4;
				if (obj12 != obj6)
				{
					continue;
				}
				goto IL_0554;
			}
		}
		goto IL_0628;
		IL_0628:
		return (Mesh)(object)new NullReferenceException();
		IL_0554:
		// not recovered: Unmanaged memory load: [3CD4B38]
		object obj62 = 0;
		Mesh mesh = new Mesh();
		if ((object)mesh != null)
		{
			// not recovered: Unmanaged memory load: [3CD7660]
			object obj63 = 0;
			mesh.name = (string)obj63;
			mesh.vertices = array;
			mesh.normals = array3;
			mesh.tangents = array2;
			mesh.triangles = array4;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj64 = default;
			mesh.bounds = (Bounds)(&obj64);
			mesh.UploadMeshData(markNoLongerReadable: true);
			return mesh;
		}
		goto IL_0628;
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x1A04668", Offset = "0x1A00668", Length = "0xE8")]
	public static void _0024JoZeoD(Vector3 _1, Vector3 _2, float _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD7658]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v3+98]
		object obj3 = 0;
		Shader.SetGlobalVector((int)obj3, _1);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X8_v6+4]
		Shader.SetGlobalVector(0, _2);
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X8_v8+8]
		Shader.SetGlobalFloat(0, _4);
	}

	[Token(Token = "0x6001015")]
	[Address(RVA = "0x1A04750", Offset = "0x1A00750", Length = "0x260")]
	private void LateUpdate()
	{
		object obj = this + 96;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			Camera main2 = Camera.main;
			Transform transform = main2.transform;
			obj = transform;
			// not recovered: Method not found @1833880
		}
		Vector3 position = ((Transform)obj).position;
		Vector3 _ = default;
		bool flag3 = _0024DGNDts(_);
		float deltaTime = Time.deltaTime;
		bool flag4 = !flag3;
		float num = deltaTime / fadeTime;
		object obj3 = !flag4;
		object obj4 = ~obj3;
		double num2 = ((obj4 != null) ? 0.0 : 1.0);
		double num3 = num2 - (double)_0024anyXqY;
		bool flag5 = num3 < 0.0;
		object obj5 = num3 ^ num3;
		object obj6 = num3 & obj5;
		bool flag6 = (nint)obj6 < 0;
		float num4 = 0f - num;
		bool flag7 = flag5 == flag6;
		object obj7 = !flag7;
		object obj8 = ~obj7;
		float num5 = ((obj8 != null) ? num : num4);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num6 = _0024anyXqY + num5;
		bool flag8 = num4 < num;
		object obj9 = !flag8;
		float num7 = num4 - num;
		bool flag9 = num7 == 0f;
		object obj10 = !flag9;
		object obj11 = obj9 & obj10;
		object obj12 = ~obj11;
		double num8 = ((obj12 != null) ? num2 : ((double)num6));
		double num9 = num8;
		// not recovered: Unmanaged memory load: [A1DBB4]
		double num10 = num9 - 0.0;
		bool flag10 = num10 < 0.0;
		bool flag11 = num10 == 0.0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		object obj13 = num8 ^ 0;
		object obj14 = num8 ^ num10;
		object obj15 = obj13 & obj14;
		bool flag12 = (nint)obj15 < 0;
		_0024anyXqY = (float)num8;
		bool flag13 = flag10 == flag12;
		object obj16 = !flag11;
		object obj17 = flag13 & obj16;
		bool flag14 = (byte)((flag3 & obj17) ? 1 : 0) != 0;
		bool flag15 = _0024bAqgeZ.enabled;
		if (flag14 != flag15)
		{
			_0024bAqgeZ.enabled = flag14;
		}
		if (flag14)
		{
			Vector3 vector = Drones._0024ToTwhx(_0024ZtotNj);
			Transform transform2 = base.transform;
			transform2.position = (Vector3)num8;
			float time = Time.time;
			float num11 = time / 1.1472077E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num12 = num11 * 1.1472077E+09f;
			float num13 = time - num12;
			bool flag16 = num13 < 0f;
			float _2 = 0f;
			if (!flag16)
			{
				bool flag17 = !(num13 > 1.1472077E+09f);
				_2 = num13;
				if (!flag17)
				{
					_2 = 1.1472077E+09f;
				}
			}
			_0024JoZeoD((Vector3)num8, wind, _0024anyXqY, _2);
		}
		_0024lrFMTD();
	}

	[Token(Token = "0x6001016")]
	[Address(RVA = "0x1A049B0", Offset = "0x1A009B0", Length = "0x2C8")]
	private void _0024lrFMTD()
	{
		if (!clip)
		{
			return;
		}
		bool flag = _0024anyXqY < 0f;
		object obj = !flag;
		bool flag2 = _0024anyXqY == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		if (obj3 == null)
		{
			float time = Time.time;
			double num;
			if (time < _0024PSvtlW)
			{
				num = _0024RbCDYO;
			}
			else
			{
				float time2 = Time.time;
				float num2 = time2;
				// not recovered: Unmanaged memory load: [A1DB10]
				float num3 = (_0024PSvtlW = num2 + 0f);
				Vector3 position = _0024ZtotNj.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v379 @ X8_v13+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v352 @ X8_v14+18]
				bool flag3 = Physics.Raycast((Vector3)num3, (Vector3)0, 12f, 1, QueryTriggerInteraction.Ignore);
				bool flag4 = !flag3;
				object obj7 = !flag4;
				object obj8 = ~obj7;
				num = ((obj8 != null) ? 0.0 : 1.0);
				_0024RbCDYO = (float)num;
			}
			float deltaTime = Time.deltaTime;
			double num4 = num - (double)_0024CGRKzA;
			float num5 = deltaTime * 2.5f;
			float num6 = deltaTime * 2.5f;
			float num7 = 0f - num6;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag5 = num4 < 0.0;
			object obj9 = num4 ^ num4;
			object obj10 = num4 & obj9;
			bool flag6 = (nint)obj10 < 0;
			bool flag7 = flag5 == flag6;
			object obj11 = !flag7;
			object obj12 = ~obj11;
			if (obj12 != null)
			{
				num7 = num5;
			}
			bool flag8 = 2.5 < (double)num5;
			object obj13 = !flag8;
			double num8 = 2.5 - (double)num5;
			bool flag9 = num8 == 0.0;
			float num9 = _0024CGRKzA + num7;
			object obj14 = !flag9;
			object obj15 = obj13 & obj14;
			object obj16 = ~obj15;
			float num10 = ((obj16 != null) ? ((float)num) : num9);
			bool flag10 = num10 < 0f;
			_0024CGRKzA = num10;
			double num11 = 0.0;
			if (!flag10)
			{
				bool flag11 = !((double)num10 > 1.0);
				num11 = num10;
				if (!flag11)
				{
					num11 = 1.0;
				}
			}
			float num12 = shelteredVolume - volume;
			double num13 = (double)num12 * num11;
			double num14 = (double)volume + num13;
			float num15 = (float)num14 * _0024anyXqY;
			_0024sKuidP.volume = num15;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			float num16 = shelteredCutoff;
			// not recovered: Unmanaged memory load: [A1DCE8]
			float num17 = num16 + 0f;
			double num18 = (double)_0024CGRKzA - 1.0;
			bool flag12 = num18 < 0.0;
			bool flag13 = num18 == 0.0;
			object obj17 = (double)_0024CGRKzA ^ 1.0;
			object obj18 = (double)_0024CGRKzA ^ num18;
			object obj19 = obj17 & obj18;
			bool flag14 = (nint)obj19 < 0;
			bool flag15 = flag12 == flag14;
			object obj20 = !flag13;
			object obj21 = flag15 & obj20;
			object obj22 = ~obj21;
			double num19 = ((obj22 != null) ? ((double)_0024CGRKzA) : 1.0);
			double num20 = (double)num17 * num19;
			float num21 = (float)num20;
			// not recovered: Unmanaged memory load: [A1D96C]
			float cutoffFrequency = num21 + 0f;
			_0024PLyezO.cutoffFrequency = cutoffFrequency;
			if (!_0024sKuidP.isPlaying)
			{
				float length = clip.length;
				float num22 = length;
				// not recovered: Unmanaged memory load: [A1D790]
				float maxInclusive = num22 * 0f;
				float time3 = UnityEngine.Random.Range(0f, maxInclusive);
				_0024sKuidP.time = time3;
				_0024sKuidP.Play();
			}
		}
		else if (_0024sKuidP.isPlaying)
		{
			_0024sKuidP.Stop();
		}
	}

	[Token(Token = "0x6001017")]
	[Address(RVA = "0x1A04C78", Offset = "0x1A00C78", Length = "0x40")]
	public Rain()
	{
		// not recovered: Unmanaged memory load: [A1C708]
		volume = 0f;
		shelteredCutoff = 1500f;
		// not recovered: Unmanaged memory load: [A1D018]
		drops = 0;
		splashes = 420;
		// not recovered: Unmanaged memory load: [A1F640]
		wind = (Vector3)0;
		base._002Ector();
	}

	[Token(Token = "0x6001018")]
	[Address(RVA = "0x1A04CB8", Offset = "0x1A00CB8", Length = "0x130")]
	static Rain()
	{
		// not recovered: Unmanaged memory load: [3CD7668]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7658]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7670]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7678]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD7680]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD7688]
		object obj6 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj8 = 0;
		obj8 = num;
		int num2 = Shader.PropertyToID((string)obj3);
		object obj9 = obj2;
		// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
		object obj10 = 0;
		int num3 = Shader.PropertyToID((string)obj4);
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+98]
		object obj12 = 0;
		int num4 = Shader.PropertyToID((string)obj5);
		object obj13 = obj2;
		// not recovered: Unmanaged memory load: [v87 @ X8_v9+98]
		object obj14 = 0;
		int num5 = Shader.PropertyToID((string)obj6);
		object obj15 = obj2;
		// not recovered: Unmanaged memory load: [v95 @ X8_v11+98]
		object obj16 = 0;
	}
}
