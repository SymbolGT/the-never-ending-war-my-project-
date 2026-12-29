using System;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000045")]
public struct SandboxId : IEquatable<SandboxId>
{
	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x0")]
	private string _value;

	[Token(Token = "0x40000C3")]
	private const string PreProductionEnvironmentRegex = "^p\\-[a-zA-Z\\d]{30}$";

	[Token(Token = "0x1700001B")]
	public string Value
	{
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x1BDBF68", Offset = "0x1BD7F68", Length = "0x8")]
		readonly get
		{
			return _value;
		}
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x1BDB614", Offset = "0x1BD7614", Length = "0x164")]
		set
		{
			if (value == _value)
			{
				return;
			}
			if (string.IsNullOrEmpty(_value))
			{
				bool flag = string.IsNullOrEmpty(value);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj != null)
				{
					return;
				}
			}
			string value2;
			if (value != null)
			{
				value2 = _value;
				string value3 = value.ToLower();
				_value = value3;
				// not recovered: Method not found @1833880
				bool flag3 = IsValid();
				bool flag4 = !flag3;
				object obj2 = !flag4;
				if (obj2 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CE14A8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CE11E0]
				object obj4 = 0;
				string text = (string)obj4;
				string text2 = (string)obj3 + _value + (string)obj4;
				bool flag5 = _value == null;
				string text3 = null;
				string message = text2;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CE14A0]
					object obj5 = 0;
					text3 = (string)obj4;
					string text4 = text2 + (string)obj5 + _value + (string)obj4;
					text = _value;
					message = text4;
				}
				Debug.LogWarning(message);
			}
			else
			{
				string text = null;
				value2 = null;
			}
			_value = value2;
			// not recovered: Method not found @1833880
		}
	}

	[JsonIgnore]
	[Token(Token = "0x1700001C")]
	public readonly bool IsEmpty
	{
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x1BD6A3C", Offset = "0x1BD2A3C", Length = "0xA0")]
		get
		{
			if (string.IsNullOrWhiteSpace(_value))
			{
				return true;
			}
			// not recovered: Unmanaged memory load: [3CD75F8]
			object obj = 0;
			Guid guid = default;
			string text = guid.ToString((string)obj);
			if (text != null)
			{
				return text.Equals(_value);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1BD6980", Offset = "0x1BD2980", Length = "0xBC")]
	public bool IsValid()
	{
		if (string.IsNullOrWhiteSpace(_value))
		{
			return false;
		}
		if (Guid.TryParse(_value, out var _))
		{
			return true;
		}
		// not recovered: Unmanaged memory load: [3CE10D0]
		object pattern = 0;
		return Regex.IsMatch(_value, (string)pattern);
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1BDBF70", Offset = "0x1BD7F70", Length = "0x8")]
	public static bool IsNullOrWhiteSpace(string sandboxString)
	{
		return string.IsNullOrWhiteSpace(sandboxString);
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1BDBF78", Offset = "0x1BD7F78", Length = "0x8")]
	public static bool IsNullOrWhiteSpace(SandboxId sandboxId)
	{
		return string.IsNullOrWhiteSpace((string)sandboxId);
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1BDBF80", Offset = "0x1BD7F80", Length = "0x1C")]
	public static SandboxId FromString(string sandboxString)
	{
		SandboxId result = default;
		result.Value = sandboxString;
		return result;
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1BD7D84", Offset = "0x1BD3D84", Length = "0xC")]
	public readonly bool Equals(SandboxId other)
	{
		return _value == (string)other;
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1BDBF9C", Offset = "0x1BD7F9C", Length = "0x74")]
	public override readonly bool Equals(object obj)
	{
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CE10B0]
			object obj2 = 0;
			if (obj == obj2)
			{
				string value = _value;
				// not recovered: Unmanaged memory load: [obj @ X1 (System.Object)+10]
				return value == (string)0;
			}
		}
		return false;
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1BDC010", Offset = "0x1BD8010", Length = "0x18")]
	public unsafe override readonly int GetHashCode()
	{
		int num = (int)_value;
		if (_value != null)
		{
			int value = ((int*)num)->m_value;
			// not recovered: Indirect jump: [v3 @ X8_v1 (System.Int32)+150] (should have been resolved before IL gen)
		}
		return (int)_value;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1BDC028", Offset = "0x1BD8028", Length = "0x8")]
	public override readonly string ToString()
	{
		return _value;
	}
}
