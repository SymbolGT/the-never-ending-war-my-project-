using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000154")]
public class Wreckage : MonoBehaviour
{
	[Token(Token = "0x4000CB8")]
	[FieldOffset(Offset = "0x20")]
	public Rigidbody[] bodies;

	[Token(Token = "0x4000CB9")]
	[FieldOffset(Offset = "0x28")]
	public Material look;

	[Token(Token = "0x4000CBA")]
	[FieldOffset(Offset = "0x30")]
	public ParticleSystem fire;

	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x38")]
	public int fires;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x3C")]
	public int fewest;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x40")]
	public float push;

	[Token(Token = "0x4000CBE")]
	[FieldOffset(Offset = "0x44")]
	public float lift;

	[Token(Token = "0x4000CBF")]
	[FieldOffset(Offset = "0x48")]
	public float turn;

	[Token(Token = "0x4000CC0")]
	[FieldOffset(Offset = "0x4C")]
	public float trailTime;

	[Token(Token = "0x4000CC1")]
	[FieldOffset(Offset = "0x50")]
	public float coolTime;

	[Token(Token = "0x4000CC2")]
	[FieldOffset(Offset = "0x54")]
	public float stay;

	[Token(Token = "0x4000CC3")]
	[FieldOffset(Offset = "0x58")]
	public float sinkTime;

	[Token(Token = "0x4000CC4")]
	[FieldOffset(Offset = "0x60")]
	private Material _0024SPiyeu;

	[Token(Token = "0x4000CC5")]
	[FieldOffset(Offset = "0x68")]
	private float _0024LuIpUP;

