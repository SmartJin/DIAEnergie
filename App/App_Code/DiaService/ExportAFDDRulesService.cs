using System.Collections.Generic;
using System.Linq;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExportAFDDRulesService
{
	private static IWorkbook _workbook;

	private static readonly object LockObj = new object();

	private static readonly Dictionary<int, DIAE_hierarchyMapModel> HierarchyDict = new Dictionary<int, DIAE_hierarchyMapModel>();

	private static readonly Dictionary<int, string> HierarchyPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> EquipmentPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> TagPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> PagePathDict = new Dictionary<int, string>();

	public static readonly IList<string> AFDDRuleSheetHeadersList = new List<string>
	{
		"langLblid", "langLblHid", "langLblEid", "langLblTid", "langLblPgid", "langLblHierarchyName", "langLblEquipName", "langLblTagName", "langLblPageName", "langLblPageHeight",
		"langLblPageWidth"
	};

	public static IWorkbook GetExportWorkbook(IEnumerable<AFDDRuleMapModels> rules, string lang, string user)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		lock (LockObj)
		{
			_workbook = (IWorkbook)new XSSFWorkbook();
			CreateHierarchyMapSheet();
			CreateEquipmentHiddenSheet();
			CreateTagHiddenSheet();
			CreatePageHiddenSheet();
			CreateSheet(rules, lang);
			ValidateSheet();
			return _workbook;
		}
	}

	private static void BuildHierarchyPath()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		int pTotal;
		List<DIAE_hierarchyMapModel> source = DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel
		{
			OrderBy = "hier_id"
		}, out pTotal).ToList();
		HierarchyDict.Clear();
		HierarchyPathDict.Clear();
		foreach (DIAE_hierarchyMapModel item in source.Where((DIAE_hierarchyMapModel node) => !HierarchyDict.ContainsKey(node.hier_id)))
		{
			HierarchyDict.Add(item.hier_id, item);
		}
		foreach (KeyValuePair<int, DIAE_hierarchyMapModel> item2 in HierarchyDict)
		{
			DIAE_hierarchyMapModel value = item2.Value;
			List<string> list = new List<string>();
			while (value.parent >= 0)
			{
				list.Add(value.name);
				if (!HierarchyDict.TryGetValue(value.parent, out value))
				{
					break;
				}
			}
			list.Reverse();
			if (!HierarchyPathDict.ContainsKey(item2.Key))
			{
				HierarchyPathDict.Add(item2.Key, string.Join("/", list));
			}
		}
	}

	private static void BuildEquipPath()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		foreach (DIAE_eq item in DIAE_eqSQLRepository.GetCollectionby(new DIAE_EQQbeModel
		{
			tp = "Modbus",
			OrderBy = "eqnm"
		}).ToList())
		{
			if (!EquipmentPathDict.ContainsKey(item.eid))
			{
				EquipmentPathDict.Add(item.eid, item.eqnm);
			}
		}
	}

	private static void BuildTagPath()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DIAE_TAGQbeModel val = new DIAE_TAGQbeModel
		{
			OrderBy = "tagnm"
		};
		int pTotal = 0;
		foreach (DIAE_TAGMapModel item in DIAE_tagSQLRepository.GetCollectionby(val, out pTotal).ToList())
		{
			if (EquipmentPathDict.ContainsKey(item.Tag_Eqid) && !TagPathDict.ContainsKey(item.Tag_id))
			{
				TagPathDict.Add(item.Tag_id, item.Tag_Name);
			}
		}
	}

	private static void BuildPagePath()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		DIAE_pgQbeModel val = new DIAE_pgQbeModel
		{
			OrderBy = "pgnm"
		};
		int pTotal = 0;
		foreach (DIAE_pgMapModel item in DIAE_pgSQLRepository.GetCollectionby(val, out pTotal).ToList())
		{
			if (!PagePathDict.ContainsKey(item.pgid))
			{
				PagePathDict.Add(item.pgid, item.pgnm);
			}
		}
	}

	private static void CreateHierarchyMapSheet()
	{
		BuildHierarchyPath();
		ISheet val = _workbook.CreateSheet("hierarchyMap");
		int num = 0;
		foreach (KeyValuePair<int, string> item in HierarchyPathDict)
		{
			IRow obj = val.CreateRow(num++);
			obj.CreateCell(0).SetCellValue(item.Value);
			obj.CreateCell(1).SetCellValue((double)item.Key);
		}
		HiddenSheet("hierarchyMap");
	}

	private static void CreateEquipmentHiddenSheet()
	{
		BuildEquipPath();
		ISheet val = _workbook.CreateSheet("Equipment");
		int num = 0;
		foreach (KeyValuePair<int, string> item in EquipmentPathDict)
		{
			IRow obj = val.CreateRow(num++);
			obj.CreateCell(0).SetCellValue(item.Value);
			obj.CreateCell(1).SetCellValue((double)item.Key);
		}
		HiddenSheet("Equipment");
	}

	private static void CreateTagHiddenSheet()
	{
		BuildTagPath();
		ISheet val = _workbook.CreateSheet("tag");
		int num = 0;
		foreach (KeyValuePair<int, string> item in TagPathDict)
		{
			IRow obj = val.CreateRow(num++);
			obj.CreateCell(0).SetCellValue(item.Value);
			obj.CreateCell(1).SetCellValue((double)item.Key);
		}
		HiddenSheet("tag");
	}

	private static void CreatePageHiddenSheet()
	{
		BuildPagePath();
		ISheet val = _workbook.CreateSheet("Page");
		int num = 0;
		foreach (KeyValuePair<int, string> item in PagePathDict)
		{
			IRow obj = val.CreateRow(num++);
			obj.CreateCell(0).SetCellValue(item.Value);
			obj.CreateCell(1).SetCellValue((double)item.Key);
		}
		HiddenSheet("Page");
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

	private static void ValidateSheet()
	{
		ISheet sheet = _workbook.GetSheet("AFDDRule");
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "hierarchyMap", HierarchyPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 5, constraintInput);
		constraintInput = string.Format("{0}!$A$1:$A${1}", "Equipment", EquipmentPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 6, constraintInput);
		constraintInput = string.Format("{0}!$A$1:$A${1}", "tag", TagPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 7, constraintInput);
		constraintInput = string.Format("{0}!$A$1:$A${1}", "Page", PagePathDict.Count);
		AddSingleColumnDataConstraint(sheet, 8, constraintInput);
	}

	private static void CreateSheet(IEnumerable<AFDDRuleMapModels> rules, string lang)
	{
		ISheet sheet = _workbook.CreateSheet("AFDDRule");
		int sheetIndex = _workbook.GetSheetIndex("AFDDRule");
		_workbook.SetActiveSheet(sheetIndex);
		_workbook.SetSelectedTab(sheetIndex);
		CreateHeaderRow(sheet, AFDDRuleSheetHeadersList, lang);
		InnsertPublicContent(rules);
		AutoFitColumeWidth(sheet, AFDDRuleSheetHeadersList);
	}

	private static void AutoFitColumeWidth(ISheet sheet, ICollection<string> headerList)
	{
		for (int i = 5; i < headerList.Count; i++)
		{
			sheet.AutoSizeColumn(i);
		}
		for (int j = 0; j <= 4; j++)
		{
			sheet.SetColumnHidden(j, true);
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
			string cellValue = DataHandlerCommon._GetXMLNode("UIDesign.aspx.xml", headerList[i], lang);
			ICell obj = val.CreateCell(i);
			obj.SetCellValue(cellValue);
			obj.CellStyle = val2;
		}
		sheet.CreateFreezePane(0, 1);
	}

	private static void HiddenSheet(string sheetName)
	{
		int sheetIndex = _workbook.GetSheetIndex(sheetName);
		_workbook.SetSheetHidden(sheetIndex, (SheetState)1);
	}

	private static void InnsertPublicContent(IEnumerable<AFDDRuleMapModels> rules)
	{
		int num = 0;
		ISheet sheet = _workbook.GetSheet("AFDDRule");
		if (rules.Count() <= 0)
		{
			return;
		}
		foreach (AFDDRuleMapModels rule in rules)
		{
			num++;
			sheet.CreateRow(num);
			IRow row = sheet.GetRow(num);
			string cellValue = rule.equipName;
			if (rule.equipName.Substring(rule.equipName.Length - 2, 1) == ".")
			{
				cellValue = rule.equipName.Substring(0, rule.equipName.Length - 1);
			}
			row.CreateCell(0).SetCellValue((double)rule.id);
			row.CreateCell(1).SetCellValue((double)rule.hierid);
			row.CreateCell(2).SetCellValue((double)rule.eid);
			row.CreateCell(3).SetCellValue((double)rule.tid);
			row.CreateCell(4).SetCellValue((double)rule.pgid);
			row.CreateCell(5).SetCellValue(rule.hierName);
			row.CreateCell(6).SetCellValue(cellValue);
			row.CreateCell(7).SetCellValue(rule.tagName);
			row.CreateCell(8).SetCellValue(rule.pgName);
			row.CreateCell(9).SetCellValue((double)rule.pgH);
			row.CreateCell(10).SetCellValue((double)rule.pgW);
		}
	}
}
