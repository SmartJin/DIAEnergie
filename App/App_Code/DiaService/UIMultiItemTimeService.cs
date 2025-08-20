using Newtonsoft.Json.Linq;

namespace DiaService;

public class UIMultiItemTimeService
{
	public JArray GetChart(string hid, string kid)
	{
		return MultiItemTime.OPT_GetJArrayItemTime(kid, "", hid);
	}
}