	[Token(Token = "0x4000CC6")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024ToTwhx;

	[Token(Token = "0x4000CC7")]
	[FieldOffset(Offset = "0x70")]
	private bool _0024iSIomO;

	[Token(Token = "0x6000A44")]
	[Address(RVA = "0x194AD0C", Offset = "0x1946D0C", Length = "0x560")]
	public void _0024YSNPPe(Vector3 _1, Vector3 _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj = 0;
		float num = (_0024LuIpUP = Time.time);
		Material material = new Material(look);
		object obj2 = this + 96;
		obj2 = material;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v102 @ X8_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v103 @ X8_v4+2C]
		float num2 = 0f;
		// not recovered: Unmanaged memory load: [v103 @ X8_v4+24]
		double num3 = 0.0;
		bool flag = HeadsetSettings._0024TuhcKq;
		// not recovered: Unmanaged memory load: [v96 @ X21_v4-40]
		Rigidbody[] array = (Rigidbody[])0;
		int num4;
		if (flag)
		{
			// not recovered: Unmanaged memory load: [v96 @ X21_v4-40]
			if ((nint)0 == 0)
			{
				goto IL_06e1;
			}
			num4 = fewest;
			object obj6 = fewest - array.Length;
			bool flag2 = (nint)obj6 < 0;
			int num5 = fewest ^ array.Length;
			int num6 = fewest ^ obj6;
			int num7 = num5 & num6;
			bool flag3 = num7 < 0;
			bool flag4 = flag2 == flag3;
			object obj7 = !flag4;
			object obj8 = ~obj7;
			if (obj8 != null)
			{
				num4 = array.Length;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v96 @ X21_v4-40]
			if ((nint)0 == 0)
			{
				goto IL_06e1;
			}
			num4 = array.Length;
		}
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj9 = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		float num8 = (float)num3 * num;
		float num9 = num2;
		// not recovered: Unmanaged memory load: [A1D960]
		float num10 = num9 * 0f;
		float num11 = (float)_1 + num8;
		double num13 = default;
		double num12 = num13 * 0.5;
		Vector3 vector = _2 * 63;
		object obj10 = default;
		float num14 = (float)obj10 + num10;
		double num15 = -8.0;
		double num16 = 0.5;
		object obj11 = 63;
		object obj12 = 0;
		object obj13 = 1118044160;
		Vector3 vector2 = _1;
		double num17 = num12;
		// not recovered: Unmanaged memory load: [A1DD48]
		Vector3 vector3 = (Vector3)0;
		object obj14 = 0;
		float num18 = num14;
		double num19 = num13;
		Renderer renderer = default;
		object obj22 = default;
		object obj24 = default;
		object obj25 = default;
		Component component = default;
		while (true)
		{
			if ((nint)obj14 >= array.Length)
			{
				return;
			}
			bool flag5 = (nint)obj14 < array.Length;
			object obj15 = !flag5;
			if (obj15 != null)
			{
				break;
			}
			object obj16 = (object)array + obj14;
			double num49;
			Vector3 vector5;
			float num50;
			if ((nint)obj14 < num4)
			{
				// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
					string text = ((UnityEngine.Object)0).name;
					bool flag6 = text == _3;
					bool flag7 = !flag6;
					object obj17 = !flag7;
					if (obj17 != null)
					{
						goto IL_032a;
					}
					// not recovered: Method not found @1E45870
					if ((object)renderer != null)
					{
						renderer.sharedMaterial = (Material)obj2;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						Vector3 position = ((Rigidbody)0).position;
						double num20 = num17 - (double)num14;
						float num21 = (float)vector3 - num11;
						double num22 = num20 * num20;
						float num23 = num21 * num21;
						// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
						double num24 = num22 + (double)num23;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DF8C]
						float num25;
						if (num24 > 0.0)
						{
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							num3 = num20 / num24;
							num25 = num21 / (float)num22;
						}
						else
						{
							object obj18 = obj3;
							// not recovered: Unmanaged memory load: [v666 @ X8_v32+98]
							object obj19 = 0;
							num25 = (float)obj19;
							// not recovered: Unmanaged memory load: [v667 @ X8_v33+8]
							num3 = 0.0;
						}
						Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						float mass = ((Rigidbody)0).mass;
						float num26 = mass + (float)num15;
						float num27 = num26 / (float)obj13;
						bool flag8 = num27 < 0f;
						double num28 = 0.0;
						if (!flag8)
						{
							bool flag9 = (double)num27 > 1.0;
							num28 = 1.0;
							if (!flag9)
							{
								num28 = num27;
							}
						}
						double num29 = num28;
						// not recovered: Unmanaged memory load: [A1DCE4]
						double num30 = num29 * 0.0;
						double num31 = num24 * num16;
						float num32 = num21 * (float)obj11;
						double num33 = num3 + num31;
						float num34 = num25 + num32;
						double num35 = num30;
						// not recovered: Unmanaged memory load: [A1D98C]
						double num36 = num35 + 0.0;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						((Rigidbody)0).maxAngularVelocity = 20f;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						((Rigidbody)0).maxDepenetrationVelocity = 3f;
						object obj20 = obj3;
						// not recovered: Unmanaged memory load: [v732 @ X8_v14+98]
						object obj21 = 0;
						vector2 = (Vector3)(num33 * (double)push);
						float num37 = num34 * (float)obj22;
						// not recovered: Unmanaged memory load: [v736 @ X8_v15+20]
						float num38 = 0f * lift;
						// not recovered: Unmanaged memory load: [v736 @ X8_v15+18]
						object obj23 = 0 * obj24;
						float num39 = (float)vector2 + num38;
						float num40 = num37 + (float)obj23;
						num19 = num36 * (double)num39;
						num2 = num40 * (float)obj24;
						// not recovered: Unmanaged memory load: [A1DEB8]
						nint num41 = 0;
						// not recovered: Unmanaged memory load: [A1DD48]
						float num42 = UnityEngine.Random.Range(num41, 0f);
						float num43 = num2 * (float)obj22;
						float num44 = num42 * (float)num19;
						Vector3 vector4 = vector + num43;
						double num45 = num12 + (double)num44;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						((Rigidbody)0).linearVelocity = vector4;
						Vector3 insideUnitSphere2 = UnityEngine.Random.insideUnitSphere;
						float num46 = (float)vector4 * turn;
						float num47 = (float)obj25 * turn;
						double num48 = num45 * (double)turn;
						vector3 = (Vector3)(num36 * (double)num46);
						num18 = (float)num36 * num47;
						num17 = num36 * num48;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						((Rigidbody)0).angularVelocity = vector3;
						if ((nint)obj14 >= fires)
						{
							goto IL_036f;
						}
						bool flag10 = obj12 == null;
						object obj26 = !flag10;
						if (obj26 == null)
						{
							obj12 = 1;
						}
						if (!fire)
						{
							num49 = num17;
							vector5 = vector3;
							num50 = num18;
							goto IL_093c;
						}
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						Vector3 position2 = ((Rigidbody)0).position;
						// not recovered: Unmanaged memory load: [3CD4D50]
						object obj27 = 0;
						object obj28 = obj27;
						// not recovered: Unmanaged memory load: [v795 @ X8_v22+98]
						object obj29 = 0;
						// not recovered: Unmanaged memory load: [v796 @ X8_v23+C]
						num2 = 0f;
						// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
						Transform transform = ((Component)0).transform;
						// not recovered: Unmanaged memory load: [3CD5258]
						object obj30 = 0;
						// not recovered: Method not found @1F3AFF8
						if ((object)component != null)
						{
							Transform transform2 = component.transform;
							if ((object)transform2 != null)
							{
								object obj31 = obj3;
								// not recovered: Unmanaged memory load: [v806 @ X8_v26+98]
								object obj32 = 0;
								// not recovered: Unmanaged memory load: [v803 @ X8_v27+10]
								num50 = 0f;
								// not recovered: Unmanaged memory load: [v803 @ X8_v27+14]
								num49 = 0.0;
								// not recovered: Unmanaged memory load: [v803 @ X8_v27+C]
								vector5 = (Vector3)0;
								// not recovered: Unmanaged memory load: [v803 @ X8_v27+C]
								transform2.localScale = (Vector3)0;
								num15 = -8.0;
								num16 = 0.5;
								obj11 = 63;
								// not recovered: Unmanaged memory load: [v796 @ X8_v23+4]
								vector2 = (Vector3)0;
								num3 = num18;
								num19 = num17;
								goto IL_093c;
							}
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
				if ((nint)0 != 0)
				{
					goto IL_032a;
				}
			}
			goto IL_06e1;
			IL_032a:
			// not recovered: Unmanaged memory load: [v317 @ X8_v7+20]
			GameObject gameObject = ((Component)0).gameObject;
			if ((object)gameObject != null)
			{
				gameObject.SetActive(value: false);
				goto IL_036f;
			}
			goto IL_06e1;
			IL_093c:
			obj13 = 1118044160;
			num17 = num49;
			vector3 = vector5;
			num18 = num50;
			goto IL_036f;
			IL_036f:
			array = bodies;
			obj14++;
			bool flag11 = bodies == null;
			object obj33 = !flag11;
			if (obj33 != null)
			{
				continue;
			}
			goto IL_06e1;
		}
		goto IL_06ef;
		IL_06e1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06ef;
		IL_06ef:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000A45")]
	[Address(RVA = "0x194B26C", Offset = "0x194726C", Length = "0x280")]
	private void Update()
	{
		float time = Time.time;
		float num = time - _0024LuIpUP;
		double num3 = default;
		if ((bool)_0024SPiyeu)
		{
			float num2 = num / coolTime;
			num3 = 1.0 - (double)num2;
			bool flag = num3 < 0.0;
			float value = 0f;
			if (!flag)
			{
				bool flag2 = !(num3 > 1.0);
				value = (float)num3;
				if (!flag2)
				{
					value = 1f;
				}
			}
			if ((object)_0024SPiyeu == null)
			{
				goto IL_0468;
			}
			// not recovered: Unmanaged memory load: [3CD5260]
			object obj = 0;
			_0024SPiyeu.SetFloat((string)obj, value);
		}
		if (num < trailTime)
		{
			_0024arCvAG();
		}
		Vector3 vector = (Vector3)stay;
		if (num < stay)
		{
			return;
		}
		bool flag3 = (byte)(~(_0024iSIomO ? 1u : 0u)) != 0;
		object obj2 = !flag3;
		if (obj2 == null)
		{
			Rigidbody[] array = bodies;
			_0024iSIomO = true;
			if (bodies == null)
			{
				goto IL_0468;
			}
			object obj3 = array.Length;
			if (array.Length >= 1)
			{
				object obj4 = bodies + 32;
				object obj5 = 0;
				while (true)
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj6 = !flag4;
					if (obj6 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v198 @ X22_v11+v276 @ X21_v10*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v198 @ X22_v11+v276 @ X21_v10*8]
						((Rigidbody)0).isKinematic = true;
						obj3 = array.Length;
						obj5++;
						if ((nint)obj5 < array.Length)
						{
							continue;
						}
						goto IL_025b;
					}
					goto IL_0468;
				}
				goto IL_0476;
			}
		}
		goto IL_025b;
		IL_0476:
		throw new IndexOutOfRangeException();
		IL_0468:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0476;
		IL_041c:
		float num4 = stay + sinkTime;
		if (num > num4)
		{
			GameObject obj7 = gameObject;
			UnityEngine.Object.Destroy(obj7);
		}
		return;
		IL_025b:
		Rigidbody[] array2 = bodies;
		if (bodies == null)
		{
			goto IL_0468;
		}
		object obj8 = array2.Length;
		if (array2.Length < 1)
		{
			goto IL_041c;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj9 = 0;
		object obj10 = bodies + 32;
		object obj11 = 0;
		while (true)
		{
			bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
			object obj12 = !flag5;
			if (obj12 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v186 @ X24_v7+v200 @ X22_v9*8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v186 @ X24_v7+v200 @ X22_v9*8]
				Transform transform = ((Component)0).transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					object obj13 = obj9;
					// not recovered: Unmanaged memory load: [v557 @ X8_v13+98]
					object obj14 = 0;
					float deltaTime = Time.deltaTime;
					// not recovered: Unmanaged memory load: [A1DCE0]
					float num5 = 0f / sinkTime;
					float num6 = num5 * deltaTime;
					// not recovered: Unmanaged memory load: [v559 @ X8_v14+24]
					float num7 = 0f * num6;
					// not recovered: Unmanaged memory load: [v559 @ X8_v14+28]
					float num8 = 0f * num6;
					vector += num7;
					num3 += (double)num8;
					transform.position = vector;
					obj8 = array2.Length;
					obj11++;
					if ((nint)obj11 < array2.Length)
					{
						continue;
					}
					goto IL_041c;
				}
			}
			goto IL_0468;
		}
		goto IL_0476;
	}

	[Token(Token = "0x6000A46")]
	[Address(RVA = "0x194B4EC", Offset = "0x19474EC", Length = "0x24C")]
	private void _0024arCvAG()
	{
		float time = Time.time;
		if (time < _0024ToTwhx)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2;
		// not recovered: Unmanaged memory load: [A1DFE0]
		float num2 = num + 0f;
		_0024ToTwhx = num2;
		bool flag = HeadsetSettings._0024TuhcKq;
		Rigidbody[] array = bodies;
		if (bodies == null)
		{
			goto IL_02a5;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		bool flag2 = !flag;
		object obj2 = !flag2;
		object obj3 = ~obj2;
		object obj4 = ((obj3 != null) ? ((object)8) : ((object)3));
		// not recovered: Unmanaged memory load: [A1DAC0]
		Vector3 vector = (Vector3)0;
		double num3 = 5.0;
		object obj5 = 0;
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [A1DFE0]
		object obj7 = 0;
		object obj13 = default;
		while (true)
		{
			if ((nint)obj5 >= array.Length || (nint)obj4 <= 0)
			{
				return;
			}
			bool flag3 = (nint)obj5 < array.Length;
			object obj8 = !flag3;
			if (obj8 != null)
			{
				break;
			}
			object obj9 = (object)array + obj5;
			// not recovered: Unmanaged memory load: [v422 @ X8_v8+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v422 @ X8_v8+20]
				GameObject gameObject = ((Component)0).gameObject;
				if ((object)gameObject != null)
				{
					if (gameObject.activeSelf)
					{
						// not recovered: Unmanaged memory load: [v422 @ X8_v8+20]
						Vector3 linearVelocity = ((Rigidbody)0).linearVelocity;
						object obj10 = vector * vector;
						object obj11 = obj7 * obj7;
						object obj12 = obj10 + obj11;
						obj7 = obj13 * obj13;
						vector = (Vector3)(obj7 + obj12);
						if (vector >= (object)num3)
						{
							// not recovered: Unmanaged memory load: [v422 @ X8_v8+20]
							Vector3 position = ((Rigidbody)0).position;
							// not recovered: Unmanaged memory load: [v422 @ X8_v8+20]
							Vector3 linearVelocity2 = ((Rigidbody)0).linearVelocity;
							object obj14 = obj;
							// not recovered: Unmanaged memory load: [v500 @ X8_v11+98]
							object obj15 = 0;
							bool flag4 = obj6 == null;
							object obj16 = !flag4;
							Vector3 vector2 = vector;
							if (obj16 == null)
							{
								vector2 = vector;
								obj6 = 1;
							}
							// not recovered: Unmanaged memory load: [v502 @ X8_v12+18]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [A1DAC0]
							object obj17 = num4 * 0;
							Vector3 vector3 = vector2;
							// not recovered: Unmanaged memory load: [A1DFE0]
							object obj18 = vector3 * 0;
							Vector3 _ = (Vector3)(obj18 + obj17);
							Vector3 _2 = vector;
							// not recovered: Unmanaged memory load: [A1DE3C]
							GunFX._0024ccrtNb(_2, _, 1.5f, 0f, 0.55f);
							obj4--;
							num3 = 5.0;
						}
					}
					array = bodies;
					obj5 += 3;
					bool flag5 = bodies == null;
					object obj19 = !flag5;
					if (obj19 != null)
					{
						continue;
					}
				}
			}
			goto IL_02a5;
		}
		goto IL_02b3;
		IL_02b3:
		throw new IndexOutOfRangeException();
		IL_02a5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02b3;
	}

	[Token(Token = "0x6000A47")]
	[Address(RVA = "0x194B738", Offset = "0x1947738", Length = "0x78")]
	private void OnDestroy()
	{
		if ((bool)_0024SPiyeu)
		{
			UnityEngine.Object.Destroy(_0024SPiyeu);
		}
	}

	[Token(Token = "0x6000A48")]
	[Address(RVA = "0x194B7B0", Offset = "0x19477B0", Length = "0x34")]
	public Wreckage()
	{
		// not recovered: Unmanaged memory load: [A1D560]
		fires = 0;
		// not recovered: Unmanaged memory load: [A20DB0]
		push = 0f;
		// not recovered: Unmanaged memory load: [A1CB10]
		coolTime = 0f;
		sinkTime = 3f;
		base._002Ector();
	}
}
