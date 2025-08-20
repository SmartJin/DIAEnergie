using Opc.Ua;

namespace OpcUaHelper;

public class OpcNodeAttribute
{
	public string Name { get; set; }

	public string Type { get; set; }

	public StatusCode StatusCode { get; set; }

	public object Value { get; set; }
}
