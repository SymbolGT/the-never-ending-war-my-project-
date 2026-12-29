using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Logging;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000080")]
public class UIDebugLog : MonoBehaviour
{
	[Header("Debug Log UI")]
	[Token(Token = "0x4000224")]
	[FieldOffset(Offset = "0x20")]
	public bool DisableOnScreenLog;

	[Token(Token = "0x4000225")]
	public const int MAX_LINES_TO_DISPLAY = 7;

	[Token(Token = "0x4000226")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform DebugLogContainer;

	[Token(Token = "0x4000227")]
	[FieldOffset(Offset = "0x30")]
	public Text UIDebugLogText;

	[Token(Token = "0x4000228")]
	[FieldOffset(Offset = "0x38")]
	public ScrollRect ScrollRect;

	[Token(Token = "0x4000229")]
	[FieldOffset(Offset = "0x40")]
	private Queue<string> logCacheList;

	[Token(Token = "0x400022A")]
	private const int MaximumLogStringLength = 10000;

	[Token(Token = "0x400022B")]
	private const int MaximumLogsInCache = 100;

	[Token(Token = "0x400022C")]
	[FieldOffset(Offset = "0x48")]
	private int _currentLogStringLength;

	[Token(Token = "0x400022D")]
	[FieldOffset(Offset = "0x4C")]
	private bool _dirty;

	[Token(Token = "0x400022E")]
	[FieldOffset(Offset = "0x50")]
	private string logCache;

	[Token(Token = "0x400022F")]
	[FieldOffset(Offset = "0x58")]
	private string textFilter;

	[Token(Token = "0x4000230")]
	[FieldOffset(Offset = "0x60")]
	private bool userScroll;

	[Token(Token = "0x4000231")]
	[FieldOffset(Offset = "0x64")]
	private float deltaTime_FPS;

	[Token(Token = "0x4000232")]
	[FieldOffset(Offset = "0x68")]
	public Text FPSValue;

	[Token(Token = "0x4000233")]
	[FieldOffset(Offset = "0x70")]
	public UISampleSceneUIContainer DemoSceneContainer;

	[Token(Token = "0x4000234")]
	[FieldOffset(Offset = "0x78")]
	public GameObject[] OptionElements;

	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x80")]
	public Button LogLevelMenuButton;

	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x88")]
	private bool optionsVisible;

	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x8C")]
	private float initialFlexHeight;

	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x90")]
	private bool visible;

	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x91")]
	private bool expanded;

	[Header("Log Level Menu")]
	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0x98")]
	public ScrollRect LogLevelScrollView;

	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0xA0")]
	public Transform LogLevelContentContainer;

	[Token(Token = "0x400023C")]
	[FieldOffset(Offset = "0xA8")]
	public UIDebugLogLevelMenuItem LogLevelTemplate;

	[Token(Token = "0x400023D")]
	[FieldOffset(Offset = "0xB0")]
	private UIDebugLogLevelMenuItem allCategoriesMenuItem;

	[Token(Token = "0x400023E")]
	[FieldOffset(Offset = "0xB8")]
	private List<UIDebugLogLevelMenuItem> logLevelMenuItems;

	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0xC0")]
	private bool ignoreLogLevelChange;

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x1C30814", Offset = "0x1C2C814", Length = "0xC8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x1C30E64", Offset = "0x1C2CE64", Length = "0xC")]
	public void OnScollDragBegin()
	{
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x1C30E70", Offset = "0x1C2CE70", Length = "0x44")]
	public void OnScollDragEnd()
	{
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x1C30EB4", Offset = "0x1C2CEB4", Length = "0x18")]
	public void OnScrollValueChanged(Vector2 value)
	{
	}

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x1C308DC", Offset = "0x1C2C8DC", Length = "0x588")]
	private void BuildLogLevelMenu()
	{
	}

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x1C310A4", Offset = "0x1C2D0A4", Length = "0x164")]
	private UIDebugLogLevelMenuItem CreateLogCategoryItem(LogCategory Category)
	{
		return null;
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x1C31438", Offset = "0x1C2D438", Length = "0x21C")]
	public void OnLogLevelChanged(LogCategory Category, LogLevel Level)
	{
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x1C31654", Offset = "0x1C2D654", Length = "0xA0")]
	public void ScrollToLogLevelItem(UIDebugLogLevelMenuItem item)
	{
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x1C316F4", Offset = "0x1C2D6F4", Length = "0x2BC")]
	public void ToggleLogLevelMenu()
	{
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x1C319B0", Offset = "0x1C2D9B0", Length = "0x138")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x1C31AE8", Offset = "0x1C2DAE8", Length = "0xDC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x1C31BC4", Offset = "0x1C2DBC4", Length = "0x3F0")]
	private void UpdateLogCache(string entry, string stackTrace, LogType type)
	{
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x1C31FB4", Offset = "0x1C2DFB4", Length = "0x244")]
	private string GetLastEntries()
	{
		return null;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x1C321F8", Offset = "0x1C2E1F8", Length = "0x48")]
	public void OnTextFilterEdit(string newFilter)
	{
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x1C32240", Offset = "0x1C2E240", Length = "0x7C")]
	public void ToggleOptions()
	{
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0x1C322BC", Offset = "0x1C2E2BC", Length = "0xE4")]
	public void ToggleExpand()
	{
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x1C323A0", Offset = "0x1C2E3A0", Length = "0x9C")]
	public void ToggleLogVisibility()
	{
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0x1C3246C", Offset = "0x1C2E46C", Length = "0x198")]
	private void Update()
	{
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x1C32604", Offset = "0x1C2E604", Length = "0x1C")]
	private void ScrollToBottom()
	{
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0x1C32620", Offset = "0x1C2E620", Length = "0xC0")]
	public UIDebugLog()
	{
	}
}
