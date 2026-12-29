using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[Token(Token = "0x2000003")]
public class DayNightAtmosphere : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000004")]
	public class Preset
	{
		[Token(Token = "0x4000025")]
		[FieldOffset(Offset = "0x10")]
		public float sunIntensity;

		[Token(Token = "0x4000026")]
		[FieldOffset(Offset = "0x14")]
		public Color sunColor;

		[Token(Token = "0x4000027")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 sunRotation;

		[Token(Token = "0x4000028")]
		[FieldOffset(Offset = "0x30")]
		public Color ambientSky;

		[Token(Token = "0x4000029")]
		[FieldOffset(Offset = "0x40")]
		public Color ambientEquator;

		[Token(Token = "0x400002A")]
		[FieldOffset(Offset = "0x50")]
		public Color ambientGround;

		[Token(Token = "0x400002B")]
		[FieldOffset(Offset = "0x60")]
		public Color fogColor;

		[Token(Token = "0x400002C")]
		[FieldOffset(Offset = "0x70")]
		public float fogDensity;

		[Token(Token = "0x400002D")]
		[FieldOffset(Offset = "0x74")]
		public float skyExposure;

		[Token(Token = "0x400002E")]
		[FieldOffset(Offset = "0x78")]
		public Color skyTint;

		[Token(Token = "0x400002F")]
		[FieldOffset(Offset = "0x88")]
		public float skyAtmosphere;

		[Token(Token = "0x4000030")]
		[FieldOffset(Offset = "0x8C")]
		public Color skyGround;

		[Token(Token = "0x4000031")]
		[FieldOffset(Offset = "0x9C")]
		public float sunSize;

		[Token(Token = "0x4000032")]
		[FieldOffset(Offset = "0xA0")]
		public Color horizonGlow;

		[Token(Token = "0x6000014")]
		[Address(RVA = "0x192AC28", Offset = "0x1926C28", Length = "0x74")]
		public Preset()
		{
			_ = 0;
			sunIntensity = 0f;
			// not recovered: Unmanaged memory load: [A201C0]
			_ = 0;
			// not recovered: Unmanaged memory load: [A21310]
			ambientSky = (Color)0;
			// not recovered: Unmanaged memory load: [A1FB00]
			ambientEquator = (Color)0;
			// not recovered: Unmanaged memory load: [A1EDF0]
			ambientGround = (Color)0;
			// not recovered: Unmanaged memory load: [A1EA90]
			fogColor = (Color)0;
			// not recovered: Unmanaged memory load: [A1F1B0]
			skyExposure = 0f;
			// not recovered: Unmanaged memory load: [A214C0]
			_ = 0;
			// not recovered: Unmanaged memory load: [A1FF50]
			_ = 0;
			// not recovered: Unmanaged memory load: [A1CA78]
			_ = 0;
			base._002Ector();
		}
	}

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x20")]
	public Transform viewer;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x28")]
	public Light sun;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x30")]
	public Material skyboxMaterial;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x38")]
	public float transitionTime;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x40")]
	public Preset day;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x48")]
	public Preset night;

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x50")]
	public Preset sunny;

	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x58")]
	public Preset war;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x60")]
	public Preset trench;

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x68")]
	public Preset treeline;

	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x70")]
	public Preset plains;

	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x78")]
	public Preset storm;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x80")]
	public Preset wetTreeline;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x88")]
	public Color flashColor;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x98")]
	private float m__0024WGppCI;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x9C")]
	private float m__0024OrCBuW;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0xA0")]
	public Renderer sunDisc;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0xA8")]
	public float sunDiscDistance;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0xAC")]
	public float sunDiscSize;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0xB0")]
	private NightZone[] m__0024IVYkWz;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0xB8")]
	private SunZone[] m__0024qpRVuG;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0xC0")]
	private WarZone[] m__0024eBNpgR;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024vnTxuA;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0xD0")]
	private WarZone _0024lcpame;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0xD8")]
	private Material _0024FWzkhM;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0xE0")]
	private Material _0024rmOuMZ;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024nlBMfZ;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0xEC")]
	private float _0024dYERMN;

	[Token(Token = "0x17000001")]
	public float _0024ZMneaX
	{
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x192A004", Offset = "0x1926004", Length = "0x58")]
		get
		{
			bool flag = this.m__0024WGppCI < 0f;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)this.m__0024WGppCI > 1.0);
				num = this.m__0024WGppCI;
				if (!flag2)
				{
					num = 1.0;
				}
			}
			double num2 = num + num;
			double num3 = num * 3.0;
			double num4 = num * num2;
			double num5 = num * num4;
			double num6 = num * num3;
			double num7 = num6 - num5;
			double num8 = 1.0 - num7;
			double num9 = num8 * 0.0;
			return (float)num7 + (float)num9;
		}
	}

	[Token(Token = "0x17000002")]
	public float _0024TuhcKq
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x192A05C", Offset = "0x192605C", Length = "0x8")]
		get
		{
			return _0024vnTxuA;
		}
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x19292F8", Offset = "0x19252F8", Length = "0x6C")]
	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			_0024qpRVuG(day);
		}
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1929408", Offset = "0x1925408", Length = "0x6C")]
	private void OnValidate()
	{
		if (!Application.isPlaying)
		{
			_0024qpRVuG(day);
		}
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1929474", Offset = "0x1925474", Length = "0x244")]
	private void Start()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		object obj = this + 32;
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
		// not recovered: Unmanaged memory load: [3CD4818]
		object obj3 = 0;
		// not recovered: Method not found @1F3A9A0
		object obj4 = this + 176;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4820]
		object obj6 = 0;
		// not recovered: Method not found @1F3A9A0
		object obj7 = this + 184;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4828]
		object obj9 = 0;
		// not recovered: Method not found @1F3A9A0
		object obj10 = this + 192;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v158 @ X20_v7-90]
		if ((bool)(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [3CD4810]
			object obj12 = 0;
			Material material = new Material(skyboxMaterial);
			object obj13 = this + 216;
			obj13 = material;
			// not recovered: Method not found @1833880
			RenderSettings.skybox = (Material)obj13;
			object obj14 = 0;
		}
		if ((bool)sunDisc)
		{
			Material material2 = sunDisc.material;
			object obj15 = this + 224;
			obj15 = material2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v155 @ X20_v12-40]
			((Renderer)0).enabled = false;
			object obj14 = 0;
		}
		RenderSettings.ambientMode = AmbientMode.Trilight;
		RenderSettings.fog = true;
		RenderSettings.fogMode = FogMode.ExponentialSquared;
		Preset _ = _0024WGppCI();
		_0024eBNpgR(_);
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1929B9C", Offset = "0x1925B9C", Length = "0xFC")]
	public void _0024TuhcKq()
	{
		if (Application.isPlaying && this.m__0024IVYkWz != null)
		{
			_0024RNniif(out var _, out var _2);
			double num = (_ ? 1.0 : 0.0);
			double num2 = (_2 ? 1.0 : 0.0);
			_0024nlBMfZ = (float)num;
			_0024dYERMN = (float)num2;
			bool flag = _0024rBVOZE();
			bool flag2 = !flag;
			object obj = !flag2;
			object obj2 = ~obj;
			double num3 = ((obj2 != null) ? 0.0 : 1.0);
			_0024vnTxuA = (float)num3;
			bool flag3 = Weather._0024RNniif;
			bool flag4 = !flag3;
			object obj3 = !flag4;
			object obj4 = ~obj3;
			double num4 = ((obj4 != null) ? 0.0 : 1.0);
			this.m__0024WGppCI = (float)num4;
			Preset _3 = _0024WGppCI();
			_0024eBNpgR(_3);
		}
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1929C98", Offset = "0x1925C98", Length = "0x1FC")]
	private void _0024RNniif(out bool _1, out bool _2)
	{
		_1.m_value = false;
		_2.m_value = false;
		if (!viewer)
		{
			return;
		}
		Vector3 position = viewer.position;
		NightZone[] array = this.m__0024IVYkWz;
		object obj = 4;
		Vector3 _3 = default;
		while (true)
		{
			object obj2 = obj - 4;
			if ((nint)obj2 < array.Length)
			{
				bool flag = (nint)obj2 < array.Length;
				object obj3 = !flag;
				if (obj3 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v378 @ X8_v9 (NightZone[])+v308 @ X22_v9*8]
				if ((bool)(UnityEngine.Object)0)
				{
					NightZone[] array2 = this.m__0024IVYkWz;
					bool flag2 = (nint)obj2 < array2.Length;
					object obj4 = !flag2;
					if (obj4 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v301 @ X8_v20 (NightZone[])+v308 @ X22_v9*8]
					if (((Behaviour)0).isActiveAndEnabled)
					{
						NightZone[] array3 = this.m__0024IVYkWz;
						bool flag3 = (nint)obj2 < array3.Length;
						object obj5 = !flag3;
						if (obj5 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v302 @ X8_v21 (NightZone[])+v308 @ X22_v9*8]
						bool flag4 = ((NightZone)0)._0024ODghCo(_3);
						bool flag5 = !flag4;
						object obj6 = !flag5;
						if (obj6 != null)
						{
							_1.m_value = true;
							goto IL_03ca;
						}
					}
				}
				array = this.m__0024IVYkWz;
				obj++;
				bool flag6 = this.m__0024IVYkWz == null;
				object obj7 = !flag6;
				if (obj7 != null)
				{
					continue;
				}
				goto IL_0383;
			}
			goto IL_03ca;
			IL_03ca:
			SunZone[] array4 = this.m__0024qpRVuG;
			object obj8 = 4;
			while (true)
			{
				object obj9 = obj8 - 4;
				if ((nint)obj9 >= array4.Length)
				{
					return;
				}
				bool flag7 = (nint)obj9 < array4.Length;
				object obj10 = !flag7;
				if (obj10 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v136 @ X8_v12 (SunZone[])+v133 @ X21_v7*8]
				if ((bool)(UnityEngine.Object)0)
				{
					SunZone[] array5 = this.m__0024qpRVuG;
					bool flag8 = (nint)obj9 < array5.Length;
					object obj11 = !flag8;
					if (obj11 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v304 @ X8_v15 (SunZone[])+v133 @ X21_v7*8]
					if (((Behaviour)0).isActiveAndEnabled)
					{
						SunZone[] array6 = this.m__0024qpRVuG;
						bool flag9 = (nint)obj9 < array6.Length;
						object obj12 = !flag9;
						if (obj12 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v305 @ X8_v16 (SunZone[])+v133 @ X21_v7*8]
						bool flag10 = ((SunZone)0)._0024zgaomM(_3);
						bool flag11 = !flag10;
						object obj13 = !flag11;
						if (obj13 != null)
						{
							_2.m_value = true;
							return;
						}
					}
				}
				array4 = this.m__0024qpRVuG;
				obj8++;
				bool flag12 = this.m__0024qpRVuG == null;
				object obj14 = !flag12;
				if (obj14 != null)
				{
					continue;
				}
				goto IL_0383;
			}
			break;
			IL_0383:
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1929E94", Offset = "0x1925E94", Length = "0x170")]
	private bool _0024rBVOZE()
	{
		if ((bool)viewer && this.m__0024eBNpgR != null)
		{
			Vector3 position = viewer.position;
			WarZone[] array = this.m__0024eBNpgR;
			object obj = 4;
			Vector3 _ = default;
			while (true)
			{
				object obj2 = obj - 4;
				if ((nint)obj2 >= array.Length)
				{
					break;
				}
				bool flag = (nint)obj2 < array.Length;
				object obj3 = !flag;
				if (obj3 == null)
				{
					// not recovered: Unmanaged memory load: [v127 @ X8_v9 (WarZone[])+v130 @ X20_v9*8]
					if (!(UnityEngine.Object)0)
					{
						goto IL_01ba;
					}
					WarZone[] array2 = this.m__0024eBNpgR;
					bool flag2 = (nint)obj2 < array2.Length;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [v246 @ X8_v13 (WarZone[])+v130 @ X20_v9*8]
						if (!((Behaviour)0).isActiveAndEnabled)
						{
							goto IL_01ba;
						}
						WarZone[] array3 = this.m__0024eBNpgR;
						bool flag3 = (nint)obj2 < array3.Length;
						object obj5 = !flag3;
						if (obj5 == null)
						{
							// not recovered: Unmanaged memory load: [v247 @ X8_v14 (WarZone[])+v130 @ X20_v9*8]
							bool flag4 = ((WarZone)0)._0024OuRpsO(_);
							bool flag5 = !flag4;
							object obj6 = !flag5;
							if (obj6 == null)
							{
								goto IL_01ba;
							}
							WarZone[] array4 = this.m__0024eBNpgR;
							object obj7 = obj - 4;
							bool flag6 = (nint)obj7 < array4.Length;
							object obj8 = !flag6;
							if (obj8 == null)
							{
								object obj9 = this + 208;
								// not recovered: Unmanaged memory load: [v175 @ X8_v15 (WarZone[])+v130 @ X20_v9*8]
								obj9 = 0;
								// not recovered: Method not found @1833880
								return true;
							}
						}
					}
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (byte)(int)ex != 0;
				IL_01ba:
				array = this.m__0024eBNpgR;
				obj++;
				bool flag7 = this.m__0024eBNpgR == null;
				object obj10 = !flag7;
				if (obj10 == null)
				{
					throw new NullReferenceException();
				}
			}
		}
		return false;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x192A064", Offset = "0x1926064", Length = "0x30C")]
	private void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		_0024RNniif(out var _, out var _);
		bool flag = _0024rBVOZE();
		float num = transitionTime;
		bool flag2 = !(transitionTime > 0f);
		float num2 = 1f;
		if (!flag2)
		{
			num = Time.deltaTime;
			num2 = num / transitionTime;
		}
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		float num3 = 0f - num2;
		bool flag3 = !flag;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj = !flag3;
		object obj2 = ~obj;
		double num4 = ((obj2 != null) ? 0.0 : 1.0);
		float num5 = 0f - _0024nlBMfZ;
		double num6 = num4 - (double)_0024vnTxuA;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		bool flag4 = num6 < 0.0;
		object obj3 = num6 ^ num6;
		object obj4 = num6 & obj3;
		bool flag5 = (nint)obj4 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
		bool flag6 = flag4 == flag5;
		object obj5 = !flag6;
		object obj6 = ~obj5;
		float num7 = ((obj6 != null) ? num2 : num3);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FCMGE not yet implemented."
		float num8 = _0024nlBMfZ + num5;
		float num9 = _0024vnTxuA + num7;
		bool flag7 = num3 < num2;
		object obj7 = !flag7;
		float num10 = num3 - num2;
		bool flag8 = num10 == 0f;
		// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
		object obj8 = !flag8;
		object obj9 = obj7 & obj8;
		object obj10 = ~obj9;
		double num11 = ((obj10 != null) ? num4 : ((double)num9));
		bool flag9 = Weather._0024RNniif;
		bool flag10 = !flag9;
		object obj11 = !flag10;
		object obj12 = ~obj11;
		double num12 = ((obj12 != null) ? 0.0 : 1.0);
		double num13 = num12 - (double)this.m__0024WGppCI;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag11 = num13 < 0.0;
		object obj13 = num13 ^ num13;
		object obj14 = num13 & obj13;
		bool flag12 = (nint)obj14 < 0;
		bool flag13 = flag11 == flag12;
		object obj15 = !flag13;
		object obj16 = ~obj15;
		float num14 = ((obj16 != null) ? num2 : num3);
		bool flag14 = num8 < num2;
		object obj17 = !flag14;
		float num15 = num8 - num2;
		bool flag15 = num15 == 0f;
		float num16 = this.m__0024WGppCI + num14;
		object obj18 = !flag15;
		object obj19 = obj17 & obj18;
		object obj20 = ~obj19;
		double num17 = ((obj20 != null) ? num12 : ((double)num16));
		float num18 = Weather._0024RDPaOs;
		float num20;
		if (num18 > 0f)
		{
			float num19 = Weather._0024RDPaOs;
			this.m__0024OrCBuW = num19;
			num20 = 0f;
		}
		else
		{
			float num21 = (this.m__0024OrCBuW = Weather._0024RDPaOs);
			bool flag16 = this.m__0024OrCBuW > 0f;
			num20 = 0f;
			if (!flag16)
			{
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				// not recovered: Unmanaged memory load: [3CD4860]
				object obj21 = 0;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				object obj22 = obj21;
				// not recovered: Unmanaged memory load: [v445 @ X8_v8+98]
				object obj23 = 0;
				float num22 = num21 - num16;
				bool flag17 = num22 < 0f;
				bool flag18 = num22 == 0f;
				object obj24 = num21 ^ num16;
				object obj25 = num21 ^ num22;
				object obj26 = obj24 & obj25;
				bool flag19 = (nint)obj26 < 0;
				bool flag20 = flag17 == flag19;
				object obj27 = !flag18;
				object obj28 = flag20 & obj27;
				object obj29 = ~obj28;
				if (obj29 == null)
				{
					num16 = num21;
				}
				float num23 = num16;
				// not recovered: Unmanaged memory load: [A1DE9C]
				float num24 = num23 * 0f;
				float num25 = num24;
				// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
				float num26 = num25 - 0f;
				bool flag21 = num26 < 0f;
				bool flag22 = num26 == 0f;
				float num27 = num24;
				// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
				object obj30 = num27 ^ 0;
				object obj31 = num24 ^ num26;
				object obj32 = obj30 & obj31;
				bool flag23 = (nint)obj32 < 0;
				bool flag24 = flag21 == flag23;
				object obj33 = !flag22;
				object obj34 = flag24 & obj33;
				object obj35 = ~obj34;
				if (obj35 != null)
				{
					// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
					num24 = 0f;
				}
				bool flag25 = !(this.m__0024WGppCI < num24);
				num20 = 0f;
				if (!flag25)
				{
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					float num28 = num24 - num5;
					bool flag26 = num28 < 0f;
					bool flag27 = num28 == 0f;
					object obj36 = num24 ^ num5;
					object obj37 = num24 ^ num28;
					object obj38 = obj36 & obj37;
					bool flag28 = (nint)obj38 < 0;
					bool flag29 = flag26 == flag28;
					object obj39 = !flag27;
					object obj40 = flag29 & obj39;
					object obj41 = ~obj40;
					if (obj41 != null)
					{
						num24 = num5;
					}
					float num29 = num24;
					// not recovered: Unmanaged memory load: [A1DE9C]
					float num30 = num29 * 0f;
					float num31 = num30;
					// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
					float num32 = num31 - 0f;
					bool flag30 = num32 < 0f;
					bool flag31 = num32 == 0f;
					float num33 = num30;
					// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
					object obj42 = num33 ^ 0;
					object obj43 = num30 ^ num32;
					object obj44 = obj42 & obj43;
					bool flag32 = (nint)obj44 < 0;
					bool flag33 = flag30 == flag32;
					object obj45 = !flag31;
					object obj46 = flag33 & obj45;
					object obj47 = ~obj46;
					if (obj47 != null)
					{
						// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
						num30 = 0f;
					}
					bool flag34 = !(_0024nlBMfZ < num30);
					num20 = 0f;
					if (!flag34)
					{
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						double num34 = (double)num5 - num6;
						bool flag35 = num34 < 0.0;
						bool flag36 = num34 == 0.0;
						object obj48 = (double)num5 ^ num6;
						object obj49 = (double)num5 ^ num34;
						object obj50 = obj48 & obj49;
						bool flag37 = (nint)obj50 < 0;
						bool flag38 = flag35 == flag37;
						object obj51 = !flag36;
						object obj52 = flag38 & obj51;
						object obj53 = ~obj52;
						double num35 = ((obj53 != null) ? num6 : ((double)num5));
						double num36 = num35;
						// not recovered: Unmanaged memory load: [A1DE9C]
						double num37 = num36 * 0.0;
						double num38 = num37;
						// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
						double num39 = num38 - 0.0;
						bool flag39 = num39 < 0.0;
						bool flag40 = num39 == 0.0;
						// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
						object obj54 = num37 ^ 0;
						object obj55 = num37 ^ num39;
						object obj56 = obj54 & obj55;
						bool flag41 = (nint)obj56 < 0;
						bool flag42 = flag39 == flag41;
						object obj57 = !flag40;
						object obj58 = flag42 & obj57;
						object obj59 = ~obj58;
						double num40;
						if (obj59 == null)
						{
							num40 = num37;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
							num40 = 0.0;
						}
						object obj60 = default;
						bool flag43 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj60) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num40);
						num20 = 0f;
						if (!flag43)
						{
							// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
							// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
							// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
							double num41 = num40 - num37;
							bool flag44 = num41 < 0.0;
							bool flag45 = num41 == 0.0;
							object obj61 = num40 ^ num37;
							object obj62 = num40 ^ num41;
							object obj63 = obj61 & obj62;
							bool flag46 = (nint)obj63 < 0;
							bool flag47 = flag44 == flag46;
							object obj64 = !flag45;
							object obj65 = flag47 & obj64;
							object obj66 = ~obj65;
							if (obj66 != null)
							{
								num40 = num37;
							}
							double num42 = num40;
							// not recovered: Unmanaged memory load: [A1DE9C]
							double num43 = num42 * 0.0;
							double num44 = num43;
							// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
							double num45 = num44 - 0.0;
							bool flag48 = num45 < 0.0;
							bool flag49 = num45 == 0.0;
							double num46 = num43;
							// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
							object obj67 = num46 ^ 0;
							object obj68 = num43 ^ num45;
							object obj69 = obj67 & obj68;
							bool flag50 = (nint)obj69 < 0;
							bool flag51 = flag48 == flag50;
							object obj70 = !flag49;
							object obj71 = flag51 & obj70;
							object obj72 = ~obj71;
							if (obj72 != null)
							{
								// not recovered: Unmanaged memory load: [v439 @ X8_v9+4]
								num43 = 0.0;
							}
							bool flag52 = !((double)_0024vnTxuA < num43);
							num20 = 0f;
							if (!flag52)
							{
								bool flag53 = _0024lcpame != _0024lcpame;
								bool flag54 = !flag53;
								num20 = 0f;
								if (flag54)
								{
									return;
								}
							}
						}
					}
				}
			}
		}
		_0024nlBMfZ = num20;
		_0024vnTxuA = (float)num11;
		this.m__0024WGppCI = (float)num17;
		Preset _3 = _0024WGppCI();
		_0024eBNpgR(_3);
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x192A370", Offset = "0x1926370", Length = "0x2B0")]
	private void LateUpdate()
	{
		if (!Application.isPlaying || !sunDisc || !_0024rmOuMZ || !sun || !viewer)
		{
			return;
		}
		double num = (double)_0024dYERMN - 1.0;
		bool flag = num < 0.0;
		bool flag2 = num == 0.0;
		object obj = (double)_0024dYERMN ^ 1.0;
		object obj2 = (double)_0024dYERMN ^ num;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag4;
		object obj5 = obj4 | flag2;
		object obj6 = ~obj5;
		double num2 = ((obj6 != null) ? 1.0 : ((double)_0024dYERMN));
		double num3 = ((!(_0024dYERMN < 0f)) ? num2 : 0.0);
		bool flag5 = _0024nlBMfZ < 0f;
		double num4 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)_0024nlBMfZ > 1.0);
			num4 = _0024nlBMfZ;
			if (!flag6)
			{
				num4 = 1.0;
			}
		}
		double num5 = num4 + num4;
		double num6 = num3 + num3;
		double num7 = num4 * 3.0;
		double num8 = num3 * 3.0;
		double num9 = num4 * num5;
		double num10 = num4 * num7;
		double num11 = num4 * num9;
		double num12 = num3 * num6;
		double num13 = num3 * num12;
		double num14 = num3 * num8;
		double num15 = num10 - num11;
		double num16 = num14 - num13;
		double num17 = 1.0 - num15;
		double num18 = 1.0 - num16;
		double num19 = num17 * 0.0;
		double num20 = num18 * 0.0;
		double num21 = num15 + num19;
		double num22 = num16 + num20;
		double num23 = 1.0 - num21;
		double num24 = num22 * num23;
		double num25 = num24;
		// not recovered: Unmanaged memory load: [A1DFD4]
		double num26 = num25 - 0.0;
		bool flag7 = num26 < 0.0;
		bool flag8 = num26 == 0.0;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj7 = num24 ^ 0;
		object obj8 = num24 ^ num26;
		object obj9 = obj7 & obj8;
		bool flag9 = (nint)obj9 < 0;
		bool flag10 = flag7 == flag9;
		object obj10 = !flag8;
		bool flag11 = (byte)((flag10 & obj10) ? 1 : 0) != 0;
		sunDisc.enabled = flag11;
		if (sunDisc.enabled)
		{
			Transform transform = sun.transform;
			Vector3 forward = transform.forward;
			Transform transform2 = sunDisc.transform;
			Vector3 position = viewer.position;
			double num27 = num16 * (double)sunDiscDistance;
			double num28 = num22 * (double)sunDiscDistance;
			object obj11 = 0.0 - num22;
			// not recovered: Unmanaged memory load: [A1DFD4]
			float num29 = 0f * sunDiscDistance;
			// not recovered: Unmanaged memory load: [A1DFD4]
			Quaternion rotation = (Quaternion)(-0);
			object obj12 = 0.0 - num16;
			// not recovered: Unmanaged memory load: [A1DFD4]
			Vector3 position2 = (Vector3)(0 - num29);
			transform2.position = position2;
			// not recovered: Method not found @1939E7C
			transform2.rotation = rotation;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj13 = 0;
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v373 @ X8_v13+98]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v350 @ X8_v14+C]
			Vector3 localScale = (Vector3)(0 * sunDiscSize);
			transform2.localScale = localScale;
			// not recovered: Unmanaged memory load: [3CD4868]
			object obj16 = 0;
			_0024rmOuMZ.SetFloat((string)obj16, (float)num24);
		}
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x19296B8", Offset = "0x19256B8", Length = "0x25C")]
	private Preset _0024WGppCI()
	{
		bool flag = _0024dYERMN < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_0024dYERMN > 1.0);
			num = _0024dYERMN;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		double num2 = num + num;
		double num3 = num * 3.0;
		double num4 = num * num2;
		double num5 = num * num4;
		double num6 = num * num3;
		double num7 = num6 - num5;
		double num8 = 1.0 - num7;
		double num9 = num8 * 0.0;
		float _ = (float)num7 + (float)num9;
		Preset _2 = _0024IVYkWz(day, sunny, _);
		bool flag3 = this.m__0024WGppCI < 0f;
		double num10 = 0.0;
		if (!flag3)
		{
			bool flag4 = !((double)this.m__0024WGppCI > 1.0);
			num10 = this.m__0024WGppCI;
			if (!flag4)
			{
				num10 = 1.0;
			}
		}
		if (!_0024lcpame)
		{
			goto IL_0205;
		}
		WarZone warZone = _0024lcpame;
		if ((object)_0024lcpame == null)
		{
			goto IL_03cb;
		}
		double num11 = num10 + num10;
		double num12 = num10 * 3.0;
		double num13 = num10 * num11;
		double num14 = num10 * num12;
		double num15 = num10 * num13;
		double num16 = num14 - num15;
		double num17 = 1.0 - num16;
		double num18 = num17 * 0.0;
		float _3 = (float)num16 + (float)num18;
		Preset _4;
		Preset _5;
		Preset _6;
		if (~(warZone.plains ? 1u : 0u) == 0)
		{
			_4 = plains;
			_5 = storm;
		}
		else
		{
			if (~(warZone.treeline ? 1u : 0u) != 0)
			{
				if (~(warZone.trench ? 1u : 0u) != 0)
				{
					goto IL_0205;
				}
				_6 = trench;
				goto IL_04fd;
			}
			_4 = treeline;
			_5 = wetTreeline;
		}
		Preset preset = _0024IVYkWz(_4, _5, _3);
		_6 = preset;
		goto IL_04fd;
		IL_03cb:
		return (Preset)(object)new NullReferenceException();
		IL_04fd:
		bool flag5 = _0024vnTxuA < 0f;
		double num19 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)_0024vnTxuA > 1.0);
			num19 = _0024vnTxuA;
			if (!flag6)
			{
				num19 = 1.0;
			}
		}
		double num20 = num19 + num19;
		double num21 = num19 * 3.0;
		double num22 = num19 * num20;
		double num23 = num19 * num22;
		double num24 = num19 * num21;
		double num25 = num24 - num23;
		double num26 = 1.0 - num25;
		double num27 = num26 * 0.0;
		float _7 = (float)num25 + (float)num27;
		Preset preset2 = _0024IVYkWz(_2, _6, _7);
		bool flag7 = !(this.m__0024OrCBuW > 0f);
		Preset _8 = preset2;
		if (!flag7)
		{
			bool flag8 = _0024lcpame;
			bool flag9 = !flag8;
			_8 = preset2;
			if (!flag9)
			{
				WarZone warZone2 = _0024lcpame;
				if ((object)_0024lcpame == null)
				{
					goto IL_03cb;
				}
				bool flag10 = (byte)(~(warZone2.plains ? 1u : 0u)) != 0;
				_8 = preset2;
				if (!flag10)
				{
					Preset preset3 = _0024OrCBuW(preset2, this.m__0024OrCBuW);
					_8 = preset3;
				}
			}
		}
		bool flag11 = _0024nlBMfZ < 0f;
		double num28 = 0.0;
		if (!flag11)
		{
			double num29 = (double)_0024nlBMfZ - 1.0;
			bool flag12 = num29 < 0.0;
			bool flag13 = num29 == 0.0;
			object obj = (double)_0024nlBMfZ ^ 1.0;
			object obj2 = (double)_0024nlBMfZ ^ num29;
			object obj3 = obj & obj2;
			bool flag14 = (nint)obj3 < 0;
			bool flag15 = flag12 == flag14;
			object obj4 = !flag15;
			object obj5 = obj4 | flag13;
			object obj6 = ~obj5;
			num28 = ((obj6 != null) ? 1.0 : ((double)_0024nlBMfZ));
		}
		double num30 = num28 + num28;
		double num31 = num28 * 3.0;
		double num32 = num28 * num30;
		double num33 = num28 * num32;
		double num34 = num28 * num31;
		double num35 = num34 - num33;
		double num36 = 1.0 - num35;
		double num37 = num36 * 0.0;
		float _9 = (float)num35 + (float)num37;
		return _0024IVYkWz(_8, night, _9);
		IL_0205:
		_6 = war;
		goto IL_04fd;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x192AA58", Offset = "0x1926A58", Length = "0x1D0")]
	private Preset _0024OrCBuW(Preset _1, float _2)
	{
		Vector3 vector = Weather._0024yOjqiO;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		Preset preset = _0024IVYkWz(_1, _1, 0f);
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+98]
		object obj3 = 0;
		Vector3 forward = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
		Quaternion rotation = default;
		Vector3 vector2 = Quaternion.Internal_ToEulerRad(in rotation);
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DB54]
		Vector3 vector3 = (Vector3)(num * 0);
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+20]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj4 = num2 * 0;
		// not recovered: Unmanaged memory load: [A1DB54]
		object obj6 = default;
		object obj5 = obj6 * 0;
		Vector3 vector4 = Quaternion.Internal_MakePositive(vector3);
		if (preset != null)
		{
			preset.sunRotation = vector3;
			if (_1 != null)
			{
				bool flag = _2 < 0f;
				float num3 = _2 * 1.5f;
				float sunIntensity = num3 + _1.sunIntensity;
				preset.sunIntensity = sunIntensity;
				if (flag || !((double)_2 > 1.0))
				{
					object obj7 = flashColor - _1.sunColor;
					object obj9 = default;
					object obj8 = obj7 * obj9;
					Color sunColor = _1.sunColor + obj8;
					preset.sunColor = sunColor;
					object obj10 = flashColor * obj9;
					Color ambientSky = _1.ambientSky + obj10;
					preset.ambientSky = ambientSky;
					object obj11 = flashColor * obj9;
					Color ambientEquator = _1.ambientEquator + obj11;
					preset.ambientEquator = ambientEquator;
					object obj12 = flashColor * obj9;
					Color ambientGround = _1.ambientGround + obj12;
					preset.ambientGround = ambientGround;
					object obj13 = flashColor * obj9;
					Color fogColor = _1.fogColor + obj13;
					float num4 = _2;
					// not recovered: Unmanaged memory load: [A1D960]
					float num5 = num4 * 0f;
					preset.fogColor = fogColor;
					float skyExposure = num5 + _1.skyExposure;
					preset.skyExposure = skyExposure;
					return preset;
				}
			}
		}
		return (Preset)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x192A620", Offset = "0x1926620", Length = "0x438")]
	private static Preset _0024IVYkWz(Preset _1, Preset _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD4878]
		object obj = 0;
		Preset preset = new Preset();
		object obj4 = default;
		object obj12 = default;
		if (_1 != null && _2 != null)
		{
			bool flag = _3 < 0f;
			double num = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)_3 > 1.0);
				num = _3;
				if (!flag2)
				{
					num = 1.0;
				}
			}
			if (preset != null)
			{
				bool flag3 = _3 < 0f;
				float num2 = _2.sunIntensity - _1.sunIntensity;
				double num3 = (double)num2 * num;
				double num4 = (double)_1.sunIntensity + num3;
				preset.sunIntensity = (float)num4;
				object obj2 = default;
				object obj5 = default;
				if (flag3 || !((double)_3 > 1.0))
				{
					obj2 = _2.sunColor - _1.sunColor;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj3 = obj2 * obj4;
					Color sunColor = _1.sunColor + obj3;
					preset.sunColor = sunColor;
					Vector3 euler = default;
					Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
					// not recovered: Unmanaged memory load: [_2 @ X1 (DayNightAtmosphere+Preset)+2C]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					obj5 = num5 * 0;
					Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
					Quaternion a = default;
					Quaternion b = default;
					Quaternion quaternion3 = Quaternion.Internal_Slerp(in a, in b, _3);
				}
				Quaternion rotation = default;
				Vector3 vector = Quaternion.Internal_ToEulerRad(in rotation);
				// not recovered: Unmanaged memory load: [A1DB54]
				Vector3 vector2 = (Vector3)(_3 * 0);
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [A1DB54]
				object obj7 = obj6 * 0;
				object obj8 = obj2;
				// not recovered: Unmanaged memory load: [A1DB54]
				object obj9 = obj8 * 0;
				Vector3 vector3 = Quaternion.Internal_MakePositive(vector2);
				bool flag4 = _3 < 0f;
				preset.sunRotation = vector2;
				if (flag4 || !((double)_3 > 1.0))
				{
					object obj10 = _2.ambientSky - _1.ambientSky;
					bool flag5 = _3 < 0f;
					object obj11 = obj10 * obj12;
					Color ambientSky = _1.ambientSky + obj11;
					preset.ambientSky = ambientSky;
					if (flag5)
					{
						goto IL_05bb;
					}
				}
				if ((double)_3 > 1.0)
				{
					goto IL_01ee;
				}
				goto IL_05bb;
			}
		}
		goto IL_0468;
		IL_06e1:
		float skyExposure;
		float skyExposure2;
		float num6 = skyExposure - skyExposure2;
		bool flag6 = _3 < 0f;
		double num8;
		double num7 = (double)num6 * num8;
		double num9 = (double)skyExposure2 + num7;
		preset.skyExposure = (float)num9;
		double num10;
		if (flag6 || !((double)_3 > 1.0))
		{
			object obj13 = _2.skyTint - _1.skyTint;
			bool flag7 = _3 < 0f;
			object obj14 = obj13 * obj12;
			Color skyTint = _1.skyTint + obj14;
			preset.skyTint = skyTint;
			num10 = 0.0;
			if (flag7)
			{
				goto IL_081b;
			}
		}
		bool flag8 = !((double)_3 > 1.0);
		num10 = _3;
		if (!flag8)
		{
			num10 = 1.0;
		}
		goto IL_081b;
		IL_08ec:
		float num11 = _2.sunSize - _1.sunSize;
		bool flag9 = _3 < 0f;
		double num13;
		double num12 = (double)num11 * num13;
		double num14 = (double)_1.sunSize + num12;
		preset.sunSize = (float)num14;
		if (flag9 || !((double)_3 > 1.0))
		{
			object obj15 = _2.horizonGlow - _1.horizonGlow;
			object obj16 = obj15 * obj4;
			Color horizonGlow = _1.horizonGlow + obj16;
			preset.horizonGlow = horizonGlow;
			return preset;
		}
		goto IL_0468;
		IL_01ee:
		if ((double)_3 > 1.0)
		{
			goto IL_020d;
		}
		goto IL_061c;
		IL_061c:
		object obj17 = _2.ambientGround - _1.ambientGround;
		bool flag10 = _3 < 0f;
		object obj19 = default;
		object obj18 = obj17 * obj19;
		Color ambientGround = _1.ambientGround + obj18;
		preset.ambientGround = ambientGround;
		if (!flag10)
		{
			goto IL_020d;
		}
		goto IL_067d;
		IL_05bb:
		object obj20 = _2.ambientEquator - _1.ambientEquator;
		bool flag11 = _3 < 0f;
		object obj21 = obj20 * obj12;
		Color ambientEquator = _1.ambientEquator + obj21;
		preset.ambientEquator = ambientEquator;
		if (!flag11)
		{
			goto IL_01ee;
		}
		goto IL_061c;
		IL_020d:
		if ((double)_3 > 1.0)
		{
			goto IL_022c;
		}
		goto IL_067d;
		IL_081b:
		float num15 = _2.skyAtmosphere - _1.skyAtmosphere;
		bool flag12 = _3 < 0f;
		double num16 = (double)num15 * num10;
		double num17 = (double)_1.skyAtmosphere + num16;
		preset.skyAtmosphere = (float)num17;
		if (flag12 || !((double)_3 > 1.0))
		{
			object obj22 = _2.skyGround - _1.skyGround;
			bool flag13 = _3 < 0f;
			object obj23 = obj22 * obj12;
			Color skyGround = _1.skyGround + obj23;
			preset.skyGround = skyGround;
			num13 = 0.0;
			if (flag13)
			{
				goto IL_08ec;
			}
		}
		bool flag14 = !((double)_3 > 1.0);
		num13 = _3;
		if (!flag14)
		{
			num13 = 1.0;
		}
		goto IL_08ec;
		IL_022c:
		float num18 = _2.fogDensity - _1.fogDensity;
		float num19 = num18 * 0f;
		float fogDensity = _1.fogDensity + num19;
		preset.fogDensity = fogDensity;
		skyExposure2 = _1.skyExposure;
		skyExposure = _2.skyExposure;
		num8 = 0.0;
		goto IL_06e1;
		IL_067d:
		object obj24 = _2.fogColor - _1.fogColor;
		object obj25 = obj24 * obj4;
		Color fogColor = _1.fogColor + obj25;
		preset.fogColor = fogColor;
		if (!(_3 < 0f))
		{
			float num20 = _2.fogDensity - _1.fogDensity;
			float num21 = _3 - 1f;
			bool flag15 = num21 < 0f;
			bool flag16 = num21 == 0f;
			object obj26 = (double)_3 ^ 1.0;
			object obj27 = _3 ^ num21;
			object obj28 = obj26 & obj27;
			bool flag17 = (nint)obj28 < 0;
			bool flag18 = flag15 == flag17;
			object obj29 = !flag16;
			object obj30 = flag18 & obj29;
			object obj31 = ~obj30;
			float num22 = ((obj31 != null) ? _3 : 1f);
			float num23 = num22 * num20;
			float fogDensity2 = _1.fogDensity + num23;
			preset.fogDensity = fogDensity2;
			skyExposure2 = _1.skyExposure;
			skyExposure = _2.skyExposure;
			bool flag19 = (double)_3 > 1.0;
			num8 = 1.0;
			if (!flag19)
			{
				num8 = _3;
			}
			goto IL_06e1;
		}
		goto IL_022c;
		IL_0468:
		return (Preset)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1929364", Offset = "0x1925364", Length = "0xA4")]
	private static void _0024qpRVuG(Preset _1)
	{
		// not recovered: Unmanaged memory load: [3CD4800]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47F8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4808]
		object obj3 = 0;
		Shader.SetGlobalColor((string)obj, _1.skyTint);
		Shader.SetGlobalFloat((string)obj2, _1.skyExposure);
		Shader.SetGlobalColor((string)obj3, _1.horizonGlow);
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1929914", Offset = "0x1925914", Length = "0x288")]
	private void _0024eBNpgR(Preset _1)
	{
		if ((bool)sun)
		{
			sun.intensity = _1.sunIntensity;
			sun.color = _1.sunColor;
			Transform transform = sun.transform;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			Quaternion rotation = (Quaternion)(_1.sunRotation * _1.sunColor);
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			transform.rotation = rotation;
		}
		RenderSettings.ambientSkyColor = _1.ambientSky;
		RenderSettings.ambientEquatorColor = _1.ambientEquator;
		RenderSettings.ambientGroundColor = _1.ambientGround;
		RenderSettings.fogColor = _1.fogColor;
		RenderSettings.fogDensity = _1.fogDensity;
		_0024qpRVuG(_1);
		if ((bool)_0024FWzkhM)
		{
			// not recovered: Unmanaged memory load: [3CD4858]
			object obj = 0;
			_0024FWzkhM.SetColor((string)obj, _1.skyTint);
			// not recovered: Unmanaged memory load: [3CD4850]
			object obj2 = 0;
			_0024FWzkhM.SetFloat((string)obj2, _1.skyExposure);
			// not recovered: Unmanaged memory load: [3CD4840]
			object obj3 = 0;
			_0024FWzkhM.SetColor((string)obj3, _1.skyTint);
			// not recovered: Unmanaged memory load: [3CD4838]
			object obj4 = 0;
			_0024FWzkhM.SetFloat((string)obj4, _1.skyAtmosphere);
			// not recovered: Unmanaged memory load: [3CD4830]
			object obj5 = 0;
			_0024FWzkhM.SetColor((string)obj5, _1.skyGround);
			// not recovered: Unmanaged memory load: [3CD4848]
			object obj6 = 0;
			_0024FWzkhM.SetFloat((string)obj6, _1.sunSize);
		}
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x192AC9C", Offset = "0x1926C9C", Length = "0x4BC")]
	public DayNightAtmosphere()
	{
		// not recovered: Unmanaged memory load: [3CD4878]
		object obj = 0;
		transitionTime = 2f;
		Preset preset = new Preset();
		object obj2 = this + 64;
		obj2 = preset;
		// not recovered: Method not found @1833880
		Preset preset2 = new Preset();
		// not recovered: Unmanaged memory load: [A202F0]
		preset2.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A1FB10]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F5C0]
		preset2.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A20F80]
		preset2.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A1FD10]
		preset2.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A1E530]
		preset2.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1FB20]
		preset2.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1E070]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EE00]
		_ = 0;
		object obj3 = this + 72;
		obj3 = preset2;
		// not recovered: Method not found @1833880
		Preset preset3 = new Preset();
		// not recovered: Unmanaged memory load: [A1E930]
		preset3.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A20300]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EAA0]
		preset3.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A20F90]
		preset3.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A21320]
		preset3.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A214D0]
		preset3.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1EBB0]
		preset3.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A21610]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FD20]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FF60]
		preset3.horizonGlow = (Color)0;
		object obj4 = this + 80;
		obj4 = preset3;
		// not recovered: Method not found @1833880
		Preset preset4 = new Preset();
		// not recovered: Unmanaged memory load: [A1E3B0]
		preset4.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A20630]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EBC0]
		preset4.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A20490]
		preset4.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A1EFE0]
		preset4.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A207E0]
		preset4.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A20A20]
		preset4.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A204A0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A21330]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E1F0]
		preset4.horizonGlow = (Color)0;
		object obj5 = this + 88;
		obj5 = preset4;
		// not recovered: Method not found @1833880
		Preset preset5 = new Preset();
		// not recovered: Unmanaged memory load: [A1E080]
		preset5.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A1E200]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20FA0]
		preset5.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A1FF70]
		preset5.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A20640]
		preset5.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A1EE10]
		preset5.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1E090]
		preset5.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1FD30]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E210]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F1C0]
		preset5.horizonGlow = (Color)0;
		object obj6 = this + 96;
		obj6 = preset5;
		// not recovered: Method not found @1833880
		Preset preset6 = new Preset();
		// not recovered: Unmanaged memory load: [A1F770]
		preset6.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A214E0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20FB0]
		preset6.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A20310]
		preset6.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A1F450]
		preset6.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A21820]
		preset6.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1E750]
		preset6.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1EAB0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FB30]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FD40]
		preset6.horizonGlow = (Color)0;
		object obj7 = this + 104;
		obj7 = preset6;
		// not recovered: Method not found @1833880
		Preset preset7 = new Preset();
		// not recovered: Unmanaged memory load: [A1E0A0]
		preset7.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A1FF80]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F780]
		preset7.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A1F790]
		preset7.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A1F5D0]
		preset7.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A1FF90]
		preset7.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1EE20]
		preset7.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1FB40]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FD50]
		_ = 0;
		// not recovered: Unmanaged memory load: [A204B0]
		preset7.horizonGlow = (Color)0;
		object obj8 = this + 112;
		obj8 = preset7;
		// not recovered: Method not found @1833880
		Preset preset8 = new Preset();
		// not recovered: Unmanaged memory load: [A214F0]
		preset8.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A1EAC0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F7A0]
		preset8.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A1F7B0]
		preset8.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A21830]
		preset8.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A1F7C0]
		preset8.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1F980]
		preset8.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1F990]
		_ = 0;
		// not recovered: Unmanaged memory load: [A21620]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20D80]
		preset8.horizonGlow = (Color)0;
		object obj9 = this + 120;
		obj9 = preset8;
		// not recovered: Method not found @1833880
		Preset preset9 = new Preset();
		// not recovered: Unmanaged memory load: [A21840]
		preset9.sunIntensity = 0f;
		// not recovered: Unmanaged memory load: [A20D90]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E940]
		preset9.ambientSky = (Color)0;
		// not recovered: Unmanaged memory load: [A21850]
		preset9.ambientEquator = (Color)0;
		// not recovered: Unmanaged memory load: [A20650]
		preset9.ambientGround = (Color)0;
		// not recovered: Unmanaged memory load: [A1E940]
		preset9.fogColor = (Color)0;
		// not recovered: Unmanaged memory load: [A20A30]
		preset9.fogDensity = 0f;
		// not recovered: Unmanaged memory load: [A1EAD0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1F9A0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EE30]
		preset9.horizonGlow = (Color)0;
		object obj10 = this + 128;
		obj10 = preset9;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A204C0]
		flashColor = (Color)0;
		// not recovered: Unmanaged memory load: [A1D4A0]
		sunDiscDistance = 0f;
		base._002Ector();
	}
}
