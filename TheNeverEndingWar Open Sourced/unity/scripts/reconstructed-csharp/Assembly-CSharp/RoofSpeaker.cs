using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[Token(Token = "0x20001F0")]
public class RoofSpeaker : MonoBehaviour
{
	[Range(0f, 1f)]
	[Token(Token = "0x40014BE")]
	[FieldOffset(Offset = "0x20")]
	public float volume;

	[Token(Token = "0x40014BF")]
	[FieldOffset(Offset = "0x24")]
	public float fadeTime;

	[Token(Token = "0x40014C0")]
	[FieldOffset(Offset = "0x28")]
	public Bounds building;

	[Token(Token = "0x40014C1")]
	[FieldOffset(Offset = "0x40")]
	private AudioSource _0024Vftmfi;

	[Token(Token = "0x40014C2")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024cSUuxG;

	[Token(Token = "0x40014C3")]
	[FieldOffset(Offset = "0x50")]
	private float _0024fMYcEq;

	[Token(Token = "0x600104C")]
	[Address(RVA = "0x1A09258", Offset = "0x1A05258", Length = "0x9C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD76D8]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 64;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((AudioSource)obj2).playOnAwake = false;
		((AudioSource)obj2).loop = true;
		((AudioSource)obj2).volume = 0f;
	}

	[Token(Token = "0x600104D")]
	[Address(RVA = "0x1A092F4", Offset = "0x1A052F4", Length = "0x294")]
	private unsafe void Update()
	{
		AudioClip clip = _0024Vftmfi.clip;
		if (!clip)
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
		Bounds bounds = (Bounds)(this + 40);
		Vector3 point = default;
		bool flag3 = ((Bounds*)bounds)->Internal_Contains(in point);
		float deltaTime = Time.deltaTime;
		bool flag4 = !flag3;
		object obj3 = !flag4;
		object obj4 = ~obj3;
		double num = ((obj4 != null) ? 0.0 : 1.0);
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
		double num5 = num - (double)_0024fMYcEq;
		bool flag5 = num5 < 0.0;
		object obj5 = num5 ^ num5;
		object obj6 = num5 & obj5;
		bool flag6 = (nint)obj6 < 0;
		float num6 = 0f - num4;
		bool flag7 = flag5 == flag6;
		object obj7 = !flag7;
		object obj8 = ~obj7;
		float num7 = ((obj8 != null) ? num4 : num6);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num8 = _0024fMYcEq + num7;
		bool flag8 = num6 < num4;
		object obj9 = !flag8;
		float num9 = num6 - num4;
		bool flag9 = num9 == 0f;
		object obj10 = !flag9;
		object obj11 = obj9 & obj10;
		object obj12 = ~obj11;
		double num10 = ((obj12 != null) ? num : ((double)num8));
		_0024fMYcEq = (float)num10;
		float num11 = (float)num10 * volume;
		_0024Vftmfi.volume = num11;
		float num12 = _0024fMYcEq;
		if (_0024fMYcEq > 0f)
		{
			if (!_0024Vftmfi.isPlaying)
			{
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime = default;
				TimeSpan timeOfDay = dateTime.TimeOfDay;
				TimeSpan timeSpan = default;
				double totalSeconds = timeSpan.TotalSeconds;
				AudioClip clip2 = _0024Vftmfi.clip;
				float length = clip2.length;
				// not recovered: Method not found @3AE3EB0
				_0024Vftmfi.time = (float)totalSeconds;
				_0024Vftmfi.Play();
				return;
			}
			num12 = _0024fMYcEq;
		}
		bool flag10 = num12 < 0f;
		object obj13 = !flag10;
		bool flag11 = num12 == 0f;
		object obj14 = !flag11;
		object obj15 = obj13 & obj14;
		if (obj15 == null && _0024Vftmfi.isPlaying)
		{
			_0024Vftmfi.Stop();
		}
	}

	[Token(Token = "0x600104E")]
	[Address(RVA = "0x1A09588", Offset = "0x1A05588", Length = "0x28")]
	private void OnDrawGizmosSelected()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (RoofSpeaker)+34]
		nint num = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (RoofSpeaker)+34]
		Vector3 size = (Vector3)(num + 0);
		Gizmos.DrawWireCube((Vector3)building, size);
	}

	[Token(Token = "0x600104F")]
	[Address(RVA = "0x1A095B0", Offset = "0x1A055B0", Length = "0x14")]
	public RoofSpeaker()
	{
		// not recovered: Unmanaged memory load: [A1C970]
		volume = 0f;
		base._002Ector();
	}
}
