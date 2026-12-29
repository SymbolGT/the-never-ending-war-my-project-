using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000135")]
public class SunShafts : MonoBehaviour
{
	[Token(Token = "0x4000A6E")]
	[FieldOffset(Offset = "0x20")]
	public Light sun;

	[Token(Token = "0x4000A6F")]
	[FieldOffset(Offset = "0x28")]
	public DayNightAtmosphere atmosphere;

	[Token(Token = "0x4000A70")]
	[FieldOffset(Offset = "0x30")]
	public int count = 7;

	[Token(Token = "0x4000A71")]
	[FieldOffset(Offset = "0x34")]
	public float spread;

	[Token(Token = "0x4000A72")]
	[FieldOffset(Offset = "0x38")]
	public float length;

	[Token(Token = "0x4000A73")]
	[FieldOffset(Offset = "0x3C")]
	public float minWidth;

	[Token(Token = "0x4000A74")]
	[FieldOffset(Offset = "0x40")]
	public float maxWidth;

	[Token(Token = "0x4000A75")]
	[FieldOffset(Offset = "0x44")]
	public Color color;

	[Range(0f, 0.3f)]
	[Token(Token = "0x4000A76")]
	[FieldOffset(Offset = "0x54")]
	public float strength;

	[Token(Token = "0x4000A77")]
	[FieldOffset(Offset = "0x58")]
	public float regrid;

	[Token(Token = "0x4000A78")]
	[FieldOffset(Offset = "0x60")]
	private Transform[] _0024wygwer;

	[Token(Token = "0x4000A79")]
	[FieldOffset(Offset = "0x68")]
	private Renderer[] _0024yqzeca;

	[Token(Token = "0x4000A7A")]
	[FieldOffset(Offset = "0x70")]
	private Vector3[] _0024kMJhRQ;

	[Token(Token = "0x4000A7B")]
	[FieldOffset(Offset = "0x78")]
	private float[] _0024rGBHkm;

	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x80")]
	private MaterialPropertyBlock _0024OJOQuc;

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 _0024TJWXmT;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x94")]
	private bool _0024zHJyyW;

	[Token(Token = "0x4000A7F")]
	[FieldOffset(Offset = "0x98")]
	private float _0024Zbilyy;

