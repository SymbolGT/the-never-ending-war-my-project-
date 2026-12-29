using System;
using System.Collections;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x200020C")]
public class TrainingGrounds : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40015BE")]
	private static TrainingGrounds _0024kTZMqt;

	[Token(Token = "0x40015BF")]
	[FieldOffset(Offset = "0x20")]
	public Transform arrive;

	[Token(Token = "0x40015C0")]
	[FieldOffset(Offset = "0x28")]
	public float spread = 1.6f;

	[Token(Token = "0x40015C1")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x40015C2")]
	[FieldOffset(Offset = "0x38")]
	public GameObject facility;

	[Token(Token = "0x40015C3")]
	[FieldOffset(Offset = "0x40")]
	public float grenadeRefill = 4f;

	[Token(Token = "0x40015C4")]
	[FieldOffset(Offset = "0x44")]
	private bool _0024HeNgIj;

	[Token(Token = "0x40015C5")]
	[FieldOffset(Offset = "0x48")]
	private float _0024szqgML;

	[Token(Token = "0x40015C6")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024VzPlys;

	[Token(Token = "0x17000247")]
	public static TrainingGrounds _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001129")]
		[Address(RVA = "0x1A1FE14", Offset = "0x1A1BE14", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD79D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (TrainingGrounds)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600112A")]
		[Address(RVA = "0x1A1FE5C", Offset = "0x1A1BE5C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD79D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000248")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x600112B")]
		[Address(RVA = "0x1A1FEB4", Offset = "0x1A1BEB4", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD79D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v10+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+44]
					bool flag = (nint)0 == 0;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x600112C")]
	[Address(RVA = "0x1A1FF88", Offset = "0x1A1BF88", Length = "0xC8")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD79D0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		if ((bool)facility)
		{
			facility.SetActive(value: false);
		}
	}

	[Token(Token = "0x600112D")]
	[Address(RVA = "0x1A20050", Offset = "0x1A1C050", Length = "0xE0")]
	public static void _0024fBMzoD()
	{
		// not recovered: Unmanaged memory load: [3CD79D0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj5 = 0;
			TrainingGrounds trainingGrounds = (TrainingGrounds)obj5;
			if (~(trainingGrounds._0024HeNgIj ? 1u : 0u) == 0)
			{
				trainingGrounds._0024xlbeCs();
			}
			else
			{
				trainingGrounds._0024mizgPE();
			}
		}
	}

	[Token(Token = "0x600112E")]
	[Address(RVA = "0x1A20220", Offset = "0x1A1C220", Length = "0xF0")]
	private void _0024mizgPE()
	{
		float time = Time.time;
		float num = time + 20f;
		_0024szqgML = num;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X8_v10+98]
			object obj5 = 0;
			((RoomManager)obj5)._0024YpgWlo();
		}
		_0024sKsMQY(_1: true);
	}

	[Token(Token = "0x600112F")]
	[Address(RVA = "0x1A20130", Offset = "0x1A1C130", Length = "0xF0")]
	private void _0024xlbeCs()
	{
		float time = Time.time;
		float num = time + 20f;
		_0024szqgML = num;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X8_v10+98]
			object obj5 = 0;
			((RoomManager)obj5)._0024AmoYOu();
		}
		_0024sKsMQY(_1: false);
	}

	[Token(Token = "0x6001130")]
	[Address(RVA = "0x1A20310", Offset = "0x1A1C310", Length = "0x248")]
	private void _0024sKsMQY(bool _1)
	{
		_0024HeNgIj = _1;
		if (_1)
		{
			if ((bool)facility)
			{
				facility.SetActive(value: true);
			}
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v144 @ X8_v26+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v223 @ X8_v30+98]
				object obj5 = 0;
				((MapVote)obj5)._0024JCzyqZ();
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v94 @ X8_v7+98]
		object obj8 = 0;
		bool flag = !_1;
		object obj9 = !flag;
		if (obj9 == null)
		{
		}
		if ((bool)(UnityEngine.Object)obj8)
		{
			object obj10 = obj6;
			// not recovered: Unmanaged memory load: [v164 @ X8_v18+98]
			object obj11 = 0;
			((Loadout)obj11)._0024XqtKHJ();
		}
		if (!fadeMaterial || TeleportFade._0024ZMneaX)
		{
			_0024hnfmqF();
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj12 = 0;
		object obj13 = default;
		Action _2 = new Action(this, (IntPtr)obj13);
		// not recovered: Unmanaged memory load: [3CD79D8]
		obj13 = 0;
		Material _3 = fadeMaterial;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DF3C]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1D790]
		IEnumerator routine = TeleportFade._0024XAUKMp(_3, num, num2, 0f, _2);
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x6001131")]
	[Address(RVA = "0x1A20558", Offset = "0x1A1C558", Length = "0x180")]
	private void _0024hnfmqF()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj4 = 0;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v84 @ X0_v7+98]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj4 && (bool)(UnityEngine.Object)obj6)
		{
			((WarNet)obj6)._0024myXIPy(out Vector3 _, out float _2);
			TeleportFade._0024TMDkee((Player)obj4, _, _2);
			bool flag = (byte)(~(_0024HeNgIj ? 1u : 0u)) != 0;
			object obj7 = !flag;
			if (obj7 == null && (bool)facility)
			{
				facility.SetActive(value: false);
			}
		}
	}

	[Token(Token = "0x6001132")]
	[Address(RVA = "0x1A209CC", Offset = "0x1A1C9CC", Length = "0x104")]
	public bool _0024szfwgN(out Vector3 _1, out float _2)
	{
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		_1.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
		_1.z = 0f;
		_2.m_value = 0f;
		bool flag = arrive;
		if (flag)
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			if ((object)arrive != null)
			{
				// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
				float num = 0f * spread;
				float num2 = (float)obj3 * spread;
				Vector3 position = arrive.position;
				float x = num2 + (float)obj3;
				double num3 = (double)num * 0.5;
				double num4 = (double)spread + num3;
				_1.x = x;
				// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
				_1.y = 0f;
				_1.z = (float)num4;
				if ((object)arrive != null)
				{
					Vector3 eulerAngles = arrive.eulerAngles;
					// not recovered: Unmanaged memory load: [v51 @ X8_v6+8]
					_2.m_value = 0f;
					goto IL_01a8;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_01a8;
		IL_01a8:
		return flag;
	}

	[Token(Token = "0x6001133")]
	[Address(RVA = "0x1A20AD0", Offset = "0x1A1CAD0", Length = "0x1A8")]
	private void _0024JgHTMi()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3 || !((RoomManager)obj3)._0024WGppCI)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v214 @ X8_v15+10]
		object obj8 = 0 & 0x80000000L;
		bool flag = obj8 == null;
		object obj9 = !flag;
		if (obj9 != null)
		{
			return;
		}
		bool flag2 = _0024HeNgIj;
		// not recovered: Unmanaged memory load: [v60 @ X20_v4 (UnityEngine.Object)+69]
		if ((nint)(flag2 ? 1 : 0) == 0)
		{
			_0024szqgML = 0f;
			return;
		}
		float time = Time.time;
		if (time < _0024szqgML)
		{
			return;
		}
		// not recovered: Method not found @1939EC8
		UnityEngine.Object obj10 = default;
		if ((bool)obj10)
		{
			// not recovered: Method not found @1939EC8
			// not recovered: Unmanaged memory load: [v122 @ X0_v26+E0]
			if ((nint)0 != 0)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [v60 @ X20_v4 (UnityEngine.Object)+69]
		_0024sKsMQY(_1: false);
	}

	[Token(Token = "0x6001134")]
	[Address(RVA = "0x1A20C78", Offset = "0x1A1CC78", Length = "0x80")]
	private void Update()
	{
		_0024JgHTMi();
		if (~(_0024HeNgIj ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CD52E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v47 @ X0_v4+98]
			object obj3 = 0;
			obj3 = 2;
			_0024XhgDsf();
		}
	}

	[Token(Token = "0x6001135")]
	[Address(RVA = "0x1A20CF8", Offset = "0x1A1CCF8", Length = "0xEC")]
	private void _0024XhgDsf()
	{
		// not recovered: Unmanaged memory load: [3CD5418]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v7+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			int num = ((Grenades)obj3)._0024TuhcKq;
			if (num < 1)
			{
				float time = Time.time;
				float num2 = time - _0024VzPlys;
				if (num2 > grenadeRefill)
				{
					((Grenades)obj3)._0024fqBpSw();
				}
				return;
			}
		}
		float time2 = Time.time;
		_0024VzPlys = time2;
	}

	[Token(Token = "0x6001136")]
	[Address(RVA = "0x1A20DE4", Offset = "0x1A1CDE4", Length = "0x1C")]
	public TrainingGrounds()
	{
	}
}
