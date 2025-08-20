namespace DiaConst;

public static class DaoConst
{
	public static readonly string dbType = DataHandlerCommon.GetDBType();

	public static readonly string encodeString = DataHandlerCommon.readFile("disable.dat", "\\js\\jss\\json\\");

	public static readonly string encodeKeyString = DataHandlerCommon.readFile("enable.dat", "\\js\\jss\\json\\");

	public static readonly string ConnString = DataHandlerCommon.GetConnStr(dbType);

	public static readonly string KidValue = DataHandlerDBCommon.GetDeviceID();

	public static string SaveInterval = DataHandlerDBCommon._GetPMTValue("RCI", KidValue);

	public static readonly string WebApiTimeOut = DataHandlerCommon.GetWebApiTimeOut();

	public static readonly string CTY = DataHandlerDBCommon._GetPMTValue("CTY", KidValue);

	public static readonly string Lang = DataHandlerDBCommon._GetPMTValue("Lang", KidValue);

	public static readonly string noAuthority = "Lost Token";

	public static readonly string invalidParameter = "invalid parameter";

	public static readonly string specialCharactors = "-,;,(,),<,>,{,},:,',%,~";

	public static readonly string csrfError = "csrf error";

	public static readonly string stringKey = DataHandlerCommon.GetGuid();
}
