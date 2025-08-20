using System;
using System.Collections.Generic;
using System.Linq;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExportCalendarService
{
	private static IWorkbook _workbook;

	private static readonly object LockObj = new object();

	public static readonly IList<string> CalendarSheetHeadersList = new List<string> { "langLblTitle", "langCalDate", "langCalExp" };

	private static readonly HashSet<string> CaleMap = new HashSet<string>();

	private static readonly Dictionary<int, string> CalendarPathDict = new Dictionary<int, string>();

	private static List<DIAE_hdMapModel> _hdList = new List<DIAE_hdMapModel>();

	public static IWorkbook GetExportWorkbook(string type, string cid, string year, string lang)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		lock (LockObj)
		{
			_workbook = (IWorkbook)new XSSFWorkbook();
			CreateCalendarHiddenSheet(cid);
			short cid2 = Convert.ToInt16(cid);
			CreateCaleWOSheet(cid2, year, lang);
			ValidateCaleWOSheet(year);
			CreateCalePublicSheet(cid2, year, lang);
			ValidateCalePublicSheet(year);
			if (type != "0")
			{
				HiddenSheet("weekoff");
			}
			return _workbook;
		}
	}

	private static void CreateCalePublicSheet(short cid, string year, string lang)
	{
		ISheet sheet = _workbook.CreateSheet("public");
		int sheetIndex = _workbook.GetSheetIndex("public");
		_workbook.SetActiveSheet(sheetIndex);
		_workbook.SetSelectedTab(sheetIndex);
		CreateHeaderRow(sheet, CalendarSheetHeadersList, lang);
		InnsertCalePublicContent(cid, year);
		AutoFitColumeWidth(sheet, CalendarSheetHeadersList);
	}

	private static void CreateCaleWOSheet(short cid, string year, string lang)
	{
		ISheet sheet = _workbook.CreateSheet("weekoff");
		_workbook.GetSheetIndex("weekoff");
		CreateHeaderRow(sheet, CalendarSheetHeadersList, lang);
		InnsertCaleWOContent(cid, year);
		AutoFitColumeWidth(sheet, CalendarSheetHeadersList);
	}

	private static void AutoFitColumeWidth(ISheet sheet, ICollection<string> headerList)
	{
		for (int i = 0; i < headerList.Count; i++)
		{
			sheet.AutoSizeColumn(i);
		}
	}

	private static void CreateHeaderRow(ISheet sheet, IList<string> headerList, string lang)
	{
		IRow val = sheet.CreateRow(0);
		ICellStyle val2 = _workbook.CreateCellStyle();
		val2.FillForegroundColor = IndexedColors.Aqua.Index;
		val2.FillPattern = (FillPattern)1;
		for (int i = 0; i < headerList.Count; i++)
		{
			string cellValue = DataHandlerCommon._GetXMLNode("Calendar.aspx.xml", headerList[i], lang);
			ICell obj = val.CreateCell(i);
			obj.SetCellValue(cellValue);
			obj.CellStyle = val2;
		}
		sheet.CreateFreezePane(0, 1);
	}

	private static void InnsertCaleWOContent(short cid, string year)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		DIAE_hdQbeModel val = new DIAE_hdQbeModel
		{
			id_cld = cid,
			s_time = year + "-01-01 00:00:00",
			e_time = year + "-12-31 00:00:00",
			wotype = "W"
		};
		int pTotal = 0;
		ISheet sheet = _workbook.GetSheet("weekoff");
		_hdList = DIAE_hdSQLRepository.GetCollectionby(val, out pTotal).ToList();
		int num = 0;
		for (int i = 0; i < _hdList.Count; i++)
		{
			DIAE_hdMapModel val2 = _hdList[i];
			num++;
			sheet.CreateRow(num);
			IRow row = sheet.GetRow(num);
			string value = "";
			CalendarPathDict.TryGetValue(val2.id_cld, out value);
			row.CreateCell(0).SetCellValue(value);
			row.CreateCell(1).SetCellValue(val2.ts.ToString("yyyy/MM/dd"));
			row.CreateCell(2).SetCellValue(val2.cm);
		}
	}

	private static void InnsertCalePublicContent(short cid, string year)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		string oldValue = "ND;";
		DIAE_hdQbeModel val = new DIAE_hdQbeModel
		{
			id_cld = cid,
			s_time = year + "-01-01 00:00:00",
			e_time = year + "-12-31 00:00:00"
		};
		new List<string>();
		val.wotype = "N";
		int pTotal = 0;
		ISheet sheet = _workbook.GetSheet("public");
		_hdList = DIAE_hdSQLRepository.GetCollectionby(val, out pTotal).ToList();
		int num = 0;
		for (int i = 0; i < _hdList.Count; i++)
		{
			DIAE_hdMapModel val2 = _hdList[i];
			num++;
			sheet.CreateRow(num);
			IRow row = sheet.GetRow(num);
			string value = "";
			CalendarPathDict.TryGetValue(val2.id_cld, out value);
			row.CreateCell(0).SetCellValue(value);
			row.CreateCell(1).SetCellValue(val2.ts.ToString("yyyy/MM/dd"));
			row.CreateCell(2).SetCellValue(val2.cm.Replace(oldValue, ""));
		}
	}

	private static void ValidateCaleWOSheet(string year)
	{
		ISheet sheet = _workbook.GetSheet("weekoff");
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "calendar", CaleMap.Count);
		AddSingleColumnDataConstraint(sheet, 0, constraintInput);
		AddSingleColumnDateConstraint(sheet, 1, 0, "DATE(" + year + ",1,1)", "DATE(" + year + ",12,31)", "yyyy-MM-dd");
	}

	private static void ValidateCalePublicSheet(string year)
	{
		ISheet sheet = _workbook.GetSheet("public");
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "calendar", CaleMap.Count);
		AddSingleColumnDataConstraint(sheet, 0, constraintInput);
		AddSingleColumnDateConstraint(sheet, 1, 0, "DATE(" + year + ",1,1)", "DATE(" + year + ",12,31)", "yyyy-MM-dd");
	}

	private static void ValidateZeroOneColumn(ISheet sheet, int columnNum)
	{
		string[] constraintInput = new string[2] { "0", "1" };
		AddSingleColumnDataConstraint(sheet, columnNum, constraintInput);
	}

	private static void AddSingleColumnDateConstraint(ISheet sheet, int columnNum, int opType, string formula1, string formula2, string dateFormat)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		CellRangeAddressList val = new CellRangeAddressList();
		val.AddCellRangeAddress(1, columnNum, 16384, columnNum);
		IDataValidationHelper dataValidationHelper = sheet.GetDataValidationHelper();
		IDataValidationConstraint val2 = dataValidationHelper.CreateDateConstraint(opType, formula1, formula2, dateFormat);
		XSSFDataValidation val3 = (XSSFDataValidation)dataValidationHelper.CreateValidation(val2, val);
		val3.ShowErrorBox = true;
		sheet.AddValidationData((IDataValidation)(object)val3);
	}

	private static void AddSingleColumnDataConstraint(ISheet sheet, int columnNum, dynamic constraintInput)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CellRangeAddressList val = new CellRangeAddressList();
		val.AddCellRangeAddress(1, columnNum, 16384, columnNum);
		IDataValidationHelper dataValidationHelper = sheet.GetDataValidationHelper();
		dynamic val2 = ((constraintInput is string) ? dataValidationHelper.CreateFormulaListConstraint(constraintInput) : dataValidationHelper.CreateExplicitListConstraint(constraintInput));
		XSSFDataValidation val3 = (XSSFDataValidation)dataValidationHelper.CreateValidation(val2, val);
		val3.ShowErrorBox = true;
		sheet.AddValidationData((IDataValidation)(object)val3);
	}

	private static void CreateCalendarHiddenSheet(string cid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		int pTotal = 0;
		DIAE_hd_cldQbeModel val = new DIAE_hd_cldQbeModel();
		short result = 0;
		short.TryParse(cid, out result);
		val.id = result;
		List<DIAE_hd_cldMapModel> list = DIAE_hd_cldSQLRepository.GetCollectionby(val, out pTotal).ToList();
		ISheet val2 = _workbook.CreateSheet("calendar");
		CalendarPathDict.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			IRow obj = val2.CreateRow(i);
			obj.CreateCell(0).SetCellValue(list[i].name);
			obj.CreateCell(1).SetCellValue((double)list[i].id);
			CaleMap.Add(list[i].name);
			CalendarPathDict.Add(list[i].id, list[i].name);
		}
		HiddenSheet("calendar");
	}

	private static void HiddenSheet(string sheetName)
	{
		int sheetIndex = _workbook.GetSheetIndex(sheetName);
		_workbook.SetSheetHidden(sheetIndex, (SheetState)1);
	}
}
