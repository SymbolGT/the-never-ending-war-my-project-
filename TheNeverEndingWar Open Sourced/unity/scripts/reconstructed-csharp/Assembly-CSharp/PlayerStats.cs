using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x20000B4")]
public class PlayerStats : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000B5")]
	public class Record
	{
		[Token(Token = "0x4000659")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x400065A")]
		[FieldOffset(Offset = "0x18")]
		public int kills;

		[Token(Token = "0x400065B")]
		[FieldOffset(Offset = "0x1C")]
		public int deaths;

		[Token(Token = "0x400065C")]
		[FieldOffset(Offset = "0x20")]
		public int bestStreak;

		[Token(Token = "0x400065D")]
		[FieldOffset(Offset = "0x24")]
		public int matches;

		[Token(Token = "0x400065E")]
		[FieldOffset(Offset = "0x28")]
		public int stims;

		[Token(Token = "0x400065F")]
		[FieldOffset(Offset = "0x30")]
		public double seconds;

		[Token(Token = "0x4000660")]
		[FieldOffset(Offset = "0x38")]
		public long firstPlayed;

		[Token(Token = "0x4000661")]
		[FieldOffset(Offset = "0x40")]
		public long lastPlayed;

		[Token(Token = "0x4000662")]
		[FieldOffset(Offset = "0x48")]
		public int version;

		[Token(Token = "0x6000504")]
		[Address(RVA = "0x1AB5D90", Offset = "0x1AB1D90", Length = "0x58")]
		public Record()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 16;
			obj2 = obj;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000643")]
	private static PlayerStats _0024XdQEHE;

	[CompilerGenerated]
	[Token(Token = "0x4000644")]
	private static Action _0024PbSfUQ;

	[Token(Token = "0x4000645")]
	[FieldOffset(Offset = "0x20")]
	public float cloudSaveEvery;

	[Token(Token = "0x4000646")]
	[FieldOffset(Offset = "0x24")]
	public float localSaveEvery;

	[Token(Token = "0x4000647")]
	[FieldOffset(Offset = "0x28")]
	public float changeSaveDelay;

	[Token(Token = "0x4000648")]
	public const int _0024qhpptN = 1000000;

	[Token(Token = "0x4000649")]
	private const string _0024xBADZv = "war_stats";

	[Token(Token = "0x400064A")]
	private const string _0024HrDSkI = "stats.json";

	[Token(Token = "0x400064B")]
	[FieldOffset(Offset = "0x30")]
	private Record _0024SNOtem;

	[Token(Token = "0x400064C")]
	[FieldOffset(Offset = "0x38")]
	private int _0024FrUggh;

	[Token(Token = "0x400064D")]
	[FieldOffset(Offset = "0x3C")]
	private bool _0024FCFbru;

	[Token(Token = "0x400064E")]
	[FieldOffset(Offset = "0x3D")]
	private bool _0024IFjELh;

	[Token(Token = "0x400064F")]
	[FieldOffset(Offset = "0x3E")]
	private bool _0024noLiGP;

	[Token(Token = "0x4000650")]
	[FieldOffset(Offset = "0x3F")]
	private bool _0024eDuvLK;

	[Token(Token = "0x4000651")]
	[FieldOffset(Offset = "0x40")]
	private float _0024CHGyUz;

	[Token(Token = "0x4000652")]
	[FieldOffset(Offset = "0x44")]
	private float _0024gHStWU;

	[Token(Token = "0x4000653")]
	[FieldOffset(Offset = "0x48")]
	private float _0024HsFkHv;

	[Token(Token = "0x4000654")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024cFMYMw;

	[Token(Token = "0x4000655")]
	[FieldOffset(Offset = "0x50")]
	private ProductUserId _0024qMkYzo;

	[Token(Token = "0x4000656")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<byte> _0024BwxHZw;

	[Token(Token = "0x4000657")]
	[FieldOffset(Offset = "0x60")]
	private byte[] _0024DQyVbm;

	[Token(Token = "0x4000658")]
	[FieldOffset(Offset = "0x68")]
	private int _0024LdrHIc;

	[Token(Token = "0x170000AF")]
	public static PlayerStats _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60004E2")]
		[Address(RVA = "0x1AB54A8", Offset = "0x1AB14A8", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (PlayerStats)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004E3")]
		[Address(RVA = "0x1AB54F0", Offset = "0x1AB14F0", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000B0")]
	public static Record _0024TuhcKq
	{
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x1AB56F8", Offset = "0x1AB16F8", Length = "0xD0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				return _0024kgjKVc();
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v77 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v79 @ X8_v11+30]
				return (Record)0;
			}
			return (Record)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x170000B1")]
	public static int _0024RNniif
	{
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x1AB5950", Offset = "0x1AB1950", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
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
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+38]
					return 0;
				}
				NullReferenceException ex = new NullReferenceException();
				return (int)ex;
			}
			return 0;
		}
	}

	[Token(Token = "0x170000B2")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x1AB5A1C", Offset = "0x1AB1A1C", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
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
					// not recovered: Unmanaged memory load: [v75 @ X8_v12+3D]
					bool flag = (nint)0 == 0;
					return !flag;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x14000001")]
	public static event Action _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60004E4")]
		[Address(RVA = "0x1AB5548", Offset = "0x1AB1548", Length = "0xD8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v47 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x1AB5620", Offset = "0x1AB1620", Length = "0xD8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD99C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v47 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x1AA8830", Offset = "0x1AA4830", Length = "0x18C")]
	public static string _0024JjvyOM()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X8_v5+98]
		object obj3 = 0;
		Record record;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v88 @ X8_v17+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v78 @ X8_v19+30]
				record = (Record)0;
				// not recovered: Unmanaged memory load: [v78 @ X8_v19+30]
				bool flag = (nint)0 == 0;
				object obj7 = !flag;
				if (obj7 != null)
				{
					goto IL_019c;
				}
			}
			NullReferenceException ex = new NullReferenceException();
		}
		Record record2 = _0024kgjKVc();
		record = record2;
		goto IL_019c;
		IL_019c:
		object obj8 = record + 16;
		bool flag2 = string.IsNullOrEmpty((string)obj8);
		bool flag3 = !flag2;
		object obj9 = !flag3;
		if (obj9 == null)
		{
			string _ = _0024JiuSZU._0024bENowp((string)obj8);
			bool flag4 = _0024JiuSZU._0024szMEvd(_);
			bool flag5 = !flag4;
			object obj10 = !flag5;
			if (obj10 != null)
			{
				goto IL_0155;
			}
		}
		// not recovered: Unmanaged memory load: [3CD99D0]
		object obj11 = 0;
		int num = UnityEngine.Random.Range(1000, 10000);
		int num2 = default;
		string text = num2.ToString();
		string text2 = (string)obj11 + text;
		record.name = text2;
		// not recovered: Method not found @1833880
		_0024IfNkPY(record);
		goto IL_0155;
		IL_0155:
		return (string)obj8;
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x1AB5B80", Offset = "0x1AB1B80", Length = "0x168")]
	public static void _0024AGbrAn(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		Record record2;
		if (!(UnityEngine.Object)obj3)
		{
			Record record = _0024kgjKVc();
			record2 = record;
		}
		else
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v21+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v78 @ X8_v23+30]
			record2 = (Record)0;
			// not recovered: Unmanaged memory load: [v78 @ X8_v23+30]
			bool flag = (nint)0 == 0;
			object obj7 = !flag;
			if (obj7 == null)
			{
				throw new NullReferenceException();
			}
		}
		object obj8 = record2 + 16;
		obj8 = _1;
		// not recovered: Method not found @1833880
		_0024IfNkPY(record2);
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X8_v10+98]
		object obj10 = 0;
		if ((bool)(UnityEngine.Object)obj10)
		{
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v146 @ X8_v14+98]
			object obj12 = 0;
			((PlayerStats)obj12)._0024qOZBlu();
		}
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x1AB57C8", Offset = "0x1AB17C8", Length = "0x188")]
	private static Record _0024kgjKVc()
	{
		// not recovered: Unmanaged memory load: [3CD9E80]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object defaultValue = 0;
		string text = PlayerPrefs.GetString((string)key, (string)defaultValue);
		bool flag = string.IsNullOrEmpty(text);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = 0;
		Record record;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD99C0]
			object obj3 = 0;
			obj2 = obj3;
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(text);
			bool flag3 = _Canon == null;
			object obj4 = !flag3;
			record = (Record)(object)_Canon;
			if (obj4 != null)
			{
				goto IL_00be;
			}
		}
		object obj9 = default;
		object obj11 = default;
		NullReferenceException ex3 = default;
		Record result = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [3CD9E88]
			object obj5 = 0;
			Record record2 = new Record();
			bool flag4 = record2 == null;
			record = record2;
			if (!flag4)
			{
				break;
			}
			NullReferenceException ex = new NullReferenceException();
			bool flag5 = (nint)obj2 != 1;
			object obj6 = 0;
			NullReferenceException ex2 = ex;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj7 = 0;
				object obj8 = obj9;
				obj2 = obj8;
				// not recovered: Method not found @1834088
				object obj10 = obj11 & 1;
				if (obj10 != null)
				{
					// not recovered: Method not found @3AE3D80
					continue;
				}
				// not recovered: Method not found @3AE3E10
				object obj12 = obj9;
				obj2 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				obj6 = 0;
				ex2 = ex3;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return result;
		}
		goto IL_00be;
		IL_00be:
		bool flag6 = record.firstPlayed == 0;
		object obj13 = !flag6;
		if (obj13 == null)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = default;
			long ticks = dateTime.Ticks;
			record.firstPlayed = ticks;
		}
		return record;
	}

	[Token(Token = "0x60004EC")]
	[Address(RVA = "0x1AB5AF0", Offset = "0x1AB1AF0", Length = "0x90")]
	private static void _0024IfNkPY(Record _1)
	{
		// not recovered: Unmanaged memory load: [3CD9E80]
		object key = 0;
		string value = JsonUtility.ToJson(_1);
		PlayerPrefs.SetString((string)key, value);
		Saves._0024BwxHZw();
	}

	[Token(Token = "0x60004ED")]
	[Address(RVA = "0x1AB5DE8", Offset = "0x1AB1DE8", Length = "0x13C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v89 @ X8_v16+98]
			object obj5 = 0;
			if ((UnityEngine.Object)obj5 != this)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
		}
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v97 @ X8_v10+98]
		object obj7 = 0;
		obj7 = this;
		object obj8 = obj;
		// not recovered: Method not found @1833880
		Record record = _0024kgjKVc();
		object obj9 = this + 48;
		obj9 = record;
		// not recovered: Method not found @1833880
		string text = _0024JjvyOM();
	}

	[Token(Token = "0x60004EE")]
	[Address(RVA = "0x1AB5F24", Offset = "0x1AB1F24", Length = "0x280")]
	private void Update()
	{
		if (_0024SNOtem == null)
		{
			return;
		}
		if (Application.isFocused)
		{
			Record record = _0024SNOtem;
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			float num = (float)record.seconds + unscaledDeltaTime;
			record.seconds = num;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v219 @ X8_v12+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (~(_0024IFjELh ? 1u : 0u) == 0 && ~(_0024noLiGP ? 1u : 0u) != 0 && (bool)(UnityEngine.Object)obj3 && ((RoomManager)obj3)._0024yOjqiO)
		{
			// not recovered: Unmanaged memory load: [v209 @ X20_v6 (UnityEngine.Object)+90]
			if ((Handle)0 != _0024qMkYzo)
			{
				_0024IFjELh = false;
				_0024cFMYMw = 0f;
			}
		}
		if ((bool)(UnityEngine.Object)obj3 && ((RoomManager)obj3)._0024yOjqiO)
		{
			bool flag = (byte)(~(_0024IFjELh ? 1u : 0u)) != 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				bool flag2 = (byte)(~(_0024noLiGP ? 1u : 0u)) != 0;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					float unscaledTime = Time.unscaledTime;
					if (!(unscaledTime < _0024cFMYMw))
					{
						// not recovered: Unmanaged memory load: [v209 @ X20_v6 (UnityEngine.Object)+90]
						_0024aturfe((ProductUserId)0);
					}
				}
			}
		}
		float unscaledTime2 = Time.unscaledTime;
		if (!(unscaledTime2 < _0024gHStWU))
		{
			goto IL_0259;
		}
		if (~(_0024eDuvLK ? 1u : 0u) == 0)
		{
			float unscaledTime3 = Time.unscaledTime;
			if (!(unscaledTime3 < _0024CHGyUz))
			{
				goto IL_0259;
			}
		}
		goto IL_02d0;
		IL_0259:
		_0024eDuvLK = false;
		float unscaledTime4 = Time.unscaledTime;
		Record record2 = _0024SNOtem;
		float num2 = unscaledTime4 + localSaveEvery;
		_0024gHStWU = num2;
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = default;
		long ticks = dateTime.Ticks;
		record2.lastPlayed = ticks;
		_0024IfNkPY(_0024SNOtem);
		goto IL_02d0;
		IL_02d0:
		if (~(_0024IFjELh ? 1u : 0u) != 0 || ~(_0024FCFbru ? 1u : 0u) != 0)
		{
			return;
		}
		bool flag3 = (byte)(~(_0024noLiGP ? 1u : 0u)) != 0;
		object obj7 = !flag3;
		if (obj7 == null)
		{
			float unscaledTime5 = Time.unscaledTime;
			if (!(unscaledTime5 < _0024HsFkHv))
			{
				_0024GdsFEk();
			}
		}
	}

	[Token(Token = "0x60004EF")]
	[Address(RVA = "0x1AB65D4", Offset = "0x1AB25D4", Length = "0x3C")]
	private void OnApplicationPause(bool _1)
	{
		if (_1 && _0024SNOtem != null)
		{
			_0024IfNkPY(_0024SNOtem);
			if (~(_0024IFjELh ? 1u : 0u) == 0 && ~(_0024noLiGP ? 1u : 0u) != 0)
			{
				_0024GdsFEk();
			}
		}
	}

	[Token(Token = "0x60004F0")]
	[Address(RVA = "0x1AB6610", Offset = "0x1AB2610", Length = "0x10")]
	private void OnApplicationQuit()
	{
		if (_0024SNOtem != null)
		{
			_0024IfNkPY(_0024SNOtem);
		}
	}

	[Token(Token = "0x60004F1")]
	[Address(RVA = "0x1AB5CE8", Offset = "0x1AB1CE8", Length = "0xA8")]
	private void _0024qOZBlu()
	{
		_0024FCFbru = true;
		bool flag = (byte)(~(_0024eDuvLK ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + changeSaveDelay;
			_0024CHGyUz = num;
		}
		Record record = _0024SNOtem;
		_0024eDuvLK = true;
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj2 = 0;
		int version = record.version + 1;
		object obj3 = obj2;
		record.version = version;
		// not recovered: Unmanaged memory load: [v51 @ X9_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+8]
		if ((nint)0 != 0)
		{
			// not recovered: Indirect jump: [v53 @ X8_v6+18] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60004F2")]
	[Address(RVA = "0x1AB6620", Offset = "0x1AB2620", Length = "0x124")]
	public static void _0024SQRAef()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v78 @ X9_v3+30]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v131 @ X9_v5+18]
			object obj8 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v146 @ X10_v5+38]
			object obj11 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj12 = 0;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [v147 @ X10_v7+38]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v131 @ X9_v5+20]
			if (num > 0)
			{
				// not recovered: Unmanaged memory load: [v147 @ X10_v7+38]
				_ = 0;
			}
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj14 = 0;
			((PlayerStats)obj14)._0024qOZBlu();
		}
	}

	[Token(Token = "0x60004F3")]
	[Address(RVA = "0x1AB6744", Offset = "0x1AB2744", Length = "0x14")]
	public static bool _0024CITTpo(int _1)
	{
		bool flag = _1 < 1000001;
		object obj = !flag;
		return (byte)(int)(~obj) != 0;
	}

	[Token(Token = "0x60004F4")]
	[Address(RVA = "0x1AB6758", Offset = "0x1AB2758", Length = "0x1A8")]
	public static bool _0024lcKOpn(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X8_v5+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = _1 < 1;
		bool result = false;
		if (!flag2)
		{
			bool flag3 = !flag;
			result = false;
			if (!flag3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v173 @ X8_v11+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v175 @ X8_v13+30]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v175 @ X8_v13+30]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v120 @ X20_v8+18]
						bool flag4 = (nint)0 < (nint)1000000;
						object obj8 = !flag4;
						// not recovered: Unmanaged memory load: [v120 @ X20_v8+18]
						object obj9 = -1000000;
						bool flag5 = obj9 == null;
						object obj10 = !flag5;
						object obj11 = obj8 & obj10;
						if (obj11 != null)
						{
							result = false;
							goto IL_0189;
						}
						// not recovered: Unmanaged memory load: [v120 @ X20_v8+18]
						long val = (nint)0 + (nint)_1;
						long num = Math.Min(1000000L, val);
						object obj12 = obj;
						// not recovered: Unmanaged memory load: [v205 @ X8_v22+98]
						object obj13 = 0;
						if (obj13 != null)
						{
							((PlayerStats)obj13)._0024qOZBlu();
							object obj14 = obj;
							// not recovered: Unmanaged memory load: [v214 @ X8_v26+98]
							object obj15 = 0;
							object obj16 = obj15;
							if (obj15 != null)
							{
								// not recovered: Unmanaged memory load: [v116 @ X8_v28+30]
								_0024IfNkPY((Record)0);
								result = true;
								goto IL_0189;
							}
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}
		goto IL_0189;
		IL_0189:
		return result;
	}

	[Token(Token = "0x60004F5")]
	[Address(RVA = "0x1AB6900", Offset = "0x1AB2900", Length = "0xFC")]
	public static void _0024YNEIcj()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v78 @ X9_v3+30]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v104 @ X9_v5+1C]
			object obj8 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj9 = 0;
			object obj10 = obj9;
			_ = 0;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj11 = 0;
			((PlayerStats)obj11)._0024qOZBlu();
		}
	}

	[Token(Token = "0x60004F6")]
	[Address(RVA = "0x1AB69FC", Offset = "0x1AB29FC", Length = "0xEC")]
	public static void _0024nwsfXn()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v78 @ X9_v3+30]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v91 @ X9_v5+24]
			object obj8 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj9 = 0;
			((PlayerStats)obj9)._0024qOZBlu();
		}
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x1AB6AE8", Offset = "0x1AB2AE8", Length = "0xEC")]
	public static void _0024VGfnOF()
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v78 @ X9_v3+30]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v91 @ X9_v5+28]
			object obj8 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v76 @ X8_v9+98]
			object obj9 = 0;
			((PlayerStats)obj9)._0024qOZBlu();
		}
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x1AB6BD4", Offset = "0x1AB2BD4", Length = "0xD0")]
	private static PlayerDataStorageInterface _0024SDiUNJ()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v92 @ X0_v10+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v57 @ X8_v8+38]
			if ((Handle)0 != null)
			{
				// not recovered: Unmanaged memory load: [v57 @ X8_v8+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v57 @ X8_v8+38]
					return ((PlatformInterface)0).GetPlayerDataStorageInterface();
				}
				return (PlayerDataStorageInterface)(object)new NullReferenceException();
			}
		}
		return null;
	}

	[Token(Token = "0x60004F9")]
	[Address(RVA = "0x1AB61A4", Offset = "0x1AB21A4", Length = "0x1CC")]
	private unsafe void _0024aturfe(ProductUserId _1)
	{
		PlayerDataStorageInterface playerDataStorageInterface = _0024SDiUNJ();
		bool flag = playerDataStorageInterface == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			object obj2 = this + 80;
			obj2 = _1;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v59 @ X22_v4+8]
			object obj3 = 0;
			_ = 1;
			// not recovered: Unmanaged memory load: [v116 @ X8_v4+1C]
			object obj4 = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9EB0]
			object obj5 = 0;
			Utf8String utf8String = (string)obj5;
			ReadFileOptions readFileOptions = default;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref readFileOptions, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9E98]
			object obj7 = 0;
			object obj8 = default;
			OnReadFileDataCallback onReadFileDataCallback = new OnReadFileDataCallback(this, (IntPtr)obj8);
			// not recovered: Unmanaged memory load: [3CD9EA8]
			obj8 = 0;
			object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref readFileOptions, 24));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9E90]
			object obj10 = 0;
			object obj11 = default;
			OnReadFileCompleteCallback completionCallback = new OnReadFileCompleteCallback(this, (IntPtr)obj11);
			// not recovered: Unmanaged memory load: [3CD9EA0]
			obj11 = 0;
			ReadFileOptions readOptions = default;
			PlayerDataStorageFileTransferRequest playerDataStorageFileTransferRequest = playerDataStorageInterface.ReadFile(ref readOptions, null, completionCallback);
		}
	}

	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x1AB6CA4", Offset = "0x1AB2CA4", Length = "0x12C")]
	private ReadResult _0024pKReZN(ref ReadFileDataCallbackInfo _1)
	{
		// not recovered: Unmanaged memory load: [3CD9ED8]
		object obj = 0;
		object obj2 = obj;
		ArraySegment<byte> arraySegment = _1.DataChunk__BackingField;
		// not recovered: Unmanaged memory load: [v48 @ X0_v2+DC]
		if ((nint)0 != 0)
		{
			bool flag = _1.DataChunk__BackingField == (ArraySegment<byte>)(object)0;
			object obj3 = !flag;
			if (obj3 != null)
			{
				goto IL_0069;
			}
		}
		else if (_1.DataChunk__BackingField != (ArraySegment<byte>)(object)0)
		{
			goto IL_0069;
		}
		goto IL_0281;
		IL_0281:
		return ReadResult.ContinueReading;
		IL_0069:
		// not recovered: Unmanaged memory load: [_1 @ X1 (Epic.OnlineServices.PlayerDataStorage.ReadFileDataCallbackInfo&)+28]
		object obj4 = (nint)0 >> 32;
		if ((nint)obj4 >= 1)
		{
			// not recovered: Unmanaged memory load: [_1 @ X1 (Epic.OnlineServices.PlayerDataStorage.ReadFileDataCallbackInfo&)+28]
			object obj5 = (nint)0 << 32;
			// not recovered: Unmanaged memory load: [_1 @ X1 (Epic.OnlineServices.PlayerDataStorage.ReadFileDataCallbackInfo&)+28]
			object obj6 = 0 & 0xFFFFFFFFL;
			while (true)
			{
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v49 @ X21_v3 (System.ArraySegment`1<System.Byte>)+18]
				bool flag2 = (nint)obj7 < 0;
				object obj8 = !flag2;
				if (obj8 == null)
				{
					List<byte> list = _0024BwxHZw;
					if (_0024BwxHZw != null)
					{
						object obj9 = _1.DataChunk__BackingField + obj5;
						// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+10]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+1C]
						object obj11 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+18]
							nint num = 0;
							// not recovered: Unmanaged memory load: [v228 @ X8_v9+18]
							bool flag3 = num < 0;
							object obj12 = !flag3;
							if (obj12 == null)
							{
								// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+18]
								object obj13 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+18]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [v228 @ X8_v9+18]
								bool flag4 = num2 < 0;
								object obj14 = !flag4;
								if (obj14 != null)
								{
									goto IL_0295;
								}
								// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+10]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v120 @ X0_v9 (System.Collections.Generic.List`1<System.Byte>)+18]
								object obj15 = num3 + 0;
								// not recovered: Unmanaged memory load: [v229 @ X9_v5+20]
								_ = 0;
							}
							else
							{
								List<byte> list2 = _0024BwxHZw;
								// not recovered: Unmanaged memory load: [v229 @ X9_v5+20]
								list2.AddWithResize((byte)0);
							}
							obj4--;
							obj5 += 4294967296L;
							obj6++;
							if ((nint)obj4 == 1)
							{
								break;
							}
							continue;
						}
					}
					NullReferenceException ex = new NullReferenceException();
				}
				goto IL_0295;
				IL_0295:
				IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
				return (ReadResult)ex2;
			}
		}
		goto IL_0281;
	}

	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x1AB6DD0", Offset = "0x1AB2DD0", Length = "0x244")]
	private unsafe void _0024NFlFzU(ref ReadFileCallbackInfo _1)
	{
		_0024noLiGP = false;
		double num4;
		ref ReadFileCallbackInfo reference = default;
		float num3;
		if (reference.ResultCode__BackingField != Result.NotFound)
		{
			bool flag = reference.ResultCode__BackingField == Result.Success;
			object obj = !flag;
			nint num2;
			if (obj == null)
			{
				Encoding uTF = Encoding.UTF8;
				if (_0024BwxHZw == null)
				{
					goto IL_0229;
				}
				byte[] array = _0024BwxHZw.ToArray();
				bool flag2 = uTF == null;
				reference = ref *(ReadFileCallbackInfo*)array;
				if (!flag2)
				{
					nint num = (nint)uTF;
					// not recovered: Unmanaged memory load: [v235 @ X8_v27 (Il2CppClass<System.Text.Encoding>)+358]
					num2 = 0;
					// not recovered: Indirect call: [v235 @ X8_v27 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
					string json = default;
					System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
					bool flag3 = _Canon == null;
					reference = ref *(ReadFileCallbackInfo*)_Canon;
					if (!flag3)
					{
						_0024cTmIgK((Record)(object)_Canon);
						reference = ref *(ReadFileCallbackInfo*)_Canon;
					}
					goto IL_00fb;
				}
				goto IL_0237;
			}
			float unscaledTime = Time.unscaledTime;
			num3 = unscaledTime + 30f;
			_0024cFMYMw = num3;
			object obj2 = default;
			string text = ((Enum)(&obj2)).ToString();
			// not recovered: Unmanaged memory load: [3CD9EF0]
			object obj3 = 0;
			string message = (string)obj3 + text;
			Debug.LogWarning(message);
			num4 = 30.0;
			num2 = unchecked((nint)null);
			reference = ref *(ReadFileCallbackInfo*)null;
			goto IL_01d0;
		}
		_0024FCFbru = true;
		float unscaledTime2 = Time.unscaledTime;
		num4 = 2.0;
		goto IL_0373;
		IL_0229:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0237;
		IL_0237:
		NullReferenceException ex2 = new NullReferenceException();
		bool flag4 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
		NullReferenceException ex3 = ex2;
		if (!flag4)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj4 = 0;
			object obj6 = default;
			object obj5 = obj6;
			reference = ref *(ReadFileCallbackInfo*)obj5;
			// not recovered: Method not found @1834088
			object obj8 = default;
			object obj7 = obj8 & 1;
			if (obj7 != null)
			{
				// not recovered: Method not found @3AE3D80
				goto IL_00fb;
			}
			// not recovered: Method not found @3AE3E10
			object obj9 = obj6;
			reference = ref *(ReadFileCallbackInfo*)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			nint num2 = unchecked((nint)null);
			NullReferenceException ex4 = default;
			ex3 = ex4;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0373:
		num3 = unscaledTime2 + (float)num4;
		_0024HsFkHv = num3;
		goto IL_01d0;
		IL_00fb:
		_0024FCFbru = true;
		unscaledTime2 = Time.unscaledTime;
		num4 = 5.0;
		goto IL_0373;
		IL_01d0:
		List<byte> list = _0024BwxHZw;
		if (_0024BwxHZw != null)
		{
			// not recovered: Unmanaged memory load: [v181 @ X8_v12 (System.Collections.Generic.List`1<System.Byte>)+1C]
			object obj10 = (nint)0 + (nint)1;
			_ = 0;
			return;
		}
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0229;
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x1AA7834", Offset = "0x1AA3834", Length = "0x14")]
	public static string _0024fnLtHT()
	{
		Record obj = _0024TuhcKq;
		return JsonUtility.ToJson(obj);
	}

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1AA84D8", Offset = "0x1AA44D8", Length = "0x358")]
	public static bool _0024ALHJpo(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj3 = 0;
		Record record;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD99C0]
			object obj4 = 0;
			record = (Record)obj4;
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(_1);
			if (_Canon != null)
			{
				// not recovered: Unmanaged memory load: [v84 @ X0_v11 (System.__Canon)+18]
				object obj5 = 0 & 0x80000000L;
				bool flag = obj5 == null;
				object obj6 = !flag;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [v84 @ X0_v11 (System.__Canon)+1C]
					object obj7 = 0 & 0x80000000L;
					bool flag2 = obj7 == null;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [v84 @ X0_v11 (System.__Canon)+10]
						string _2;
						if ((nint)0 == 0)
						{
							_2 = (string)obj9;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v84 @ X0_v11 (System.__Canon)+10]
							_2 = (string)0;
						}
						string text = _0024JiuSZU._0024bENowp(_2);
						object obj10 = obj;
						// not recovered: Unmanaged memory load: [v254 @ X8_v18+98]
						object obj11 = 0;
						if (obj11 != null)
						{
							((PlayerStats)obj11)._0024cTmIgK((Record)(object)_Canon);
							bool flag3 = text == null;
							record = (Record)(object)_Canon;
							if (!flag3)
							{
								bool flag4 = text._stringLength < 2;
								record = (Record)(object)_Canon;
								if (!flag4)
								{
									bool flag5 = _0024JiuSZU._0024szMEvd(text);
									bool flag6 = !flag5;
									record = (Record)(object)_Canon;
									if (!flag6)
									{
										object obj12 = obj;
										// not recovered: Unmanaged memory load: [v343 @ X8_v40+98]
										object obj13 = 0;
										object obj14 = obj13;
										bool flag7 = obj13 == null;
										record = (Record)(object)_Canon;
										if (!flag7)
										{
											// not recovered: Unmanaged memory load: [v288 @ X8_v42+30]
											bool flag8 = (nint)0 == 0;
											record = (Record)(object)_Canon;
											if (!flag8)
											{
												// not recovered: Unmanaged memory load: [v288 @ X8_v42+30]
												object obj15 = (nint)0 + (nint)16;
												obj15 = text;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CD4C08]
												object obj16 = 0;
												object obj17 = obj16;
												// not recovered: Unmanaged memory load: [v370 @ X8_v45+98]
												object obj18 = 0;
												bool flag9 = (UnityEngine.Object)obj18;
												bool flag10 = !flag9;
												string text2 = null;
												if (!flag10)
												{
													object obj19 = obj16;
													// not recovered: Unmanaged memory load: [v396 @ X8_v53+98]
													object obj20 = 0;
													bool flag11 = obj20 == null;
													record = null;
													if (flag11)
													{
														goto IL_0322;
													}
													((RoomManager)obj20)._0024WGUZED(text);
													object obj21 = 0;
													text2 = text;
												}
												// not recovered: Method not found @1A18DE4
												UnityEngine.Object obj22 = default;
												bool flag12 = obj22;
												bool flag13 = !flag12;
												record = null;
												if (!flag13)
												{
													// not recovered: Method not found @1A18DE4
													object obj23 = default;
													bool flag14 = obj23 == null;
													record = null;
													if (flag14)
													{
														goto IL_0322;
													}
													_ = 0;
													record = null;
												}
												goto IL_05bb;
											}
										}
										goto IL_0322;
									}
								}
								goto IL_05bb;
							}
						}
						goto IL_0322;
					}
				}
			}
		}
		goto IL_03be;
		IL_0322:
		NullReferenceException ex = new NullReferenceException();
		bool flag15 = (nint)record != 1;
		NullReferenceException ex2 = ex;
		if (!flag15)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj24 = 0;
			object obj26 = default;
			object obj25 = obj26;
			// not recovered: Method not found @1834088
			object obj28 = default;
			object obj27 = obj28 & 1;
			if (obj27 != null)
			{
				// not recovered: Method not found @3AE3D80
				goto IL_03be;
			}
			// not recovered: Method not found @3AE3E10
			object obj29 = obj26;
			record = (Record)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			object obj21 = 0;
			NullReferenceException ex3 = default;
			ex2 = ex3;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_03be:
		return false;
		IL_05bb:
		object obj30 = obj;
		// not recovered: Unmanaged memory load: [v329 @ X8_v29+98]
		object obj31 = 0;
		object obj32 = obj31;
		if (obj31 != null)
		{
			// not recovered: Unmanaged memory load: [v290 @ X8_v31+30]
			_0024IfNkPY((Record)0);
			object obj33 = obj;
			// not recovered: Unmanaged memory load: [v356 @ X8_v34+98]
			object obj34 = 0;
			if (obj34 != null)
			{
				((PlayerStats)obj34)._0024qOZBlu();
				return true;
			}
		}
		goto IL_0322;
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1AB7014", Offset = "0x1AB3014", Length = "0x210")]
	private void _0024cTmIgK(Record _1)
	{
		Record record = _0024SNOtem;
		if (string.IsNullOrEmpty(record.name))
		{
			object obj = _0024SNOtem + 16;
			obj = _1.name;
			// not recovered: Method not found @1833880
		}
		Record record2 = _0024SNOtem;
		bool flag = _1.kills < 1000000;
		object obj2 = !flag;
		object obj3 = _1.kills - 1000000;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		int val;
		int deaths;
		object obj6;
		if (obj5 == null)
		{
			int kills = Math.Max(record2.kills, _1.kills);
			record2.kills = kills;
			obj6 = _0024SNOtem + 28;
			val = (int)obj6;
			deaths = _1.deaths;
		}
		else
		{
			obj6 = _0024SNOtem + 28;
			val = (int)obj6;
			deaths = _1.deaths;
		}
		int num = Math.Max(val, deaths);
		obj6 = num;
		Record record3 = _0024SNOtem;
		int bestStreak = Math.Max(record3.bestStreak, _1.bestStreak);
		record3.bestStreak = bestStreak;
		Record record4 = _0024SNOtem;
		int matches = Math.Max(record4.matches, _1.matches);
		record4.matches = matches;
		Record record5 = _0024SNOtem;
		int stims = Math.Max(record5.stims, _1.stims);
		record5.stims = stims;
		Record record6 = _0024SNOtem;
		double seconds = Math.Max(record6.seconds, _1.seconds);
		record6.seconds = seconds;
		Record record7 = _0024SNOtem;
		if (_1.firstPlayed >= 1 && _1.firstPlayed < record7.firstPlayed)
		{
			record7.firstPlayed = _1.firstPlayed;
			record7 = _0024SNOtem;
		}
		// not recovered: Unmanaged memory load: [3CD99C8]
		object obj7 = 0;
		int version = Math.Max(record7.version, _1.version);
		record7.version = version;
		_0024IfNkPY(_0024SNOtem);
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v271 @ X8_v9+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v272 @ X8_v10+8]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v272 @ X8_v10+8]
		if ((nint)0 != 0)
		{
			// not recovered: Indirect jump: [v202 @ X8_v11+18] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x1AB6370", Offset = "0x1AB2370", Length = "0x264")]
	private unsafe void _0024GdsFEk()
	{
		PlayerDataStorageInterface playerDataStorageInterface = _0024SDiUNJ();
		bool flag = playerDataStorageInterface == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			bool flag3 = _0024qMkYzo == null;
			bool flag4 = !flag3;
			object obj2 = !flag4;
			if (obj2 == null)
			{
				_0024FCFbru = false;
				_0024noLiGP = true;
				float unscaledTime = Time.unscaledTime;
				Record record = _0024SNOtem;
				float num = unscaledTime + cloudSaveEvery;
				_0024HsFkHv = num;
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime = default;
				long ticks = dateTime.Ticks;
				record.lastPlayed = ticks;
				Encoding uTF = Encoding.UTF8;
				string text = JsonUtility.ToJson(_0024SNOtem);
				nint num2 = (nint)uTF;
				// not recovered: Indirect call: [v199 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				object obj3 = this + 96;
				object obj4 = default;
				obj3 = obj4;
				// not recovered: Method not found @1833880
				_ = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD9EB0]
				object obj5 = 0;
				Utf8String utf8String = (string)obj5;
				object obj7 = default;
				object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 8));
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD9EC0]
				object obj8 = 0;
				object obj9 = default;
				OnWriteFileDataCallback onWriteFileDataCallback = new OnWriteFileDataCallback(this, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CD9EC8]
				obj9 = 0;
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 24));
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD9EB8]
				object obj11 = 0;
				object obj12 = default;
				OnWriteFileCompleteCallback completionCallback = new OnWriteFileCompleteCallback(this, (IntPtr)obj12);
				// not recovered: Unmanaged memory load: [3CD9ED0]
				obj12 = 0;
				WriteFileOptions writeOptions = default;
				PlayerDataStorageFileTransferRequest playerDataStorageFileTransferRequest = playerDataStorageInterface.WriteFile(ref writeOptions, null, completionCallback);
			}
		}
	}

	[Token(Token = "0x6000500")]
	[Address(RVA = "0x1AB7224", Offset = "0x1AB3224", Length = "0xE8")]
	private unsafe WriteResult _0024BeEvpN(ref WriteFileDataCallbackInfo _1, out ArraySegment<byte> _2)
	{
		byte[] array = _0024DQyVbm;
		if (_0024DQyVbm != null)
		{
			int val = array.Length - _0024LdrHIc;
			int num = Math.Min((int)_1.DataBufferLengthBytes__BackingField, val);
			// not recovered: Method not found @2724860
			ref ArraySegment<byte> reference = ref *(ArraySegment<byte>*)null;
			// not recovered: Method not found @1833880
			byte[] array2 = _0024DQyVbm;
			int num2 = (_0024LdrHIc += num);
			if (_0024DQyVbm != null)
			{
				if (num2 >= array2.Length)
				{
					return WriteResult.CompleteRequest;
				}
				return WriteResult.ContinueWriting;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (WriteResult)ex;
	}

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1AB730C", Offset = "0x1AB330C", Length = "0xFC")]
	private unsafe void _0024iqoLve(ref WriteFileCallbackInfo _1)
	{
		_0024noLiGP = false;
		if (_1.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD9EF8]
			object obj = 0;
			_0024FCFbru = true;
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + 30f;
			_0024HsFkHv = num;
			object obj2 = default;
			string text = ((Enum)(&obj2)).ToString();
			string message = (string)obj + text;
			Debug.LogWarning(message);
		}
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1AB7408", Offset = "0x1AB3408", Length = "0xF0")]
	public static string _0024PHcpQz(double _1)
	{
		// not recovered: Unmanaged memory load: [3CD9F00]
		object obj = 0;
		double num = _1 / 4.633641066610819E+18;
		if (num > 59.0)
		{
			// not recovered: Unmanaged memory load: [3CD9F08]
			object obj2 = 0;
			int num2 = default;
			string text = num2.ToString();
			string text2 = num2.ToString();
			return text + (string)obj2 + text2 + (string)obj;
		}
		int num3 = default;
		string text3 = num3.ToString();
		return text3 + (string)obj;
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x1AB74F8", Offset = "0x1AB34F8", Length = "0x9C")]
	public PlayerStats()
	{
		// not recovered: Unmanaged memory load: [3CD9F10]
		object obj = 0;
		changeSaveDelay = 3f;
		// not recovered: Unmanaged memory load: [A1D610]
		cloudSaveEvery = 0f;
		List<byte> list = new List<byte>();
		object obj2 = this + 88;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