	[Token(Token = "0x600088D")]
	[Address(RVA = "0x1B07A18", Offset = "0x1B03A18", Length = "0x580")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Light light = RenderSettings.sun;
			obj = light;
			// not recovered: Method not found @1833880
		}
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB5C0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj5 = 0;
		object obj6 = this + 40;
		bool flag3 = (UnityEngine.Object)obj6;
		bool flag4 = !flag3;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			// not recovered: Unmanaged memory load: [3CDB5B8]
			object obj8 = 0;
			// not recovered: Method not found @1F3A69C
			object obj9 = default;
			obj6 = obj9;
			// not recovered: Method not found @1833880
		}
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj10 = this + 128;
		obj10 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		Shader shader = Shader.Find((string)obj4);
		Material material = new Material(shader);
		Texture2D mainTexture = _0024pZRsDN();
		bool flag5 = (object)material == null;
		bool flag6 = false;
		Shader shader2 = shader;
		IndexOutOfRangeException ex = default;
		if (!flag5)
		{
			// not recovered: Unmanaged memory load: [3CD4D18]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [3CD8560]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [3CD4930]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CD4E00]
			object obj15 = 0;
			material.mainTexture = mainTexture;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj16 = this + 96;
			object obj17 = default;
			obj16 = obj17;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj18 = this + 104;
			object obj19 = default;
			obj18 = obj19;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj20 = this + 112;
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj22 = this + 120;
			object obj23 = default;
			obj22 = obj23;
			// not recovered: Method not found @1833880
			System.Random random = new System.Random(7);
			if (count < 1)
			{
				return;
			}
			object obj24 = 32;
			object obj25 = 0;
			object obj26 = 0;
			flag6 = false;
			UnityEngine.Object obj28 = default;
			Renderer renderer = default;
			Vector3 vector = default;
			while (true)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
				bool flag7 = (object)gameObject == null;
				shader2 = null;
				if (flag7)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD48E0]
				object obj27 = 0;
				// not recovered: Method not found @1E8AD04
				UnityEngine.Object.Destroy(obj28);
				// not recovered: Unmanaged memory load: [3CDB5C8]
				object obj29 = 0;
				gameObject.name = (string)obj29;
				gameObject.layer = 2;
				Transform transform = gameObject.transform;
				Transform transform2 = base.transform;
				bool flag8 = (object)transform == null;
				flag6 = false;
				shader2 = null;
				if (flag8)
				{
					break;
				}
				transform.SetParent(transform2, worldPositionStays: false);
				bool flag9 = random == null;
				object obj30 = 0;
				flag6 = false;
				shader2 = (Shader)(object)transform2;
				if (flag9)
				{
					break;
				}
				nint num = (nint)random;
				// not recovered: Indirect call: [v342 @ X8_v16 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				bool flag10 = vector < (object)0;
				double num2 = 0.0;
				if (!flag10)
				{
					bool flag11 = vector <= (object)1.0;
					num2 = (double)vector;
					if (!flag11)
					{
						num2 = 1.0;
					}
				}
				Transform transform3 = gameObject.transform;
				bool flag12 = (object)transform3 == null;
				obj30 = 0;
				flag6 = false;
				shader2 = null;
				if (flag12)
				{
					break;
				}
				float num3 = maxWidth - minWidth;
				double num4 = length;
				double num5 = (double)num3 * num2;
				vector = (transform3.localScale = (Vector3)((double)minWidth + num5));
				// not recovered: Unmanaged memory load: [3CD48E8]
				object obj31 = 0;
				shader2 = (Shader)obj31;
				// not recovered: Method not found @1E8AD04
				bool flag13 = (object)renderer == null;
				double num6 = 1.0;
				obj30 = 0;
				flag6 = false;
				if (flag13)
				{
					break;
				}
				renderer.sharedMaterial = material;
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				renderer.receiveShadows = false;
				renderer.enabled = false;
				object obj32 = obj16;
				Transform transform4 = gameObject.transform;
				bool flag14 = obj16 == null;
				num6 = 1.0;
				obj30 = 0;
				flag6 = false;
				shader2 = null;
				if (flag14)
				{
					break;
				}
				bool flag15 = (object)transform4 == null;
				Shader shader3 = null;
				if (!flag15)
				{
					object obj33 = obj32;
					// not recovered: Unmanaged memory load: [v453 @ X8_v31+40]
					shader3 = (Shader)0;
					// not recovered: Method not found @1833984
					bool flag16 = ex == null;
					num6 = 1.0;
					obj30 = 0;
					flag6 = false;
					// not recovered: Unmanaged memory load: [v453 @ X8_v31+40]
					shader2 = (Shader)0;
					if (flag16)
					{
						goto IL_0a26;
					}
				}
				object obj34 = obj25;
				// not recovered: Unmanaged memory load: [v349 @ X20_v16+18]
				bool flag17 = (nint)obj34 < 0;
				object obj35 = !flag17;
				num6 = 1.0;
				obj30 = 0;
				flag6 = false;
				shader2 = shader3;
				if (obj35 == null)
				{
					object obj36 = obj16 + obj24;
					// not recovered: Method not found @1833880
					object obj37 = obj18;
					bool flag18 = obj18 == null;
					num6 = 1.0;
					obj30 = 0;
					flag6 = false;
					shader2 = (Shader)(object)transform4;
					if (flag18)
					{
						break;
					}
					object obj38 = obj37;
					// not recovered: Unmanaged memory load: [v454 @ X8_v21+40]
					shader2 = (Shader)0;
					// not recovered: Method not found @1833984
					bool flag19 = ex == null;
					num6 = 1.0;
					obj30 = 0;
					flag6 = false;
					if (flag19)
					{
						goto IL_0a26;
					}
					object obj39 = obj25;
					// not recovered: Unmanaged memory load: [v350 @ X20_v17+18]
					bool flag20 = (nint)obj39 < 0;
					object obj40 = !flag20;
					num6 = 1.0;
					obj30 = 0;
					flag6 = false;
					if (obj40 == null)
					{
						object obj41 = obj18 + obj24;
						// not recovered: Method not found @1833880
						nint num7 = (nint)random;
						Vector3[] array = _0024kMJhRQ;
						// not recovered: Indirect call: [v674 @ X8_v23 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
						nint num8 = (nint)random;
						// not recovered: Unmanaged memory load: [v345 @ X8_v24 (Il2CppClass<System.Random>)+1B8]
						shader2 = (Shader)0;
						// not recovered: Indirect call: [v345 @ X8_v24 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
						bool flag21 = _0024kMJhRQ == null;
						num6 = 1.0;
						obj30 = 0;
						flag6 = false;
						if (flag21)
						{
							break;
						}
						bool flag22 = (nint)obj25 < array.Length;
						object obj42 = !flag22;
						num6 = 1.0;
						obj30 = 0;
						flag6 = false;
						if (obj42 == null)
						{
							num6 = spread;
							object obj43 = (object)_0024kMJhRQ + obj26;
							_ = 0;
							object obj44 = vector + vector;
							object obj45 = vector + vector;
							double num9 = (double)obj44 + -1.0;
							double num10 = (double)obj45 + -1.0;
							num4 = (double)spread * num9;
							vector = (Vector3)((double)spread * num10);
							nint num11 = (nint)random;
							object obj46 = obj22;
							// not recovered: Unmanaged memory load: [v346 @ X8_v27 (Il2CppClass<System.Random>)+1B8]
							shader2 = (Shader)0;
							// not recovered: Indirect call: [v346 @ X8_v27 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
							bool flag23 = obj22 == null;
							obj30 = 0;
							flag6 = false;
							if (flag23)
							{
								break;
							}
							object obj47 = obj25;
							// not recovered: Unmanaged memory load: [v351 @ X20_v18+18]
							bool flag24 = (nint)obj47 < 0;
							object obj48 = !flag24;
							obj30 = 0;
							flag6 = false;
							if (obj48 == null)
							{
								object obj49 = obj22 + obj25;
								obj25++;
								obj24 += 8;
								obj26 += 12;
								vector *= 10.0;
								bool flag25 = (nint)obj25 < count;
								obj30 = 0;
								flag6 = false;
								if (!flag25)
								{
									return;
								}
								continue;
							}
						}
					}
				}
				goto IL_0a18;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0a18;
		IL_0a18:
		ex = new IndexOutOfRangeException();
		goto IL_0a26;
		IL_0a26:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600088E")]
	[Address(RVA = "0x1B07F98", Offset = "0x1B03F98", Length = "0x218")]
	private static Texture2D _0024pZRsDN()
	{
		// not recovered: Unmanaged memory load: [3CD6118]
		object obj = 0;
		Texture2D texture2D = new Texture2D(32, 64, TextureFormat.RGBA32, mipChain: false);
		if ((object)texture2D != null)
		{
			// not recovered: Unmanaged memory load: [3CD6120]
			object obj2 = 0;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Color32[] array = default;
			object obj3 = array + 32;
			object obj4 = 0;
			object obj5 = 0;
			while (true)
			{
				double num = (double)obj4 + 0.5;
				double num2 = num * 1015021568.0;
				double num3 = num2 * 4.0;
				bool flag = num3 < 0.0;
				double num4 = 0.0;
				if (!flag)
				{
					bool flag2 = !(num3 > 1.0);
					num4 = num3;
					if (!flag2)
					{
						num4 = 1.0;
					}
				}
				double num5 = 1.0 - num2;
				double num6 = num5;
				// not recovered: Unmanaged memory load: [A1DF18]
				double num7 = num6 / 0.0;
				bool flag3 = num7 < 0.0;
				double num8 = 0.0;
				if (!flag3)
				{
					bool flag4 = !(num7 > 1.0);
					num8 = num7;
					if (!flag4)
					{
						num8 = 1.0;
					}
				}
				if (array == null)
				{
					break;
				}
				double num9 = num4 + num4;
				double num10 = num8 + num8;
				double num11 = num4 * 3.0;
				double num12 = num8 * 3.0;
				double num13 = num4 * num9;
				double num14 = num8 * num10;
				double num15 = num4 * num11;
				double num16 = num4 * num13;
				double num17 = num8 * num14;
				double num18 = num8 * num12;
				double num19 = num15 - num16;
				double num20 = num18 - num17;
				double num21 = 1.0 - num19;
				double num22 = 1.0 - num20;
				double num23 = num21 * 0.0;
				double num24 = num22 * 0.0;
				double num25 = num19 + num23;
				double num26 = num20 + num24;
				double num27 = num25 * num26;
				object obj6 = 0;
				while (true)
				{
					object obj7 = obj5 + obj6;
					bool flag5 = (nint)obj7 < array.Length;
					object obj8 = !flag5;
					if (obj8 != null)
					{
						break;
					}
					double num28 = (double)obj6 + 0.5;
					double num29 = num28 * 61.0;
					double num30 = num29 + num29;
					double num31 = num30 + -1.0;
					double num32 = num31 * num31;
					double num33 = 1.0 - num32;
					if (num33 < 0.0)
					{
						num33 = 0.0;
					}
					double num34 = num33 * num33;
					double num35 = num34 * 1132396544.0;
					double num36 = num27 * num35;
					object obj9 = num36 & 0xFF;
					object obj10 = obj9 * 16843009;
					obj6++;
					if ((nint)obj6 != 32)
					{
						continue;
					}
					goto IL_02bd;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
				IL_02bd:
				obj4++;
				obj5 += 32;
				obj3 += 128;
				if ((nint)obj4 == 64)
				{
					texture2D.SetPixels32(array);
					texture2D.Apply();
					return texture2D;
				}
			}
		}
		return (Texture2D)(object)new NullReferenceException();
	}

	[Token(Token = "0x600088F")]
	[Address(RVA = "0x1B081B0", Offset = "0x1B041B0", Length = "0x7C0")]
	private void LateUpdate()
	{
		if (_0024wygwer == null || !sun)
		{
			return;
		}
		Camera main = Camera.main;
		bool flag = atmosphere;
		bool flag2 = !flag;
		float num = 0f;
		if (!flag2)
		{
			DayNightAtmosphere dayNightAtmosphere = atmosphere;
			if ((object)atmosphere == null)
			{
				goto IL_0f0a;
			}
			num = dayNightAtmosphere._0024vnTxuA;
		}
		float num2;
		if ((object)sun != null)
		{
			Transform transform = sun.transform;
			if ((object)transform != null)
			{
				Vector3 forward = transform.forward;
				// not recovered: Unmanaged memory load: [A1DD98]
				object obj = default;
				if ((nint)obj <= 0)
				{
					if ((object)sun == null)
					{
						goto IL_0f0a;
					}
					if (sun.enabled)
					{
						num2 = _0024Zbilyy;
						goto IL_0f5e;
					}
				}
				_0024Zbilyy = 0f;
				num2 = 0f;
				num = 0f;
				goto IL_0f5e;
			}
		}
		goto IL_0f0a;
		IL_1244:
		float num4;
		float num5;
		float num3 = num4 * num5;
		double num7;
		float num6 = num4 * (float)num7;
		_0024zHJyyW = true;
		_0024TJWXmT = (Vector3)num3;
		// not recovered: Unmanaged memory load: [A1DBB4]
		int num90 = 0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num8 = 0f;
		goto IL_114f;
		IL_11fa:
		Vector3 vector;
		double num9;
		num7 = (double)vector + num9;
		object obj2 = vector & 1;
		bool flag3 = obj2 == null;
		object obj3 = !flag3;
		if (obj3 == null)
		{
			num7 = (double)vector;
		}
		goto IL_1244;
		IL_0f5e:
		float deltaTime = Time.deltaTime;
		double num10 = (double)num - (double)num2;
		float num11 = deltaTime * 0.5f;
		float num12 = deltaTime * 0.5f;
		float num13 = 0f - num12;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag4 = num10 < 0.0;
		object obj4 = num10 ^ num10;
		object obj5 = num10 & obj4;
		bool flag5 = (nint)obj5 < 0;
		bool flag6 = flag4 == flag5;
		object obj6 = !flag6;
		object obj7 = ~obj6;
		if (obj7 != null)
		{
			num13 = num11;
		}
		bool flag7 = 0.5 < (double)num11;
		object obj8 = !flag7;
		double num14 = 0.5 - (double)num11;
		bool flag8 = num14 == 0.0;
		float num15 = num2 + num13;
		object obj9 = !flag8;
		object obj10 = obj8 & obj9;
		object obj11 = ~obj10;
		if (obj11 != null)
		{
			num15 = num;
		}
		_0024Zbilyy = num15;
		float num16 = num15;
		// not recovered: Unmanaged memory load: [A1DBB4]
		bool flag10;
		if (num16 > 0f)
		{
			bool flag9 = main;
			flag10 = flag9;
		}
		else
		{
			flag10 = false;
		}
		Renderer[] array = _0024yqzeca;
		double num23;
		double num22;
		double num25;
		if (_0024yqzeca != null)
		{
			object obj12 = 0;
			while ((nint)obj12 < array.Length)
			{
				bool flag11 = (nint)obj12 < array.Length;
				object obj13 = !flag11;
				if (obj13 == null)
				{
					object obj14 = (object)array + obj12;
					// not recovered: Unmanaged memory load: [v731 @ X8_v41+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v731 @ X8_v41+20]
						bool flag12 = ((Renderer)0).enabled;
						if (flag10 == flag12)
						{
							goto IL_0313;
						}
						Renderer[] array2 = _0024yqzeca;
						if (_0024yqzeca != null)
						{
							bool flag13 = (nint)obj12 < array2.Length;
							object obj15 = !flag13;
							if (obj15 != null)
							{
								goto IL_0f18;
							}
							object obj16 = (object)_0024yqzeca + obj12;
							// not recovered: Unmanaged memory load: [v733 @ X8_v46+20]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v733 @ X8_v46+20]
								((Renderer)0).enabled = flag10;
								goto IL_0313;
							}
						}
					}
					goto IL_0f0a;
				}
				goto IL_0f18;
				IL_0313:
				array = _0024yqzeca;
				obj12++;
				bool flag14 = _0024yqzeca == null;
				object obj17 = !flag14;
				if (obj17 != null)
				{
					continue;
				}
				goto IL_0f0a;
			}
			if (!flag10)
			{
				_0024zHJyyW = false;
				return;
			}
			if ((object)main != null)
			{
				Transform _ = main.transform;
				Vector3 vector2 = Drones._0024ToTwhx(_);
				if (~(_0024zHJyyW ? 1u : 0u) == 0)
				{
					num4 = regrid;
					float num17 = num15 - (float)_0024TJWXmT;
					double num18 = num10;
					// not recovered: Unmanaged memory load: [this @ X0 (SunShafts)+90]
					double num19 = num18 - 0.0;
					float num20 = num17 * num17;
					double num21 = num19 * num19;
					num6 = num20 + (float)num21;
					num8 = regrid * regrid;
					if (!(num6 > num8))
					{
						num3 = (float)num10;
						goto IL_114f;
					}
				}
				else
				{
					num4 = regrid;
					// not recovered: Unmanaged memory load: [A1DBB4]
					num8 = 0f;
				}
				num5 = num15 / num4;
				// not recovered: Method not found @3AE3D50
				double num24 = default;
				if (num5 < 0f)
				{
					if ((double)num5 == -0.5)
					{
						num22 = -1.0;
						num23 = num24;
						goto IL_116e;
					}
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					num22 = num10;
					num25 = -0.5;
				}
				else
				{
					if ((double)num5 == 0.5)
					{
						num22 = 1.0;
						num23 = num24;
						goto IL_116e;
					}
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					num22 = num10;
					num25 = 0.5;
				}
				goto IL_11c0;
			}
		}
		goto IL_0f0a;
		IL_0f0a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0f18;
		IL_114f:
		Vector3 forward3 = default;
		if ((object)sun != null)
		{
			Transform transform2 = sun.transform;
			if ((object)transform2 != null)
			{
				Vector3 forward2 = transform2.forward;
				Transform[] array3 = _0024wygwer;
				if (_0024wygwer != null)
				{
					float num26 = num6 * num6;
					float num27 = num8 * num8;
					float num28 = num3 * num3;
					Vector3 vector3 = (Vector3)(0f - num6);
					float num29 = num26 + num27;
					object obj18 = 0f - num8;
					Quaternion rotation = (Quaternion)(0f - num3);
					float num30 = num28 + num29;
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [A1DBB4]
					double num31 = 0.0 + -2.0;
					// not recovered: Unmanaged memory load: [3CDB5D0]
					object obj20 = 0;
					float num32 = num3;
					float num33 = num8;
					float num34 = num6;
					double num35 = num10;
					object obj21 = 0;
					Vector3 upwards = default;
					while (true)
					{
						if ((nint)obj21 >= array3.Length)
						{
							return;
						}
						Vector3[] array4 = _0024kMJhRQ;
						if (_0024kMJhRQ == null)
						{
							break;
						}
						bool flag15 = (nint)obj21 < array4.Length;
						object obj22 = !flag15;
						if (obj22 == null)
						{
							object obj23 = obj21 * 12;
							object obj24 = (object)_0024kMJhRQ + obj23;
							double num36 = (double)length * 0.5;
							// not recovered: Unmanaged memory load: [3CD4860]
							object obj25 = 0;
							float num37 = num34 * (float)num36;
							Vector3 vector4 = _0024TJWXmT;
							// not recovered: Unmanaged memory load: [v1101 @ X10_v4+20]
							object obj26 = vector4 + 0;
							double num38 = (double)num33 * num36;
							double num39 = (double)num32 * num36;
							// not recovered: Unmanaged memory load: [this @ X0 (SunShafts)+90]
							nint num40 = 0;
							// not recovered: Unmanaged memory load: [v1101 @ X10_v4+28]
							object obj27 = num40 + 0;
							object obj28 = obj25;
							// not recovered: Unmanaged memory load: [v1111 @ X10_v7+98]
							object obj29 = 0;
							float num41 = (float)obj26 - num37;
							double num42 = (double)obj27 - num39;
							double num43 = num31 - num38;
							bool flag16 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
							float num44 = num15 - num41;
							double num45 = num35 - num42;
							// not recovered: Unmanaged memory load: [A1DBB4]
							double num46 = 0.0 - num43;
							if (!flag16)
							{
								float num47 = num34 * num44;
								double num48 = (double)num32 * num45;
								double num49 = num46 * (double)obj18;
								double num50 = num49 - (double)num47;
								double num51 = num50 - num48;
								double num52 = num51 / (double)num30;
								float num53 = num34 * (float)num52;
								double num54 = (double)num33 * num52;
								double num55 = (double)num32 * num52;
								num44 += num53;
								num46 += num54;
								num45 += num55;
							}
							float num56 = num44 * num44;
							double num57 = num46 * num46;
							float num58 = num56 + (float)num57;
							double num59 = num45 * num45;
							float num60 = num58 + (float)num59;
							// not recovered: Unmanaged memory load: [A1DBB4]
							if (num60 < 0f)
							{
								object obj30 = obj19;
								bool flag17 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj29);
								// not recovered: Unmanaged memory load: [v1161 @ X10_v10+98]
								object obj31 = 0;
								// not recovered: Unmanaged memory load: [v1171 @ X10_v11+48]
								num44 = 0f;
								// not recovered: Unmanaged memory load: [v1171 @ X10_v11+4C]
								num46 = 0.0;
								// not recovered: Unmanaged memory load: [v1171 @ X10_v11+50]
								num45 = 0.0;
								if (!flag17)
								{
									float num61 = num34;
									// not recovered: Unmanaged memory load: [v1171 @ X10_v11+48]
									float num62 = num61 * 0f;
									double num63 = num32;
									// not recovered: Unmanaged memory load: [v1171 @ X10_v11+50]
									double num64 = num63 * 0.0;
									// not recovered: Unmanaged memory load: [v1171 @ X10_v11+4C]
									double num65 = 0.0 * (double)obj18;
									double num66 = num65 - (double)num62;
									double num67 = num66 - num64;
									double num68 = num67 / (double)num30;
									float num69 = num34 * (float)num68;
									double num70 = (double)num33 * num68;
									double num71 = (double)num32 * num68;
									num44 += num69;
									num46 += num70;
									num45 += num71;
								}
							}
							bool flag18 = (nint)obj21 < array3.Length;
							object obj32 = !flag18;
							if (obj32 == null)
							{
								object obj33 = (object)array3 + obj21;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								float num72 = num15;
								// not recovered: Unmanaged memory load: [A1DF8C]
								float num73;
								double num74;
								double num75;
								if (num72 > 0f)
								{
									num73 = num44 / num15;
									num74 = num46 / (double)num15;
									num75 = num45 / (double)num15;
								}
								else
								{
									object obj34 = obj19;
									// not recovered: Unmanaged memory load: [v1223 @ X8_v33+98]
									object obj35 = 0;
									num73 = (float)obj35;
									// not recovered: Unmanaged memory load: [v1224 @ X8_v34+4]
									num74 = 0.0;
									// not recovered: Unmanaged memory load: [v1224 @ X8_v34+8]
									num75 = 0.0;
								}
								Vector3 vector5 = (Vector3)(0f - num73);
								object obj36 = 0.0 - num74;
								object obj37 = 0.0 - num75;
								Quaternion quaternion = Quaternion.Internal_LookRotation(in forward3, in upwards);
								// not recovered: Unmanaged memory load: [v1197 @ X8_v18+20]
								if ((nint)0 == 0)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1197 @ X8_v18+20]
								((Transform)0).SetPositionAndRotation((Vector3)num41, rotation);
								float num76 = num15 + -2f;
								float num77 = num76 / 6f;
								bool flag19 = num77 < 0f;
								double num78 = 0.0;
								if (!flag19)
								{
									bool flag20 = !((double)num77 > 1.0);
									num78 = num77;
									if (!flag20)
									{
										num78 = 1.0;
									}
								}
								float time = Time.time;
								float[] array5 = _0024rGBHkm;
								if (_0024rGBHkm == null)
								{
									break;
								}
								bool flag21 = (nint)obj21 < array5.Length;
								object obj38 = !flag21;
								if (obj38 == null)
								{
									object obj39 = (object)_0024rGBHkm + obj21;
									float num79 = time;
									// not recovered: Unmanaged memory load: [A1DCF8]
									float num80 = num79 * 0f;
									float num81 = num80;
									// not recovered: Unmanaged memory load: [v1284 @ X8_v26+20]
									float num82 = num81 + 0f;
									// not recovered: Method not found @3AE3DE0
									Renderer[] array6 = _0024yqzeca;
									if (_0024yqzeca == null)
									{
										break;
									}
									bool flag22 = (nint)obj21 < array6.Length;
									object obj40 = !flag22;
									if (obj40 == null)
									{
										object obj41 = (object)_0024yqzeca + obj21;
										// not recovered: Unmanaged memory load: [v740 @ X8_v28+20]
										if ((nint)0 == 0)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v740 @ X8_v28+20]
										((Renderer)0).GetPropertyBlock(_0024OJOQuc);
										if (_0024OJOQuc == null)
										{
											break;
										}
										float num83 = strength * _0024Zbilyy;
										float num84 = num82 * 0.25f;
										double num85 = num78 * (double)num83;
										float num86 = num84 + 0.75f;
										double num87 = num85 * (double)num86;
										Color value = num87 * color;
										_0024OJOQuc.SetColor((string)obj20, value);
										Renderer[] array7 = _0024yqzeca;
										if (_0024yqzeca == null)
										{
											break;
										}
										bool flag23 = (nint)obj21 < array7.Length;
										object obj42 = !flag23;
										if (obj42 == null)
										{
											object obj43 = (object)_0024yqzeca + obj21;
											// not recovered: Unmanaged memory load: [v742 @ X8_v30+20]
											if ((nint)0 == 0)
											{
												break;
											}
											obj21++;
											// not recovered: Unmanaged memory load: [v742 @ X8_v30+20]
											((Renderer)0).SetPropertyBlock(_0024OJOQuc);
											array3 = _0024wygwer;
											bool flag24 = _0024wygwer == null;
											object obj44 = !flag24;
											upwards = vector3;
											forward3 = vector5;
											num32 = num3;
											num33 = num8;
											num34 = num6;
											num35 = num10;
											if (obj44 == null)
											{
												break;
											}
											continue;
										}
									}
								}
							}
						}
						goto IL_0f18;
					}
				}
			}
		}
		goto IL_0f0a;
		IL_11c0:
		double num88 = num10 / (double)num4;
		// not recovered: Method not found @3AE3D50
		if (num88 < 0.0)
		{
			if (num88 == -0.5)
			{
				num9 = -1.0;
				vector = forward3;
				goto IL_11fa;
			}
			num7 = num88 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if (num88 == 0.5)
			{
				num9 = 1.0;
				vector = forward3;
				goto IL_11fa;
			}
			num7 = num88 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_1244;
		IL_0f18:
		throw new IndexOutOfRangeException();
		IL_116e:
		double num89 = num23 + num22;
		object obj45 = num23 & 1;
		bool flag25 = obj45 == null;
		object obj46 = !flag25;
		num5 = ((obj46 != null) ? ((float)num89) : ((float)num23));
		num25 = num23;
		goto IL_11c0;
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0x1B08970", Offset = "0x1B04970", Length = "0x34")]
	public SunShafts()
	{
		// not recovered: Unmanaged memory load: [A1F820]
		spread = 0f;
		// not recovered: Unmanaged memory load: [A1EB20]
		color = (Color)0;
		// not recovered: Unmanaged memory load: [A1CED8]
		strength = 0f;
		base._002Ector();
	}
}
