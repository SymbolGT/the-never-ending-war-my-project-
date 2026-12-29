using System;
using System.Collections;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x200010A")]
public class RoofReset : MonoBehaviour
{
	[Token(Token = "0x400090F")]
	[FieldOffset(Offset = "0x20")]
	public Collider roof;

	[Token(Token = "0x4000910")]
	[FieldOffset(Offset = "0x28")]
	public Transform home;

	[Token(Token = "0x4000911")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4000912")]
	[FieldOffset(Offset = "0x38")]
	public float touchDistance;

	[Token(Token = "0x4000913")]
	[FieldOffset(Offset = "0x3C")]
	public float fadeOutTime;

	[Token(Token = "0x4000914")]
	[FieldOffset(Offset = "0x40")]
	public float blackHold;

	[Token(Token = "0x4000915")]
	[FieldOffset(Offset = "0x44")]
	public float fadeInTime;

	[Token(Token = "0x4000916")]
	[FieldOffset(Offset = "0x48")]
	private Vector3 _0024gNWkeu;

	[Token(Token = "0x4000917")]
	[FieldOffset(Offset = "0x54")]
	private float _0024qXKWUg;

	[Token(Token = "0x6000763")]
	[Address(RVA = "0x1AEFC0C", Offset = "0x1AEBC0C", Length = "0x150")]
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
			roof = collider;
			// not recovered: Method not found @1833880
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v84 @ X8_v9+98]
		object obj6 = 0;
		UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
		if ((bool)(UnityEngine.Object)obj6)
		{
			// not recovered: Unmanaged memory load: [v86 @ X20_v6 (UnityEngine.Object)+20]
			Transform transform = ((Component)0).transform;
			Vector3 position = transform.position;
			Transform transform2 = ((Component)obj6).transform;
			Vector3 position2 = transform2.position;
			Vector3 vector = default;
			_0024gNWkeu = vector;
			// not recovered: Unmanaged memory load: [v86 @ X20_v6 (UnityEngine.Object)+20]
			Transform transform3 = ((Component)0).transform;
			Vector3 eulerAngles = transform3.eulerAngles;
			float num = default;
			_0024qXKWUg = num;
		}
	}

	[Token(Token = "0x6000764")]
	[Address(RVA = "0x1AEFD5C", Offset = "0x1AEBD5C", Length = "0x1C4")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CDA9C0]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+98]
		object obj6 = 0;
		object obj7 = obj2 + 24;
		obj7 = obj6;
		// not recovered: Method not found @1833880
		bool flag = TeleportFade._0024ZMneaX;
		bool flag2 = !flag;
		object obj8 = !flag2;
		if (obj8 == null && (bool)(UnityEngine.Object)obj7 && (bool)roof && TeleportFade._0024guBqTB((Player)obj7, roof, touchDistance))
		{
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj9 = 0;
			object obj10 = default;
			Action _ = new Action(obj2, (IntPtr)obj10);
			// not recovered: Unmanaged memory load: [3CDA9C8]
			obj10 = 0;
			IEnumerator routine = TeleportFade._0024XAUKMp(fadeMaterial, fadeOutTime, blackHold, fadeInTime, _);
			Coroutine coroutine = StartCoroutine(routine);
		}
	}

	[Token(Token = "0x6000765")]
	[Address(RVA = "0x1AEFF28", Offset = "0x1AEBF28", Length = "0x14")]
	public RoofReset()
	{
		// not recovered: Unmanaged memory load: [A1E7D0]
		touchDistance = 0f;
		base._002Ector();
	}
}
