using System.Data;
using Newtonsoft.Json.Linq;

public class DiaUsrManComponent : DiaUiComponentBase
{
	public override JArray GetChartInfo(string kid, string pgid, string hid)
	{
		string pError = "";
		string text = "tp, tid, hl, kl, udtp, maphtml";
		string format = "SELECT {0} FROM DIAE_ud WHERE hid = '{1}' AND kid = '{2}' AND pgid = {3}";
		DataTable dataTable = ADODBInterface.OpenDataTable(DiaUiComponentBase.connString, string.Format(format, text, hid, kid, pgid), out pError);
		if (!IsValidCondition(dataTable))
		{
			dataTable.Dispose();
			return JArray.Parse(defaultEmptyArray);
		}
		return JArray.Parse(dataTable.Rows[0]["maphtml"].ToString());
	}
}
