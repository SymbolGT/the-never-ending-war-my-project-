using System;
using UnityEngine;

[Token(Token = "0x2000215")]
public class WarAmbience : MonoBehaviour
{
	[Token(Token = "0x400162A")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x400162B")]
	[FieldOffset(Offset = "0x28")]
	public float volume = 0.12f;

	[Token(Token = "0x400162C")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip trenchClip;

	[Range(0f, 1f)]
	[Token(Token = "0x400162D")]
	[FieldOffset(Offset = "0x38")]
	public float trenchVolume = 0.3f;

	[Token(Token = "0x400162E")]
	[FieldOffset(Offset = "0x3C")]
	public bool duringMatches = true;

	[Token(Token = "0x400162F")]
	[FieldOffset(Offset = "0x40")]
	public float fadeTime = 2.5f;

	[Token(Token = "0x4001630")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024QaGmAo;

	[Token(Token = "0x4001631")]
	[FieldOffset(Offset = "0x50")]
	private AudioSource _0024mQYxBn;

	[Token(Token = "0x4001632")]
	[FieldOffset(Offset = "0x58")]
	private float _0024CiceOF;

	[Token(Token = "0x60011A0")]
	[Address(RVA = "0x1A2A044", Offset = "0x1A26044", Length = "0x13C")]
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
		object obj = this + 72;
		obj = transform;
		// not recovered: Method not found @1833880
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj2 = 0;
		// not recovered: Method not found @1E8AC94
		object obj3 = this + 80;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		((AudioSource)obj3).playOnAwake = false;
		((AudioSource)obj3).loop = true;
		((AudioSource)obj3).spatialBlend = 0f;
		((AudioSource)obj3).bypassReverbZones = true;
		((AudioSource)obj3).volume = 0f;
	}

	[Token(Token = "0x60011A1")]
	[Address(RVA = "0x1A2A180", Offset = "0x1A26180", Length = "0x3C0")]
	private void Update()
	{
		if (!_0024mQYxBn)
		{
			return;
		}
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
		WarZone warZone2;
		object obj6;
		if ((bool)(UnityEngine.Object)obj)
		{
			Vector3 position = ((Transform)obj).position;
			Vector3 _ = default;
			WarZone warZone = WarZone._0024dIlSQi(_);
			bool flag3 = warZone;
			bool flag4 = !flag3;
			warZone2 = warZone;
			if (!flag4)
			{
				bool flag5 = (byte)(~(warZone.trench ? 1u : 0u)) != 0;
				object obj3 = !flag5;
				if (obj3 == null)
				{
					bool flag6 = (byte)(~(warZone.treeline ? 1u : 0u)) != 0;
					object obj4 = !flag6;
					if (obj4 == null)
					{
						bool flag7 = (byte)(~(warZone.plains ? 1u : 0u)) != 0;
						warZone2 = warZone;
						if (flag7)
						{
							goto IL_0263;
						}
					}
				}
				object obj5 = this + 48;
				bool flag8 = (UnityEngine.Object)obj5;
				obj6 = obj5 - 16;
				bool flag9 = !flag8;
				object obj7 = !flag9;
				object obj8 = ~obj7;
				if (obj8 == null)
				{
					obj6 = obj5;
				}
				warZone2 = warZone;
				goto IL_0845;
			}
		}
		else
		{
			bool flag10 = (UnityEngine.Object)null;
			bool flag11 = !flag10;
			object obj9 = !flag11;
			warZone2 = null;
			if (obj9 != null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_0263;
		IL_0263:
		obj6 = this + 32;
		goto IL_0845;
		IL_02a7:
		object obj11;
		if (_0024mQYxBn.isPlaying)
		{
			AudioClip audioClip = _0024mQYxBn.clip;
			bool flag12 = audioClip != (UnityEngine.Object)obj6;
			object obj10 = (flag12 ? 1 : 0) ^ 1;
			obj11 &= obj10;
		}
		float deltaTime = Time.deltaTime;
		bool flag13 = obj11 == null;
		object obj12 = !flag13;
		object obj13 = ~obj12;
		double num = ((obj13 != null) ? 0.0 : 1.0);
		float num2 = fadeTime;
		// not recovered: Unmanaged memory load: [A1DDC8]
		float num3;
		if (num2 < 0f)
		{
			// not recovered: Unmanaged memory load: [A1DDC8]
			num3 = 0f;
		}
		else
		{
			num3 = fadeTime;
		}
		float num4 = deltaTime / num3;
		double num5 = num - (double)_0024CiceOF;
		bool flag14 = num5 < 0.0;
		object obj14 = num5 ^ num5;
		object obj15 = num5 & obj14;
		bool flag15 = (nint)obj15 < 0;
		float num6 = 0f - num4;
		bool flag16 = flag14 == flag15;
		object obj16 = !flag16;
		object obj17 = ~obj16;
		float num7 = ((obj17 != null) ? num4 : num6);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num8 = _0024CiceOF + num7;
		bool flag17 = num6 < num4;
		object obj18 = !flag17;
		float num9 = num6 - num4;
		bool flag18 = num9 == 0f;
		object obj19 = !flag18;
		object obj20 = obj18 & obj19;
		object obj21 = ~obj20;
		double num10 = ((obj21 != null) ? num : ((double)num8));
		_0024CiceOF = (float)num10;
		AudioClip audioClip2 = _0024mQYxBn.clip;
		bool flag19 = audioClip2 == trenchClip;
		bool flag20 = !flag19;
		object obj22 = !flag20;
		object obj23 = ~obj22;
		if (obj23 == null)
		{
			object obj24 = 56;
		}
		else
		{
			object obj24 = 40;
		}
		float num11 = _0024CiceOF;
		// not recovered: Unmanaged memory load: [this @ X0 (WarAmbience)+v117 @ X8_v11]
		float num12 = num11 * 0f;
		_0024mQYxBn.volume = num12;
		float num13 = _0024CiceOF;
		if (_0024CiceOF > 0f)
		{
			if (!_0024mQYxBn.isPlaying)
			{
				_0024mQYxBn.clip = (AudioClip)obj6;
				_0024mQYxBn.volume = 0f;
				float length = ((AudioClip)obj6).length;
				float num14 = length;
				// not recovered: Unmanaged memory load: [A1D790]
				float maxInclusive = num14 * 0f;
				float time = UnityEngine.Random.Range(0f, maxInclusive);
				_0024mQYxBn.time = time;
				_0024mQYxBn.Play();
				return;
			}
			num13 = _0024CiceOF;
		}
		bool flag21 = num13 < 0f;
		object obj25 = !flag21;
		bool flag22 = num13 == 0f;
		object obj26 = !flag22;
		object obj27 = obj25 & obj26;
		if (obj27 == null && _0024mQYxBn.isPlaying)
		{
			_0024mQYxBn.Stop();
		}
		return;
		IL_0845:
		if ((bool)(UnityEngine.Object)obj6 && !Traitors._0024RNniif)
		{
			if ((bool)warZone2)
			{
				obj11 = 1;
				goto IL_02a7;
			}
			if (~(duringMatches ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CD4900]
				object obj28 = 0;
				object obj29 = obj28;
				// not recovered: Unmanaged memory load: [v415 @ X8_v22+98]
				object obj30 = 0;
				if ((bool)(UnityEngine.Object)obj30)
				{
					bool flag23 = MapVote._0024TuhcKq;
					bool flag24 = !flag23;
					object obj31 = !flag24;
					if (obj31 == null)
					{
						// not recovered: Method not found @19B713C
						object obj33 = default;
						object obj32 = ~obj33;
						obj11 = obj32 >> 31;
						goto IL_02a7;
					}
				}
			}
		}
		obj11 = 0;
		goto IL_02a7;
	}

	[Token(Token = "0x60011A2")]
	[Address(RVA = "0x1A2A540", Offset = "0x1A26540", Length = "0x30")]
	public WarAmbience()
	{
	}
}
