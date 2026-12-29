using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[Token(Token = "0x200022B")]
public class WindAmbience : MonoBehaviour
{
	[Token(Token = "0x4001752")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip ambienceClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4001753")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Range(0f, 1f)]
	[Token(Token = "0x4001754")]
	[FieldOffset(Offset = "0x2C")]
	public float gustVolumeSwell;

	[Token(Token = "0x4001755")]
	[FieldOffset(Offset = "0x30")]
	public float gustSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4001756")]
	[FieldOffset(Offset = "0x34")]
	public float gustAmount;

	[Token(Token = "0x4001757")]
	[FieldOffset(Offset = "0x38")]
	public float grassGustBoost;

	[HideInInspector]
	[Token(Token = "0x4001758")]
	[FieldOffset(Offset = "0x3C")]
	public float zoneVolume;

	[Token(Token = "0x4001759")]
	[FieldOffset(Offset = "0x40")]
	public float quietFadeTime;

	[Token(Token = "0x400175A")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024MpPALT;

	[Token(Token = "0x400175B")]
	[FieldOffset(Offset = "0x50")]
	private float _0024LyDLoO;

	[Token(Token = "0x400175C")]
	[FieldOffset(Offset = "0x58")]
	private System.Random _0024ipxkUj;

	[Token(Token = "0x400175D")]
	[FieldOffset(Offset = "0x60")]
	private float _0024yMzcML;

	[Token(Token = "0x400175E")]
	[FieldOffset(Offset = "0x64")]
	private float _0024VdServ;

	[Token(Token = "0x400175F")]
	[FieldOffset(Offset = "0x68")]
	private float _0024RUFgve;

	[Token(Token = "0x600127E")]
	[Address(RVA = "0x1A62A08", Offset = "0x1A5EA08", Length = "0x130")]
	public void _0024yfyhXf()
	{
		object obj = this + 72;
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
		bool flag3 = (UnityEngine.Object)obj;
		bool flag4 = !flag3;
		double num = 1.0;
		if (!flag4)
		{
			Vector3 position = ((Transform)obj).position;
			bool flag5 = QuietZone._0024rrQcXg((Vector3)1.0);
			bool flag6 = !flag5;
			object obj3 = !flag6;
			object obj4 = ~obj3;
			num = ((obj4 != null) ? 1.0 : 0.0);
		}
		zoneVolume = (float)num;
	}

	[Token(Token = "0x600127F")]
	[Address(RVA = "0x1A62B38", Offset = "0x1A5EB38", Length = "0xF4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD76D8]
		object obj = 0;
		float value = UnityEngine.Random.value;
		float num = value * 1.1204035E+09f;
		_0024RUFgve = num;
		// not recovered: Method not found @1E45870
		AudioSource audioSource = default;
		audioSource.clip = ambienceClip;
		audioSource.loop = true;
		audioSource.playOnAwake = true;
		audioSource.spatialBlend = 0f;
		bool flag = ambienceClip;
		bool flag2 = !flag;
		float num2 = 1f;
		if (!flag2)
		{
			num2 = volume;
		}
		audioSource.volume = num2;
	}

	[Token(Token = "0x6001280")]
	[Address(RVA = "0x1A62C2C", Offset = "0x1A5EC2C", Length = "0xF8")]
	private void Start()
	{
		// not recovered: Unmanaged memory load: [3CD76D8]
		object obj = 0;
		// not recovered: Method not found @1E45870
		AudioSource audioSource = default;
		if ((bool)ambienceClip)
		{
			float length = ambienceClip.length;
			float num = length;
			// not recovered: Unmanaged memory load: [A1D790]
			float maxInclusive = num * 0f;
			float time = UnityEngine.Random.Range(0f, maxInclusive);
			audioSource.time = time;
		}
		if (!audioSource.isPlaying)
		{
			audioSource.Play();
		}
	}

	[Token(Token = "0x6001281")]
	[Address(RVA = "0x1A62D24", Offset = "0x1A5ED24", Length = "0x2EC")]
	private void Update()
	{
		object obj = this + 72;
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
		bool flag3 = (UnityEngine.Object)obj;
		bool flag4 = !flag3;
		double num = 1.0;
		object obj3 = 0;
		if (!flag4)
		{
			Vector3 position = ((Transform)obj).position;
			Vector3 _ = default;
			bool flag5 = QuietZone._0024rrQcXg(_);
			bool flag6 = !flag5;
			object obj4 = !flag6;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				num = 0.0;
				obj3 = 0;
			}
			else
			{
				num = 1.0;
				obj3 = 0;
			}
		}
		float deltaTime = Time.deltaTime;
		float num2 = quietFadeTime;
		float num3 = quietFadeTime;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if (num3 < 0f)
		{
			// not recovered: Unmanaged memory load: [A1DBB4]
			num2 = 0f;
		}
		float num4 = deltaTime / num2;
		double num5 = num - (double)zoneVolume;
		bool flag7 = num5 < 0.0;
		object obj6 = num5 ^ num5;
		object obj7 = num5 & obj6;
		bool flag8 = (nint)obj7 < 0;
		float num6 = 0f - num4;
		bool flag9 = flag7 == flag8;
		object obj8 = !flag9;
		object obj9 = ~obj8;
		float num7 = ((obj9 != null) ? num4 : num6);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num8 = zoneVolume + num7;
		bool flag10 = num6 < num4;
		object obj10 = !flag10;
		float num9 = num6 - num4;
		bool flag11 = num9 == 0f;
		object obj11 = !flag11;
		object obj12 = obj10 & obj11;
		object obj13 = ~obj12;
		double num10 = ((obj13 != null) ? num : ((double)num8));
		zoneVolume = (float)num10;
		float time = Time.time;
		float num11 = time * gustSpeed;
		float x = num11 + _0024RUFgve;
		// not recovered: Unmanaged memory load: [A1D978]
		float num12 = Mathf.PerlinNoise(x, 0f);
		bool flag12 = num12 < 0f;
		double num13 = 0.0;
		if (!flag12)
		{
			bool flag13 = !((double)num12 > 1.0);
			num13 = num12;
			if (!flag13)
			{
				num13 = 1.0;
			}
		}
		double num14 = num13 + num13;
		double num15 = num13 * 3.0;
		double num16 = num13 * num14;
		double num17 = num13 * num16;
		double num18 = num13 * num15;
		double num19 = num18 - num17;
		double num20 = 1.0 - num19;
		double num21 = num20 * 0.0;
		double num22 = num19 + num21;
		// not recovered: Unmanaged memory load: [3CD8608]
		object obj14 = 0;
		double num23 = 1.0 - (double)gustAmount;
		bool flag14 = num22 < 0.0;
		double num24 = 0.0;
		if (!flag14)
		{
			bool flag15 = !(num22 > 1.0);
			num24 = num22;
			if (!flag15)
			{
				num24 = 1.0;
			}
		}
		double num25 = 1.0 - num23;
		double num26 = num25 * num24;
		double num27 = num23 + num26;
		// not recovered: Method not found @18338EC
		_0024LyDLoO = (float)num27;
		double num28 = num22;
		// not recovered: Unmanaged memory load: [A1D7FC]
		double num29 = num28 + 0.0;
		if (num29 < 0.0)
		{
			num29 = 0.0;
		}
		float value = (float)num29 * grassGustBoost;
		Shader.SetGlobalFloat((string)obj14, value);
		if (!ambienceClip)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD76D8]
		object obj15 = 0;
		// not recovered: Method not found @1E45870
		bool flag16 = num22 < 0.0;
		double num30 = 0.0;
		if (!flag16)
		{
			bool flag17 = !(num22 > 1.0);
			num30 = num22;
			if (!flag17)
			{
				num30 = 1.0;
			}
		}
		double num31 = 1.0 - (double)gustVolumeSwell;
		double num32 = 1.0 - num31;
		double num33 = num32 * num30;
		double num34 = num31 + num33;
		float num35 = volume * zoneVolume;
		float num36 = num35 * (float)num34;
		AudioSource audioSource = default;
		audioSource.volume = num36;
	}

	[Token(Token = "0x6001282")]
	[Address(RVA = "0x1A63010", Offset = "0x1A5F010", Length = "0x48")]
	private void OnDisable()
	{
		// not recovered: Method not found @3AE3A68
	}

	[Token(Token = "0x6001283")]
	[Address(RVA = "0x1A63058", Offset = "0x1A5F058", Length = "0x1B0")]
	private void OnAudioFilterRead(float[] _1, int _2)
	{
		bool flag = ambienceClip;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Method not found @18338EC
		bool flag3 = _0024LyDLoO < 0f;
		double num = 0.0;
		if (!flag3)
		{
			bool flag4 = !((double)_0024LyDLoO > 1.0);
			num = _0024LyDLoO;
			if (!flag4)
			{
				num = 1.0;
			}
		}
		if (_1.Length < 1)
		{
			return;
		}
		object obj2 = _1 + 32;
		double num2 = (double)_0024LyDLoO * 7.0;
		double num3 = num;
		// not recovered: Unmanaged memory load: [A1D75C]
		double num4 = num3 * 0.0;
		double num5 = num2 * (double)volume;
		double num6 = num4;
		// not recovered: Unmanaged memory load: [A1DFDC]
		double num7 = num6 + 0.0;
		double num8 = num5 * (double)zoneVolume;
		object obj3 = 0;
		do
		{
			System.Random random = _0024ipxkUj;
			nint num9 = (nint)random;
			// not recovered: Indirect call: [v308 @ X8_v10 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
			double num10 = num4 + num4;
			double num11 = num10 + -1.0;
			double num12 = num11 - (double)_0024yMzcML;
			double num13 = num7 * num12;
			num5 = (double)_0024yMzcML + num13;
			double num14 = num5 - (double)_0024VdServ;
			double num15 = num7 * num14;
			num4 = (double)_0024VdServ + num15;
			_0024yMzcML = (float)num5;
			_0024VdServ = (float)num4;
			if (_2 >= 1)
			{
				num4 = num8 * num4;
				object obj4 = obj3 << 32;
				object obj5 = obj3;
				int num16 = _2;
				bool flag6;
				do
				{
					bool flag5 = (nint)obj5 < _1.Length;
					object obj6 = !flag5;
					if (obj6 == null)
					{
						object obj7 = obj4 >> 30;
						num16--;
						obj4 += 4294967296L;
						object obj8 = obj5 + 1;
						double num17 = num4;
						// not recovered: Unmanaged memory load: [v148 @ X22_v7+v72 @ X11_v4]
						num5 = num17 + 0.0;
						flag6 = num16 != 1;
						obj5 = obj8;
						continue;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					throw new NullReferenceException();
				}
				while (flag6);
			}
			obj3 += _2;
		}
		while ((nint)obj3 < _1.Length);
	}

	[Token(Token = "0x6001284")]
	[Address(RVA = "0x1A63208", Offset = "0x1A5F208", Length = "0x98")]
	public WindAmbience()
	{
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj = 0;
		quietFadeTime = 2.5f;
		// not recovered: Unmanaged memory load: [A211D0]
		volume = 0f;
		// not recovered: Unmanaged memory load: [A1CBF0]
		grassGustBoost = 0f;
		// not recovered: Method not found @18338EC
		_0024LyDLoO = 0.5f;
		System.Random random = new System.Random();
		object obj2 = this + 88;
		obj2 = random;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
