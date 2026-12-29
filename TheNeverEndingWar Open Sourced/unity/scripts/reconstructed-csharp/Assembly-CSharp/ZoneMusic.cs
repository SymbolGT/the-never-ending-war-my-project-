using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200022C")]
public class ZoneMusic : MonoBehaviour
{
	[Token(Token = "0x4001760")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x4001761")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Token(Token = "0x4001762")]
	[FieldOffset(Offset = "0x2C")]
	public float fadeInTime;

	[Token(Token = "0x4001763")]
	[FieldOffset(Offset = "0x30")]
	public float fadeOutTime = 2.5f;

	[Token(Token = "0x4001764")]
	[FieldOffset(Offset = "0x38")]
	public WindAmbience ambience;

	[Token(Token = "0x4001765")]
	[FieldOffset(Offset = "0x40")]
	public Transform viewer;

	[Token(Token = "0x4001766")]
	[FieldOffset(Offset = "0x48")]
	private AudioSource _0024IJnxQI;

	[Token(Token = "0x4001767")]
	[FieldOffset(Offset = "0x50")]
	private float _0024ukMcbE;

	[Token(Token = "0x6001285")]
	[Address(RVA = "0x1A632A0", Offset = "0x1A5F2A0", Length = "0x144")]
	private void Start()
	{
		object obj = this + 64;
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
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj3 = 0;
		// not recovered: Method not found @1E8AC94
		object obj4 = this + 72;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		((AudioSource)obj4).clip = clip;
		_0024IJnxQI.loop = true;
		((AudioSource)obj4).spatialBlend = 0f;
		((AudioSource)obj4).playOnAwake = false;
		((AudioSource)obj4).volume = 0f;
	}

	[Token(Token = "0x6001286")]
	[Address(RVA = "0x1A633E4", Offset = "0x1A5F3E4", Length = "0xB8")]
	public void _0024CLBzCD()
	{
		if ((bool)viewer && (bool)clip)
		{
			bool flag = _0024IJnxQI == null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				Vector3 position = viewer.position;
				Vector3 _ = default;
				bool flag3 = _0024oSDJOG(_);
				bool flag4 = !flag3;
				object obj2 = !flag4;
				object obj3 = ~obj2;
				double num = ((obj3 != null) ? 0.0 : 1.0);
				_0024ukMcbE = (float)num;
			}
		}
	}

	[Token(Token = "0x6001287")]
	[Address(RVA = "0x1A6351C", Offset = "0x1A5F51C", Length = "0x1E4")]
	private void Update()
	{
		if (!viewer || !clip)
		{
			return;
		}
		Vector3 position = viewer.position;
		Vector3 _ = default;
		bool flag = _0024oSDJOG(_);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			object obj3 = 44;
		}
		else
		{
			object obj3 = 48;
		}
		object obj4 = !flag2;
		object obj5 = ~obj4;
		double num = ((obj5 != null) ? 0.0 : 1.0);
		float deltaTime = Time.deltaTime;
		// not recovered: Unmanaged memory load: [A1DBB4]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (ZoneMusic)+v237 @ X8_v6]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if (num2 >= 0)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (ZoneMusic)+v237 @ X8_v6]
			obj6 = 0;
		}
		float num3 = deltaTime / (float)obj6;
		double num4 = num - (double)_0024ukMcbE;
		bool flag3 = num4 < 0.0;
		object obj7 = num4 ^ num4;
		object obj8 = num4 & obj7;
		bool flag4 = (nint)obj8 < 0;
		float num5 = 0f - num3;
		bool flag5 = flag3 == flag4;
		object obj9 = !flag5;
		object obj10 = ~obj9;
		float num6 = ((obj10 != null) ? num3 : num5);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num7 = _0024ukMcbE + num6;
		bool flag6 = num5 < num3;
		object obj11 = !flag6;
		float num8 = num5 - num3;
		bool flag7 = num8 == 0f;
		object obj12 = !flag7;
		object obj13 = obj11 & obj12;
		object obj14 = ~obj13;
		double num9 = ((obj14 != null) ? num : ((double)num7));
		_0024ukMcbE = (float)num9;
		if (num9 > 0.0)
		{
			if (!_0024IJnxQI.isPlaying)
			{
				float time = _0024IJnxQI.time;
				bool flag8 = time < 0f;
				object obj15 = !flag8;
				bool flag9 = time == 0f;
				object obj16 = !flag9;
				object obj17 = obj15 & obj16;
				if (obj17 == null)
				{
					float length = clip.length;
					float maxInclusive = length * 0.5f;
					float time2 = UnityEngine.Random.Range(0f, maxInclusive);
					_0024IJnxQI.time = time2;
				}
				_0024IJnxQI.Play();
				goto IL_0270;
			}
			num9 = _0024ukMcbE;
		}
		bool flag10 = num9 < 0.0;
		object obj18 = !flag10;
		bool flag11 = num9 == 0.0;
		object obj19 = !flag11;
		object obj20 = obj18 & obj19;
		if (obj20 == null && _0024IJnxQI.isPlaying)
		{
			_0024IJnxQI.Pause();
		}
		goto IL_0270;
		IL_0270:
		float num10 = _0024ukMcbE * volume;
		float num11 = _0024ukMcbE * num10;
		_0024IJnxQI.volume = num11;
	}

	[Token(Token = "0x6001288")]
	[Address(RVA = "0x1A6349C", Offset = "0x1A5F49C", Length = "0x80")]
	private bool _0024oSDJOG(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 vector = transform.InverseTransformPoint(_1);
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj = default;
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
				object obj2 = !flag;
				double num = (double)obj - 0.5;
				bool flag2 = num == 0.0;
				object obj3 = !flag2;
				object obj4 = obj2 & obj3;
				bool result = false;
				if (obj4 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					object obj5 = default;
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
					object obj6 = !flag3;
					double num2 = (double)obj5 - 0.5;
					bool flag4 = num2 == 0.0;
					object obj7 = !flag4;
					object obj8 = obj6 & obj7;
					result = false;
					if (obj8 == null)
					{
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						bool flag5 = 0.5 < 0.5;
						object obj9 = !flag5;
						double num3 = 0.5 - 0.5;
						bool flag6 = num3 == 0.0;
						object obj10 = ~obj9;
						bool flag7 = (byte)((obj10 | flag6) ? 1 : 0) != 0;
						result = flag7;
					}
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6001289")]
	[Address(RVA = "0x1A63700", Offset = "0x1A5F700", Length = "0x1C")]
	public ZoneMusic()
	{
		// not recovered: Unmanaged memory load: [A1D1F0]
		volume = 0f;
		base._002Ector();
	}
}
