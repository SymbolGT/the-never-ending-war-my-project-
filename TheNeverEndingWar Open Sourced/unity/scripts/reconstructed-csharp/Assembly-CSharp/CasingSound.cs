using UnityEngine;

[Token(Token = "0x20001A5")]
public class CasingSound : MonoBehaviour
{
	[Token(Token = "0x400116A")]
	[FieldOffset(Offset = "0x20")]
	private AudioSource _0024jlIxeM;

	[Token(Token = "0x400116B")]
	[FieldOffset(Offset = "0x28")]
	private int _0024zeHlFm;

	[Token(Token = "0x400116C")]
	[FieldOffset(Offset = "0x2C")]
	private bool _0024lsMoPP;

	[Token(Token = "0x400116D")]
	[FieldOffset(Offset = "0x30")]
	private float _0024HlSBQS;

	[Token(Token = "0x6000DCB")]
	[Address(RVA = "0x19DA7DC", Offset = "0x19D67DC", Length = "0x130")]
	public void _0024QEkgbH(bool _1)
	{
		object obj = this + 32;
		bool flag = (Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			GameObject gameObject = base.gameObject;
			// not recovered: Unmanaged memory load: [3CD4888]
			object obj3 = 0;
			// not recovered: Method not found @1E8AC94
			object obj4 = default;
			obj = obj4;
			// not recovered: Method not found @1833880
			((AudioSource)obj).spatialBlend = 1f;
			((AudioSource)obj).minDistance = 0.5f;
			((AudioSource)obj).maxDistance = 12f;
			((AudioSource)obj).rolloffMode = AudioRolloffMode.Linear;
			((AudioSource)obj).playOnAwake = false;
		}
		_0024zeHlFm = 0;
		_0024lsMoPP = _1;
		float time = Time.time;
		_0024HlSBQS = time;
	}

	[Token(Token = "0x6000DCC")]
	[Address(RVA = "0x19DB5D8", Offset = "0x19D75D8", Length = "0x1D4")]
	private void OnCollisionEnter(Collision _1)
	{
		if (_0024zeHlFm > 2)
		{
			return;
		}
		float time = Time.time;
		float num = time - _0024HlSBQS;
		// not recovered: Unmanaged memory load: [A1DBBC]
		if (num < 0f)
		{
			return;
		}
		Vector3 relativeVelocity = _1.relativeVelocity;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF3C]
		if (!(num < 0f))
		{
			int num2 = _0024zeHlFm + 1;
			_0024zeHlFm = num2;
			// not recovered: Unmanaged memory load: [A1D790]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [A1DEC0]
			float pitch = Random.Range(num3, 0f);
			_0024jlIxeM.pitch = pitch;
			AudioClip clip;
			if (~(_0024lsMoPP ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CD6760]
				object _2 = 0;
				clip = _0024JmxsHp._0024syCyPo((string)_2);
			}
			else
			{
				clip = _0024JmxsHp._0024UbNNcE();
			}
			object obj = 10600448 + 1776;
			object obj2 = _0024zeHlFm - 1;
			bool flag = obj2 == null;
			float num4 = num / 3f;
			float num5 = num4 - 1f;
			bool flag2 = num5 < 0f;
			bool flag3 = num5 == 0f;
			object obj3 = (double)num4 ^ 1.0;
			object obj4 = num4 ^ num5;
			object obj5 = obj3 & obj4;
			bool flag4 = (nint)obj5 < 0;
			bool flag5 = flag2 == flag4;
			object obj6 = !flag3;
			object obj7 = flag5 & obj6;
			object obj8 = ~obj7;
			if (obj8 == null)
			{
				num4 = 1f;
			}
			float num6 = num4;
			// not recovered: Unmanaged memory load: [v128 @ X9_v5+v260 @ Z_v6 (System.Boolean)*4]
			float volumeScale = num6 * 0f;
			_0024jlIxeM.PlayOneShot(clip, volumeScale);
		}
	}

	[Token(Token = "0x6000DCD")]
	[Address(RVA = "0x19DB7AC", Offset = "0x19D77AC", Length = "0x50")]
	private void Update()
	{
		float time = Time.time;
		float num = time - _0024HlSBQS;
		if ((double)num > 12.0)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	[Token(Token = "0x6000DCE")]
	[Address(RVA = "0x19DB7FC", Offset = "0x19D77FC", Length = "0x8")]
	public CasingSound()
	{
	}
}
