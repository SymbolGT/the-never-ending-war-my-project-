using System;
using System.Collections;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x2000005")]
public class DoorTeleport : MonoBehaviour
{
	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x20")]
	public Collider door;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x28")]
	public Transform destination;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x30")]
	public bool toTeamSpawn;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x38")]
	public Material fadeMaterial;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip openClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x48")]
	public float openVolume;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x4C")]
	public float touchDistance;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x50")]
	public float fadeOutTime;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x54")]
	public float blackHold;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x58")]
	public float fadeInTime;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x60")]
	private AudioSource _0024nYEpEC;

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x192B158", Offset = "0x1927158", Length = "0xFC")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4880]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			Collider collider = default;
			door = collider;
			// not recovered: Method not found @1833880
		}
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj4 = 0;
		// not recovered: Method not found @1E8AC94
		object obj5 = this + 96;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		((AudioSource)obj5).spatialBlend = 0f;
		((AudioSource)obj5).playOnAwake = false;
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x192B254", Offset = "0x1927254", Length = "0x3C4")]
	private unsafe void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4890]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v87 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj6 = 0;
		object obj7 = obj2 + 16;
		obj7 = obj5;
		// not recovered: Method not found @1833880
		object obj14;
		UnityEngine.Object obj16;
		object obj18;
		UnityEngine.Object obj19;
		if (~(toTeamSpawn ? 1u : 0u) == 0)
		{
			object obj8 = obj6;
			// not recovered: Unmanaged memory load: [v264 @ X0_v56+98]
			object obj9 = 0;
			if ((bool)(UnityEngine.Object)obj9)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v313 @ X0_v67+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v334 @ X8_v32+10]
				object obj13 = ~(nint)0;
				obj14 = obj13 >> 31;
			}
			else
			{
				obj14 = 0;
			}
			bool flag = TeleportFade._0024ZMneaX;
			bool flag2 = !flag;
			object obj15 = !flag2;
			if (obj15 != null)
			{
				return;
			}
			obj16 = (UnityEngine.Object)obj7;
			bool flag3 = (byte)(~(toTeamSpawn ? 1u : 0u)) != 0;
			object obj17 = !flag3;
			obj18 = obj14;
			obj19 = (UnityEngine.Object)obj7;
			if (obj17 != null)
			{
				goto IL_017a;
			}
		}
		else
		{
			bool flag4 = TeleportFade._0024ZMneaX;
			bool flag5 = !flag4;
			object obj20 = !flag5;
			if (obj20 != null)
			{
				return;
			}
			obj16 = (UnityEngine.Object)obj7;
			obj14 = 0;
		}
		obj18 = obj14;
		obj19 = obj16;
		goto IL_017a;
		IL_017a:
		if (!obj19 || !door)
		{
			return;
		}
		bool flag6 = destination;
		object obj21 = obj18 | flag6;
		object obj22 = obj21 & 1;
		if (obj22 == null || !TeleportFade._0024guBqTB((Player)obj7, door, touchDistance))
		{
			return;
		}
		Transform transform;
		if ((bool)destination)
		{
			transform = destination;
			bool flag7 = (object)destination == null;
			object obj23 = !flag7;
			if (obj23 == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			transform = ((Component)obj7).transform;
		}
		Vector3 position = transform.position;
		ref Vector3 reference = ref *(Vector3*)(obj2 + 24);
		reference.x = touchDistance;
		float y = default;
		reference.y = y;
		float z = default;
		reference.z = z;
		bool flag8 = destination;
		bool flag9 = !flag8;
		object obj24 = 0;
		if (!flag9)
		{
			Vector3 eulerAngles = destination.eulerAngles;
			obj24 = 0;
		}
		ref float reference2 = ref *(float*)(obj2 + 36);
		reference2.m_value = 0f;
		if (obj18 != null)
		{
			bool flag10 = (byte)(~(toTeamSpawn ? 1u : 0u)) != 0;
			object obj25 = !flag10;
			if (obj25 == null)
			{
			}
			// not recovered: Method not found @1939EC8
			WarNet warNet = default;
			warNet._0024myXIPy(out reference, out reference2);
		}
		if ((bool)openClip)
		{
			_0024nYEpEC.PlayOneShot(openClip, openVolume);
		}
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj26 = 0;
		object obj27 = default;
		Action _ = new Action(obj2, (IntPtr)obj27);
		// not recovered: Unmanaged memory load: [3CD48A8]
		obj27 = 0;
		IEnumerator routine = TeleportFade._0024XAUKMp(fadeMaterial, fadeOutTime, blackHold, fadeInTime, _);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x192B620", Offset = "0x1927620", Length = "0x20")]
	public DoorTeleport()
	{
		// not recovered: Unmanaged memory load: [A1E220]
		openVolume = 0f;
		fadeInTime = 1.1f;
		base._002Ector();
	}
}
