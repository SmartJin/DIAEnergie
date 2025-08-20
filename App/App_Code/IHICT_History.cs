using System;

public interface IHICT_History
{
	string _GetDataWithCarbon(string sdt, string edt, string tlnm, string carbon);

	string _GetData(string sdt, string edt, string tlnm);

	string _GetAllData(string sdt, string edt, string tlnm);

	string _GetDdlLst(string[] lst);

	string _GetConf();

	string _GetTagParent();

	string _GetConfbyCln(string clmn);

	double _GetEccVal(DateTime ts, short egy_id, int ecc_id);
}
