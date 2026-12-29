using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000023")]
public class LobbyAttribute
{
	[Token(Token = "0x40000A9")]
	[FieldOffset(Offset = "0x10")]
	public LobbyAttributeVisibility Visibility;

	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x14")]
	public AttributeType ValueType = AttributeType.String;

	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x18")]
	public string Key;

	[Token(Token = "0x40000AC")]
	[FieldOffset(Offset = "0x20")]
	public long? AsInt64;

	[Token(Token = "0x40000AD")]
	[FieldOffset(Offset = "0x30")]
	public double? AsDouble;

	[Token(Token = "0x40000AE")]
	[FieldOffset(Offset = "0x40")]
	public bool? AsBool;

	[Token(Token = "0x40000AF")]
	[FieldOffset(Offset = "0x48")]
	public string AsString;

	[Token(Token = "0x17000003")]
	public unsafe AttributeData AsAttribute
	{
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x1C00848", Offset = "0x1BFC848", Length = "0x16C")]
		get
		{
			Utf8String utf8String = Key;
			Utf8String utf8String2 = default;
			object obj = (object)(&utf8String2);
			// not recovered: Method not found @1833880
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String2, 48));
			// not recovered: Method not found @1833880
			if (ValueType <= AttributeType.Int64)
			{
				if (ValueType != AttributeType.Boolean)
				{
					if (ValueType != AttributeType.Int64)
					{
						goto IL_0177;
					}
					AttributeDataValue attributeDataValue = AsInt64;
					object obj3 = 0;
				}
				else
				{
					AttributeDataValue attributeDataValue2 = AsBool;
				}
			}
			else if (ValueType != AttributeType.Double)
			{
				if (ValueType != AttributeType.String)
				{
					goto IL_0177;
				}
				AttributeDataValue attributeDataValue3 = AsString;
			}
			else
			{
				AttributeDataValue attributeDataValue4 = AsDouble;
				object obj3 = 0;
			}
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String2, 48));
			// not recovered: Method not found @1833880
			goto IL_0177;
			IL_0177:
			AttributeData attributeData = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((AttributeData*)(nint)attributeData)->Key__BackingField, utf8String2);
			AttributeData result = default;
			return result;
		}
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1C009B4", Offset = "0x1BFC9B4", Length = "0x174")]
	public override bool Equals(object other)
	{
		bool result;
		if (other != null)
		{
			// not recovered: Unmanaged memory load: [3CE23E8]
			object obj = 0;
			object obj2 = obj;
			nint num = (nint)other;
			// not recovered: Unmanaged memory load: [v41 @ X8_v6 (Il2CppClass<System.Object>)+128]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v40 @ X1_v2+128]
			bool flag = num2 < 0;
			object obj3 = !flag;
			object obj4 = ~obj3;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v41 @ X8_v6 (Il2CppClass<System.Object>)+A8]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v40 @ X1_v2+128]
				object obj5 = num3 + 0;
				// not recovered: Unmanaged memory load: [v92 @ X8_v9-8]
				if (0 == (nint)obj2)
				{
					AttributeType valueType = ValueType;
					// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+14]
					if ((nint)valueType != (nint)0)
					{
						goto IL_03d6;
					}
					bool flag2 = AsInt64 == (object)0;
					object obj6 = !flag2;
					// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+20]
					bool flag3 = (nint)0 == 0;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.LobbyAttribute)+28]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+28]
					bool flag4 = num4 != 0;
					result = false;
					if (!flag4)
					{
						object obj7 = obj6 ^ flag3;
						bool flag5 = obj7 == null;
						result = false;
						if (!flag5)
						{
							bool flag6 = AsDouble == (object)0;
							object obj8 = !flag6;
							// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+30]
							bool flag7 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.Samples.LobbyAttribute)+38]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+38]
							bool flag8 = num5 != 0;
							result = false;
							if (!flag8)
							{
								object obj9 = obj8 ^ flag7;
								bool flag9 = obj9 == null;
								result = false;
								if (!flag9)
								{
									bool flag10 = AsBool < (object)255;
									object obj10 = !flag10;
									object obj11 = (Nullable)AsBool - 255;
									bool flag11 = obj11 == null;
									object obj12 = !flag11;
									object obj13 = obj10 & obj12;
									object obj14 = (Nullable)AsBool & 0xFF;
									bool flag12 = obj14 == null;
									object obj15 = !flag12;
									// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+40]
									bool flag13 = (nint)0 < (nint)256;
									object obj16 = !flag13;
									object obj17 = ~obj16;
									// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+40]
									object obj18 = (nint)0 & (nint)0xFF;
									bool flag14 = obj18 == null;
									bool flag15 = obj13 == obj17;
									result = false;
									if (!flag15)
									{
										object obj19 = obj15 ^ flag14;
										bool flag16 = obj19 == null;
										result = false;
										if (!flag16)
										{
											string asString = AsString;
											// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+48]
											if (asString == (string)0)
											{
												string key = Key;
												// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+18]
												if (key == (string)0)
												{
													LobbyAttributeVisibility visibility = Visibility;
													// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+10]
													object obj20 = (nint)visibility - (nint)0;
													bool flag17 = obj20 == null;
													result = flag17;
													goto IL_041d;
												}
											}
											goto IL_03d6;
										}
									}
								}
							}
						}
					}
					goto IL_041d;
				}
			}
			InvalidCastException ex = new InvalidCastException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_041d:
		return result;
		IL_03d6:
		result = false;
		goto IL_041d;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1C00B28", Offset = "0x1BFCB28", Length = "0x14")]
	public override int GetHashCode()
	{
		if (this != null)
		{
			return base.GetHashCode();
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1C00234", Offset = "0x1BFC234", Length = "0x214")]
	public void InitFromAttribute(Epic.OnlineServices.Lobby.Attribute? attributeParam)
	{
		AttributeData? attributeData = default;
		if ((Epic.OnlineServices.Lobby.Attribute)attributeParam != (Epic.OnlineServices.Lobby.Attribute)(object)0)
		{
			object obj = (Nullable)attributeParam + 8;
			// not recovered: Method not found @3AE3D60
		}
		else
		{
			attributeData = (AttributeData?)(object)0;
			AttributeData? attributeData2 = (AttributeData?)(object)0;
		}
		// not recovered: Method not found @3AE3D60
		AttributeData value = attributeData.Value;
		Utf8String utf8String = default;
		string text = utf8String;
		object obj2 = this + 24;
		obj2 = text;
		// not recovered: Method not found @1833880
		object obj3 = default;
		AttributeDataValue attributeDataValue = default;
		if ((nint)obj3 <= 1)
		{
			if (obj3 != null)
			{
				if ((nint)obj3 == 1)
				{
					long? asInt = attributeDataValue.AsInt64;
					AsInt64 = asInt;
					_ = 0;
				}
			}
			else
			{
				bool? asBool = attributeDataValue.AsBool;
				AsBool = asBool;
			}
		}
		else if ((nint)obj3 != 2)
		{
			if ((nint)obj3 == 3)
			{
				Utf8String asUtf = attributeDataValue.AsUtf8;
				string text2 = asUtf;
				object obj4 = this + 72;
				obj4 = text2;
				// not recovered: Method not found @1833880
			}
		}
		else
		{
			double? asDouble = attributeDataValue.AsDouble;
			AsDouble = asDouble;
			_ = 0;
		}
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1BF4F84", Offset = "0x1BF0F84", Length = "0x80")]
	public LobbyAttribute()
	{
		long? num = 0L;
		AsInt64 = (long?)(object)0;
		double? num2 = 0.0;
		AsDouble = (double?)(object)0;
		bool? flag = false;
		AsBool = (bool?)(object)0;
		base._002Ector();
	}
}
