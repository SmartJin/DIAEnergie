using System;
using System.Collections.Generic;
using System.Linq;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels;
using Lib.Domain.ViewModels.QbeModels;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExportCarbonService
{
	private static IWorkbook _workbook;

	private static readonly object LockObj = new object();

	public static readonly string[] Types = new string[4] { "None", "Add", "Update", "Delete" };

	public static readonly IList<string> CarbonDetailSheetHeadersList = new List<string> { "langLblId", "langLblYear", "langLblMonth", "langLblValue" };

	public static readonly IList<string> CarbonSheetHeadersList = new List<string> { "langLblType", "langLblId", "langLblArea", "langLblName", "langLblUnit", "langLblReference", "langLblRemark", "langLblClass" };

	private static readonly HashSet<string> CarbonAreaMap = new HashSet<string>();

	private static readonly HashSet<string> UnitMap = new HashSet<string>();

	private static readonly HashSet<string> ClassMap = new HashSet<string>();

	private static readonly Dictionary<int, string> CarbonAreaPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> UnitPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> ClassDict = new Dictionary<int, string>();

	private static List<DIAE_carbonViewModel> _carbonList = new List<DIAE_carbonViewModel>();

	private static List<DIAE_carbonDetailMapModel> _carbonDetailList = new List<DIAE_carbonDetailMapModel>();

	public static IWorkbook GetExportWorkbook(DIAE_carbonQbeModel qbe)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		lock (LockObj)
		{
			_workbook = (IWorkbook)new XSSFWorkbook();
			CreateCarbonHiddenSheet(qbe);
			CreateCarbonDetailSheet(qbe);
			ValidateCarbonDetailSheet();
			CreateCarbonPublicSheet(qbe);
			ValidateCarbonSheet();
			return _workbook;
		}
	}

	private static void CreateCarbonPublicSheet(DIAE_carbonQbeModel qbe)
	{
		ISheet sheet = _workbook.CreateSheet("Carbon");
		int sheetIndex = _workbook.GetSheetIndex("Carbon");
		_workbook.SetActiveSheet(sheetIndex);
		_workbook.SetSelectedTab(sheetIndex);
		CreateHeaderRow(sheet, CarbonSheetHeadersList, ((GenericQbeModel)qbe).Lang);
		InnsertCarbonPublicContent(qbe);
		AutoFitColumeWidth(sheet, CarbonSheetHeadersList);
	}

	private static void CreateCarbonDetailSheet(DIAE_carbonQbeModel qbe)
	{
		ISheet sheet = _workbook.CreateSheet("CarbonDetail");
		_workbook.GetSheetIndex("CarbonDetail");
		CreateHeaderRow(sheet, CarbonDetailSheetHeadersList, ((GenericQbeModel)qbe).Lang);
		InnsertCarbonDetailContent(qbe);
		AutoFitColumeWidth(sheet, CarbonDetailSheetHeadersList);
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
			string cellValue = DataHandlerCommon._GetXMLNode("DIAE_carbon.aspx.xml", headerList[i], lang);
			ICell obj = val.CreateCell(i);
			obj.SetCellValue(cellValue);
			obj.CellStyle = val2;
		}
		sheet.CreateFreezePane(0, 1);
	}

	private static void InnsertCarbonDetailContent(DIAE_carbonQbeModel qbe)
	{
		ISheet sheet = _workbook.GetSheet("CarbonDetail");
		_carbonDetailList = DIAE_carbonSQLRepository.GetCollectinDetailBy(qbe).ToList();
		int num = 0;
		for (int i = 0; i < _carbonDetailList.Count; i++)
		{
			DIAE_carbonDetailMapModel val = _carbonDetailList[i];
			if (val.Month != 0)
			{
				num++;
				sheet.CreateRow(num);
				IRow row = sheet.GetRow(num);
				row.CreateCell(0).SetCellValue((double)val.CarbonId);
				row.CreateCell(1).SetCellValue((double)val.Year);
				row.CreateCell(2).SetCellValue((double)val.Month);
				row.CreateCell(3).SetCellValue(Convert.ToDouble(val.Value));
			}
		}
	}

	private static void InnsertCarbonPublicContent(DIAE_carbonQbeModel qbe)
	{
		ISheet sheet = _workbook.GetSheet("Carbon");
		_carbonList = DIAE_carbonSQLRepository.GetCollectin(qbe).ToList();
		int num = 0;
		for (int i = 0; i < _carbonList.Count; i++)
		{
			DIAE_carbonViewModel val = _carbonList[i];
			num++;
			sheet.CreateRow(num);
			IRow row = sheet.GetRow(num);
			row.CreateCell(0).SetCellValue(Types[0]);
			row.CreateCell(1).SetCellValue((double)val.Id);
			string value = "";
			CarbonAreaPathDict.TryGetValue(val.AreaId, out value);
			row.CreateCell(2).SetCellValue(value);
			row.CreateCell(3).SetCellValue(val.Name);
			string value2 = "";
			UnitPathDict.TryGetValue(val.UnitId, out value2);
			row.CreateCell(4).SetCellValue(value2);
			row.CreateCell(5).SetCellValue(val.Reference);
			row.CreateCell(6).SetCellValue(val.Remark);
			string value3 = "";
			ClassDict.TryGetValue(val.Class, out value3);
			row.CreateCell(7).SetCellValue(value3);
		}
	}

	private static void ValidateCarbonDetailSheet()
	{
	}

	private static void ValidateCarbonSheet()
	{
		ISheet sheet = _workbook.GetSheet("Carbon");
		AddSingleColumnDataConstraint(sheet, 0, Types);
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "CarbonArea", CarbonAreaMap.Count);
		AddSingleColumnDataConstraint(sheet, 2, constraintInput);
		constraintInput = string.Format("{0}!$A$1:$A${1}", "unit", UnitMap.Count);
		AddSingleColumnDataConstraint(sheet, 4, constraintInput);
		constraintInput = string.Format("{0}!$A$1:$A${1}", "Class", ClassMap.Count);
		AddSingleColumnDataConstraint(sheet, 7, constraintInput);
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

	private static void CreateCarbonHiddenSheet(DIAE_carbonQbeModel qbe)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		int pTotal = 0;
		List<DIAE_carbonAreaMapModel> list = DIAE_carbonAreaSQLRepository.GetCollectinBy(new DIAE_carbonAreaQbeModel
		{
			OrderBy = "Name"
		}).ToList();
		ISheet val = _workbook.CreateSheet("CarbonArea");
		CarbonAreaPathDict.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			IRow obj = val.CreateRow(i);
			obj.CreateCell(0).SetCellValue(list[i].Name);
			obj.CreateCell(1).SetCellValue((double)list[i].Id);
			CarbonAreaMap.Add(list[i].Name);
			CarbonAreaPathDict.Add(list[i].Id, list[i].Name);
		}
		HiddenSheet("CarbonArea");
		List<DIAE_unMapModel> list2 = DIAE_unSQLRepository.GetCollectionby(new DIAE_unQbeModel
		{
			OrderBy = "c.unm",
			lang = ((GenericQbeModel)qbe).Lang
		}, out pTotal).ToList();
		val = _workbook.CreateSheet("unit");
		UnitPathDict.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			IRow obj2 = val.CreateRow(j);
			obj2.CreateCell(0).SetCellValue(list2[j].unm);
			obj2.CreateCell(1).SetCellValue((double)list2[j].unid);
			UnitMap.Add(list2[j].unm);
			UnitPathDict.Add(list2[j].unid, list2[j].unm);
		}
		HiddenSheet("unit");
		val = _workbook.CreateSheet("Class");
		ClassDict.Clear();
		for (int k = 1; k < 7; k++)
		{
			string text = DataHandlerCommon._GetXMLNode("DIAE_carbon.aspx.xml", "langClass" + k, ((GenericQbeModel)qbe).Lang);
			IRow obj3 = val.CreateRow(k - 1);
			obj3.CreateCell(0).SetCellValue(text);
			obj3.CreateCell(1).SetCellValue((double)k);
			ClassMap.Add(text);
			ClassDict.Add(k, text);
		}
		HiddenSheet("Class");
	}

	private static void HiddenSheet(string sheetName)
	{
		int sheetIndex = _workbook.GetSheetIndex(sheetName);
		_workbook.SetSheetHidden(sheetIndex, (SheetState)1);
	}
}
