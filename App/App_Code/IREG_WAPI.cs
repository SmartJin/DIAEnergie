using System.Data;

public interface IREG_WAPI
{
	string GetFormula();

	string GetCoer();

	string GetChartData();

	string GetPerFmce(int pfid, out DataTable EnergySave);
}
