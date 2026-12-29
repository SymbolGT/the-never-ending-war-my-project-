using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000186")]
public class EarEffects : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000F3E")]
	private static EarEffects _0024wISNjj;

	[Token(Token = "0x4000F3F")]
	public static float _0024GmypeF;

	[Token(Token = "0x4000F40")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip ringClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F41")]
	[FieldOffset(Offset = "0x28")]
	public float ringVolume;

	[Token(Token = "0x4000F42")]
	[FieldOffset(Offset = "0x2C")]
	public float ringMinTime;

	[Token(Token = "0x4000F43")]
	[FieldOffset(Offset = "0x30")]
	public float ringMaxTime;

	[Token(Token = "0x4000F44")]
	[FieldOffset(Offset = "0x34")]
	public float ringRespawnFade;

	[Token(Token = "0x4000F45")]
	[FieldOffset(Offset = "0x38")]
	public float suppressionHold;

	[Token(Token = "0x4000F46")]
	[FieldOffset(Offset = "0x3C")]
	public float suppressionDecay;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F47")]
	[FieldOffset(Offset = "0x40")]
	public float maxVignette;

	[Token(Token = "0x4000F48")]
	[FieldOffset(Offset = "0x44")]
	public float suppressedCutoff;

	[Token(Token = "0x4000F49")]
	[FieldOffset(Offset = "0x48")]
	public float ringCutoff = 650f;

	[Token(Token = "0x4000F4A")]
	[FieldOffset(Offset = "0x50")]
	private AudioLowPassFilter _0024wkYHsF;

	[Token(Token = "0x4000F4B")]
	[FieldOffset(Offset = "0x58")]
	private AudioSource _0024bsefBp;

	[Token(Token = "0x4000F4C")]
	[FieldOffset(Offset = "0x60")]
	private float _0024yZxehT;

	[Token(Token = "0x4000F4D")]
	[FieldOffset(Offset = "0x64")]
	private float _0024VQCsvU = 0.2f;

	[Token(Token = "0x4000F4E")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024RCEbBV;

	[Token(Token = "0x4000F4F")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024PNZwtP;

	[Token(Token = "0x4000F50")]
	[FieldOffset(Offset = "0x70")]
	private float _0024bIESdY;

	[Token(Token = "0x4000F51")]
	[FieldOffset(Offset = "0x78")]
	private Transform _0024pBebzH;

	[Token(Token = "0x4000F52")]
	[FieldOffset(Offset = "0x80")]
	private Renderer _0024iiGCsC;

	[Token(Token = "0x4000F53")]
	[FieldOffset(Offset = "0x88")]
	private MaterialPropertyBlock _0024nRzbqx;

	[Token(Token = "0x17000181")]
	public static EarEffects _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x199A9C0", Offset = "0x19969C0", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD60F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (EarEffects)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C29")]
		[Address(RVA = "0x199AA18", Offset = "0x1996A18", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD60F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000C2A")]
	[Address(RVA = "0x199AA80", Offset = "0x1996A80", Length = "0xB0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X8_v9+98]
		object obj6 = 0;
		_ = 1185669120;
	}

	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0x199AB30", Offset = "0x1996B30", Length = "0x52C")]
	private void Start()
	{
		Camera main = Camera.main;
		bool flag = main;
		bool flag2 = !flag;
		Transform transform = null;
		if (!flag2)
		{
			Camera main2 = Camera.main;
			Transform transform2 = main2.transform;
			transform = transform2;
		}
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD6108]
		object obj3 = 0;
		object obj4 = this + 120;
		obj4 = transform;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj5 = this + 136;
		obj5 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		GameObject gameObject = new GameObject((string)obj3);
		Transform transform3 = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj6 = 0;
		transform3.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj7 = this + 88;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		((AudioSource)obj7).clip = ringClip;
		_0024bsefBp.loop = true;
		((AudioSource)obj7).playOnAwake = false;
		((AudioSource)obj7).spatialBlend = 0f;
		((AudioSource)obj7).ignoreListenerVolume = true;
		((AudioSource)obj7).bypassListenerEffects = true;
		((AudioSource)obj7).volume = 0f;
		if (!(UnityEngine.Object)obj4)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD51E8]
		object obj9 = 0;
		// not recovered: Method not found @1E45870
		object obj10 = this + 80;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		bool flag3 = (UnityEngine.Object)obj10;
		bool flag4 = !flag3;
		object obj12 = !flag4;
		if (obj12 == null)
		{
			// not recovered: Unmanaged memory load: [3CD60F8]
			object obj13 = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj14 = default;
			if ((bool)obj14)
			{
				GameObject gameObject2 = ((Component)obj4).gameObject;
				// not recovered: Unmanaged memory load: [3CD5200]
				object obj15 = 0;
				// not recovered: Method not found @1E8AC94
				object obj16 = default;
				obj10 = obj16;
				// not recovered: Method not found @1833880
			}
		}
		if ((bool)(UnityEngine.Object)obj10)
		{
			object obj17 = obj10;
			// not recovered: Unmanaged memory load: [A1D96C]
			((AudioLowPassFilter)obj17).cutoffFrequency = 0f;
			((Behaviour)obj10).enabled = false;
		}
		GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		// not recovered: Unmanaged memory load: [3CD48E0]
		object obj18 = 0;
		// not recovered: Method not found @1E8AD04
		UnityEngine.Object obj19 = default;
		UnityEngine.Object.DestroyImmediate(obj19);
		// not recovered: Unmanaged memory load: [3CD6100]
		object obj20 = 0;
		gameObject3.name = (string)obj20;
		gameObject3.layer = 2;
		Transform transform4 = gameObject3.transform;
		transform4.SetParent((Transform)obj4, worldPositionStays: false);
		Transform transform5 = gameObject3.transform;
		transform5.localPosition = (Vector3)0;
		Transform transform6 = gameObject3.transform;
		// not recovered: Unmanaged memory load: [A1DAD0]
		transform6.localScale = (Vector3)0;
		// not recovered: Unmanaged memory load: [3CD48E8]
		object obj21 = 0;
		// not recovered: Method not found @1E8AD04
		object obj22 = this + 128;
		object obj23 = default;
		obj22 = obj23;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6110]
		object obj24 = 0;
		Shader shader = Shader.Find((string)obj24);
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj25 = 0;
		Material material = new Material(shader);
		Texture2D mainTexture = _0024ZDMcSa();
		material.mainTexture = mainTexture;
		material.renderQueue = 4000;
		((Renderer)obj22).sharedMaterial = material;
		((Renderer)obj22).shadowCastingMode = ShadowCastingMode.Off;
		((Renderer)obj22).sortingOrder = 31000;
		((Renderer)obj22).enabled = false;
	}

	[Token(Token = "0x6000C2C")]
	[Address(RVA = "0x199B05C", Offset = "0x199705C", Length = "0x1C4")]
	private static Texture2D _0024ZDMcSa()
	{
		// not recovered: Unmanaged memory load: [3CD6118]
		object obj = 0;
		Texture2D texture2D = new Texture2D(64, 64, TextureFormat.RGBA32, mipChain: false);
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
				double num3 = num2 + num2;
				double num4 = num3 + -1.0;
				double num5 = num4 * num4;
				object obj6 = 0;
				while (true)
				{
					double num6 = (double)obj6 + 0.5;
					double num7 = num6 * 1015021568.0;
					double num8 = num7 + num7;
					double num9 = num8 + -1.0;
					double num10 = num9 * num9;
					double num11 = num5 + num10;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					double num12 = num11;
					// not recovered: Unmanaged memory load: [A1D740]
					double num13 = num12 + 0.0;
					double num14 = num13;
					// not recovered: Unmanaged memory load: [A1DA98]
					double num15 = num14 / 0.0;
					bool flag = num15 < 0.0;
					double num16 = 0.0;
					if (!flag)
					{
						bool flag2 = num15 > 1.0;
						num16 = 1.0;
						if (!flag2)
						{
							num16 = num15;
						}
					}
					if (array == null)
					{
						break;
					}
					object obj7 = obj5 + obj6;
					bool flag3 = (nint)obj7 < array.Length;
					object obj8 = !flag3;
					if (obj8 == null)
					{
						double num17 = num16 + num16;
						double num18 = num16 * 3.0;
						double num19 = num16 * num17;
						double num20 = num16 * num18;
						double num21 = num16 * num19;
						double num22 = num20 - num21;
						double num23 = 1.0 - num22;
						double num24 = num23 * 0.0;
						double num25 = num22 + num24;
						double num26 = num25 * 1132396544.0;
						object obj9 = num26 << 24;
						obj6++;
						if ((nint)obj6 != 64)
						{
							continue;
						}
						goto IL_01be;
					}
					goto IL_0236;
				}
				break;
				IL_01be:
				obj4++;
				obj5 += 64;
				obj3 += 256;
				if ((nint)obj4 == 64)
				{
					texture2D.SetPixels32(array);
					texture2D.Apply();
					return texture2D;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0236;
		IL_0236:
		return (Texture2D)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C2D")]
	[Address(RVA = "0x199B220", Offset = "0x1997220", Length = "0x1D0")]
	public static void _0024ZTGBem(float _1, bool _2)
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		// not recovered: Unmanaged memory load: [A1DBB4]
		bool flag2 = _1 < 0f;
		object obj5 = !flag2;
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num2 = num - 0f;
		bool flag3 = num2 == 0f;
		object obj6 = ~obj5;
		object obj7 = obj6 | flag3;
		if (obj7 != null || !flag)
		{
			return;
		}
		bool flag4 = _1 < 0f;
		double num3 = 0.0;
		if (!flag4)
		{
			bool flag5 = !((double)_1 > 1.0);
			num3 = _1;
			if (!flag5)
			{
				num3 = 1.0;
			}
		}
		double num4 = num3;
		// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
		if (!(num4 < 0.0) || _2)
		{
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
			double num5 = 0.0 - num3;
			bool flag6 = num5 < 0.0;
			bool flag7 = num5 == 0.0;
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
			object obj8 = 0 ^ num3;
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
			object obj9 = 0 ^ num5;
			object obj10 = obj8 & obj9;
			bool flag8 = (nint)obj10 < 0;
			bool flag9 = flag6 == flag8;
			object obj11 = !flag7;
			object obj12 = flag9 & obj11;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+60]
				double num6 = 0.0;
			}
			else
			{
				double num6 = num3;
			}
			bool flag10 = num3 < 0.0;
			double num7 = 0.0;
			if (!flag10)
			{
				bool flag11 = !(num3 > 1.0);
				num7 = num3;
				if (!flag11)
				{
					num7 = 1.0;
				}
			}
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+30]
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+2C]
			object obj14 = num8 - 0;
			double num9 = (double)obj14 * num7;
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+2C]
			double num10 = 0.0 + num9;
			double num11 = 1.0 / num10;
		}
		if (_2)
		{
			_ = 1;
		}
		// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+20]
		if ((bool)(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
			if (!((AudioSource)0).isPlaying)
			{
				// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
				((AudioSource)0).time = 0f;
				// not recovered: Unmanaged memory load: [v72 @ X20_v3 (UnityEngine.Object)+58]
				((AudioSource)0).Play();
			}
		}
	}

	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0x199B3F0", Offset = "0x19973F0", Length = "0xE4")]
	public static void _0024Evhrbn()
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v66 @ X19_v3 (UnityEngine.Object)+60]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (num > 0)
			{
				_ = 1;
			}
		}
	}

	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0x199B4D4", Offset = "0x19974D4", Length = "0x114")]
	public static void _0024LXjTeY()
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		_ = 0;
		// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+60]
		if ((nint)0 > (nint)0)
		{
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+34]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+34]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DBBC]
			if (num < 0)
			{
				// not recovered: Unmanaged memory load: [A1DBBC]
				obj5 = 0;
			}
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+60]
			object obj6 = 0 / obj5;
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+64]
			object obj7 = 0 - obj6;
			bool flag = (nint)obj7 < 0;
			bool flag2 = obj7 == null;
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+64]
			object obj8 = 0 ^ obj6;
			// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+64]
			object obj9 = 0 ^ obj7;
			object obj10 = obj8 & obj9;
			bool flag3 = (nint)obj10 < 0;
			bool flag4 = flag == flag3;
			object obj11 = !flag2;
			object obj12 = flag4 & obj11;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [v66 @ X19_v5 (UnityEngine.Object)+64]
				obj6 = 0;
			}
		}
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v187 @ X8_v10+98]
		object obj15 = 0;
		_ = 1185669120;
	}

	[Token(Token = "0x6000C30")]
	[Address(RVA = "0x199B5E8", Offset = "0x19975E8", Length = "0x17C")]
	public static void _0024OEZkBs(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = _1 < 0f;
		object obj5 = !flag2;
		bool flag3 = _1 == 0f;
		object obj6 = ~obj5;
		object obj7 = obj6 | flag3;
		if (obj7 != null || !flag)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v191 @ X0_v15+98]
		object obj10 = 0;
		UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
		if ((bool)(UnityEngine.Object)obj10)
		{
			// not recovered: Unmanaged memory load: [v138 @ X20_v9 (UnityEngine.Object)+E0]
			bool flag4 = (nint)0 == 0;
			object obj12 = !flag4;
			if (obj12 != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [v74 @ X19_v3 (UnityEngine.Object)+6C]
		float num = 0f + _1;
		float num2 = num - 1f;
		bool flag5 = num2 < 0f;
		bool flag6 = num2 == 0f;
		object obj13 = (double)num ^ 1.0;
		object obj14 = num ^ num2;
		object obj15 = obj13 & obj14;
		bool flag7 = (nint)obj15 < 0;
		bool flag8 = flag5 == flag7;
		object obj16 = !flag6;
		object obj17 = flag8 & obj16;
		object obj18 = ~obj17;
		if (obj18 == null)
		{
			num = 1f;
		}
		float time = Time.time;
	}

	[Token(Token = "0x6000C31")]
	[Address(RVA = "0x199B764", Offset = "0x1997764", Length = "0x42C")]
	private void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		bool flag = (byte)(~(_0024RCEbBV ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			float num = deltaTime * _0024VQCsvU;
			float num2 = _0024yZxehT - num;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			_0024yZxehT = num2;
		}
		bool flag2 = _0024bsefBp;
		bool flag3 = !flag2;
		object obj2 = 0;
		if (!flag3)
		{
			float num3 = _0024yZxehT;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num4 = num3 * 0f;
			bool flag4 = num4 < 0f;
			double num5 = 0.0;
			if (!flag4)
			{
				bool flag5 = !((double)num4 > 1.0);
				num5 = num4;
				if (!flag5)
				{
					num5 = 1.0;
				}
			}
			float num6 = Loudness._0024ZMneaX;
			double num7 = (double)ringVolume * num5;
			float volume = (float)num7 * num6;
			_0024bsefBp.volume = volume;
			bool flag6 = _0024yZxehT < 0f;
			object obj3 = !flag6;
			bool flag7 = _0024yZxehT == 0f;
			object obj4 = !flag7;
			object obj5 = obj3 & obj4;
			obj2 = 0;
			if (obj5 == null)
			{
				bool isPlaying = _0024bsefBp.isPlaying;
				bool flag8 = !isPlaying;
				obj2 = 0;
				if (!flag8)
				{
					_0024bsefBp.Stop();
					obj2 = 0;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj6 = 0;
		float time = Time.time;
		float num8 = time - _0024bIESdY;
		if (num8 > suppressionHold)
		{
			float num9 = deltaTime * suppressionDecay;
			float num10 = deltaTime * suppressionDecay;
			float num11 = 0f - num10;
			float num12 = 0f - _0024PNZwtP;
			bool flag9 = num12 < 0f;
			object obj7 = num12 ^ num12;
			object obj8 = num12 & obj7;
			bool flag10 = (nint)obj8 < 0;
			bool flag11 = flag9 == flag10;
			object obj9 = !flag11;
			object obj10 = ~obj9;
			float num13 = ((obj10 != null) ? num9 : num11);
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			float num14 = _0024PNZwtP + num13;
			bool flag12 = num11 < num9;
			object obj11 = !flag12;
			float num15 = num11 - num9;
			bool flag13 = num15 == 0f;
			object obj12 = !flag13;
			object obj13 = obj11 & obj12;
			object obj14 = ~obj13;
			float num16 = ((obj14 != null) ? 0f : num14);
			_0024PNZwtP = num16;
		}
		object obj15 = obj6;
		// not recovered: Unmanaged memory load: [v271 @ X0_v12+98]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v274 @ X8_v8+8]
		double num17 = 0.0;
		if (_0024yZxehT > 0f)
		{
			// not recovered: Method not found @3AE3E40
			bool flag14 = _0024yZxehT < 0f;
			double num18 = 0.0;
			if (!flag14)
			{
				bool flag15 = !((double)_0024yZxehT > 1.0);
				num18 = _0024yZxehT;
				if (!flag15)
				{
					num18 = 1.0;
				}
			}
			float num19 = ringCutoff;
			// not recovered: Unmanaged memory load: [A1DCE8]
			float num20 = num19 + 0f;
			double num21 = (double)num20 * num18;
			double num22 = num21;
			// not recovered: Unmanaged memory load: [A1D96C]
			double num23 = num22 + 0.0;
			if (!(num17 < num23))
			{
				num17 = num23;
			}
		}
		float num24 = _0024PNZwtP;
		// not recovered: Unmanaged memory load: [A1DD98]
		float num25 = num24 + 0f;
		double num26 = num25;
		// not recovered: Unmanaged memory load: [A1D768]
		double num27 = num26 / 0.0;
		bool flag16 = num27 < 0.0;
		double num28 = 0.0;
		if (!flag16)
		{
			bool flag17 = num27 > 1.0;
			num28 = 1.0;
			if (!flag17)
			{
				num28 = num27;
			}
		}
		double num29 = num28 + num28;
		double num30 = num28 * 3.0;
		double num31 = num28 * num29;
		double num32 = num28 * num31;
		double num33 = num28 * num30;
		double num34 = num33 - num32;
		double num35 = 1.0 - num34;
		double num36 = num35 * 0.0;
		double num37 = num34 + num36;
		bool flag18 = num37 < 0.0;
		bool flag19 = num37 == 0.0;
		object obj17 = num37 ^ num37;
		object obj18 = num37 & obj17;
		bool flag20 = (nint)obj18 < 0;
		bool flag21 = flag18 == flag20;
		object obj19 = !flag21;
		object obj20 = obj19 | flag19;
		float num38 = (float)num17;
		if (obj20 == null)
		{
			double num39 = 0.0;
			if (!flag18)
			{
				bool flag22 = !(num37 > 1.0);
				num39 = num37;
				if (!flag22)
				{
					num39 = 1.0;
				}
			}
			float num40 = suppressedCutoff;
			// not recovered: Unmanaged memory load: [A1DCE8]
			float num41 = num40 + 0f;
			double num42 = (double)num41 * num39;
			double num43 = num42;
			// not recovered: Unmanaged memory load: [A1D96C]
			double num44 = num43 + 0.0;
			num38 = ((!(num17 < num44)) ? ((float)num44) : ((float)num17));
		}
		if ((bool)_0024wkYHsF)
		{
			float num45 = num38;
			// not recovered: Unmanaged memory load: [A1D834]
			float num46 = num45 - 0f;
			bool flag23 = num46 < 0f;
			bool flag24 = _0024wkYHsF.enabled;
			if (flag23 != flag24)
			{
				float num47 = num38;
				// not recovered: Unmanaged memory load: [A1D834]
				float num48 = num47 - 0f;
				bool flag25 = num48 < 0f;
				_0024wkYHsF.enabled = flag25;
			}
			float num49 = num38;
			// not recovered: Unmanaged memory load: [A1D834]
			if (num49 < 0f)
			{
				_0024wkYHsF.cutoffFrequency = num38;
			}
		}
		if ((bool)_0024iiGCsC)
		{
			double num50 = num37 * (double)maxVignette;
			float num51 = _0024yZxehT;
			// not recovered: Unmanaged memory load: [A1DC98]
			float num52 = num51 * 0f;
			double num53 = num50 - (double)num52;
			bool flag26 = num53 < 0.0;
			bool flag27 = num53 == 0.0;
			object obj21 = num50 ^ (double)num52;
			object obj22 = num50 ^ num53;
			object obj23 = obj21 & obj22;
			bool flag28 = (nint)obj23 < 0;
			bool flag29 = flag26 == flag28;
			object obj24 = !flag27;
			object obj25 = flag29 & obj24;
			object obj26 = ~obj25;
			double num54 = ((obj26 != null) ? ((double)num52) : num50);
			double num55 = num54;
			// not recovered: Unmanaged memory load: [A1DBB4]
			double num56 = num55 - 0.0;
			bool flag30 = num56 < 0.0;
			bool flag31 = num56 == 0.0;
			// not recovered: Unmanaged memory load: [A1DBB4]
			object obj27 = num54 ^ 0;
			object obj28 = num54 ^ num56;
			object obj29 = obj27 & obj28;
			bool flag32 = (nint)obj29 < 0;
			bool flag33 = flag30 == flag32;
			object obj30 = !flag31;
			bool flag34 = (byte)((flag33 & obj30) ? 1 : 0) != 0;
			_0024iiGCsC.enabled = flag34;
			if (_0024iiGCsC.enabled)
			{
				_0024iiGCsC.GetPropertyBlock(_0024nRzbqx);
				// not recovered: Unmanaged memory load: [3CD4C28]
				object obj31 = 0;
				_0024nRzbqx.SetColor((string)obj31, (Color)0);
				_0024iiGCsC.SetPropertyBlock(_0024nRzbqx);
			}
		}
	}

	[Token(Token = "0x6000C32")]
	[Address(RVA = "0x199BB90", Offset = "0x1997B90", Length = "0x40")]
	public EarEffects()
	{
		// not recovered: Unmanaged memory load: [A1FB80]
		ringVolume = 0f;
		// not recovered: Unmanaged memory load: [A211A0]
		suppressionHold = 0f;
		_0024bIESdY = -99f;
		base._002Ector();
	}

	[Token(Token = "0x6000C33")]
	[Address(RVA = "0x199BBD0", Offset = "0x1997BD0", Length = "0x50")]
	static EarEffects()
	{
		// not recovered: Unmanaged memory load: [3CD60F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		_ = 1185669120;
	}
}
