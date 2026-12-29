using Cpp2ILInjected;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

[Token(Token = "0x2000007")]
internal interface ISummaryFieldsReader
{
	[Token(Token = "0x6000012")]
	void ReadSummaryFields(JToken summary, JsonSerializer serializer);
}
