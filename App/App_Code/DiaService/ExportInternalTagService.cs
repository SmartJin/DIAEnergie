using System;
using System.Collections.Generic;
using System.Linq;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using LinqToExcel.Extensions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExportInternalTagService
{
	private enum ExcelTagColumns
	{
		rowNumber,
		tagName,
		hireName,
		scripName,
		tagType,
		counter,
		regPostFix,
		regValueNullable,
		tagDecimal,
		tagUnit,
		tagDisplayName,
		tagRe,
		tagSearch,
		shiftName,
		shiftVarType,
		shiftHireName,
		shiftEquipName,
		shiftTagName,
		alarmEnable,
		highHighEnable,
		highHighValue,
		highHighComment,
		highEnable,
		highValue,
		highComment,
		lowEnable,
		lowValue,
		lowComment,
		lowLowEnable,
		lowLowValue,
		lowLowComment,
		percentage,
		highPercentageEnable,
		highPercentageValue,
		highPercentageComment,
		lowPercentageEnable,
		lowPercentageValue,
		lowPercentageComment,
		abbreviation
	}

	private static IWorkbook _workbook;

	private static readonly object LockObj = new object();

	public static readonly string[] InnerTagTypes = new string[3] { "script", "demand", "weather" };

	public static readonly string[] TriggerTypes = new string[5] { "counter", "hour", "day", "month", "year" };

	public static readonly IList<string> TagSheetHeadersList = new List<string>
	{
		"Index", "Tag Name", "Hierarchy ID", "Script Name", "Type", "Trigger Type(opt)", "Counter/Calculated Length(opt)", "Process Variables Ignore Null", "Decimal Point", "Unit",
		"Description", "Save", "Querable", "Shift", "Var Type(Shift)", "Device Hierarchy(Shift)", "Device Name(opt)(Shift)", "Tag Name(Shift)", "Alarm Enabled", "HHAlarm Enabled",
		"HHAlarm Value", "HHAlarm Remarks", "HighAlarm Enabled", "HighAlarm Value", "HighAlarm Remarks", "LowAlarm Enabled", "LowAlarm Value", "LowAlarm Remarks", "LLAlarm Enabled", "LLAlarm Value",
		"LLAlarm Remarks", "Percentage Base", "HPercentage Enabled", "HPercentage Value", "HPercentage Remarks", "LPercentage Enabled", "LPercentage Value", "LPercentage Remarks", "Abbreviation"
	};

	private static List<DIAE_TAGMapModel> _tagList = new List<DIAE_TAGMapModel>();

	private static Dictionary<string, string> _scriptNameDict = new Dictionary<string, string>();

	private static List<DIAE_script> _allScriptCanChoose = new List<DIAE_script>();

	private static readonly HashSet<string> UnitMap = new HashSet<string>();

	private static readonly HashSet<string> ShiftMap = new HashSet<string>();

	private static readonly Dictionary<int, DIAE_hierarchyMapModel> HierarchyDict = new Dictionary<int, DIAE_hierarchyMapModel>();

	private static readonly Dictionary<int, string> ShiftPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> HierarchyPathDict = new Dictionary<int, string>();

	private static readonly Dictionary<string, string> LocationDict = new Dictionary<string, string>();

	private static readonly Dictionary<string, Dictionary<int, int>> TagIndexDict = new Dictionary<string, Dictionary<int, int>>();

	public static IWorkbook GetExportWorkbook()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		lock (LockObj)
		{
			_workbook = (IWorkbook)new XSSFWorkbook();
			CreateHierarchyMapSheet();
			CreateShiftHiddenSheet();
			CreateTagSheet();
			HiddenSheet("hierarchyMap");
			CreateScriptHiddenSheet();
			CreateUnitHiddenSheet();
			CreateLocationHiddenSheet();
			CreateScriptVarSheet();
			CreateDemandTagSheet();
			CreateWeatherSheet();
			CreateTcvSheet();
			ValidateScriptVarSheet();
			ValidateTagSheet();
			ValidataDemandSheet();
			ValidateWeatherSheet();
			return _workbook;
		}
	}

	private static void CreateTcvSheet()
	{
		ISheet val = _workbook.CreateSheet("valueMsgMap");
		string[] headerList = new string[4] { "Tag Index", "Tag Name(opt)", "Value", "Message" };
		CreateHeaderRow(val, headerList);
		int num = 1;
		foreach (DIAE_TAGMapModel tag in _tagList)
		{
			foreach (DIAE_tcvMapModel collection in DIAE_tcvSQLRepository.GetCollections(tag.Tag_id))
			{
				IRow obj = val.CreateRow(num++);
				obj.CreateCell(0).SetCellValue((double)TagIndexDict[tag.Tag_Name][tag.Tag_HierId]);
				obj.CreateCell(1).SetCellValue(tag.Tag_Name);
				obj.CreateCell(2).SetCellValue(((DIAE_tcv)collection).val);
				obj.CreateCell(3).SetCellValue(((DIAE_tcv)collection).msg);
			}
		}
		AutoFitColumeWidth(val, headerList);
	}

	private static void CreateWeatherSheet()
	{
		ISheet val = _workbook.CreateSheet("weather");
		string[] headerList = new string[3] { "Tag Index", "Tag Name(opt)", "City" };
		CreateHeaderRow(val, headerList);
		int num = 1;
		foreach (DIAE_TAGMapModel tag in _tagList)
		{
			if (string.Compare(tag.Tag_Tp, InnerTagTypes[2], StringComparison.OrdinalIgnoreCase) == 0)
			{
				IRow val2 = val.CreateRow(num++);
				val2.CreateCell(0).SetCellValue((double)TagIndexDict[tag.Tag_Name][tag.Tag_HierId]);
				val2.CreateCell(1).SetCellValue(tag.Tag_Name);
				DIAE_wlMapModel val3 = DIAE_wlSQLRepository.GetObject(tag.Tag_Reg.Split(';')[0], "en-us");
				if (val3 == null)
				{
					throw new NullReferenceException("Location Not Found");
				}
				DIAE_cty_langMapModel val4 = DIAE_cty_langSQLRepository.GetObject(val3.cty, "en-us");
				val2.CreateCell(2).SetCellValue($"{val4.name}/{val3.name}");
			}
		}
		AutoFitColumeWidth(val, headerList);
	}

	private static void CreateDemandTagSheet()
	{
		ISheet val = _workbook.CreateSheet("demand");
		string[] headerList = new string[6] { "Tag Index", "Tag Name(opt)", "Source Type", "Src Device/Tag Hierarchy", "Src Device Name(opt)", "Src Tag Name" };
		CreateHeaderRow(val, headerList);
		int num = 1;
		foreach (DIAE_TAGMapModel tag in _tagList)
		{
			if (string.Compare(tag.Tag_Tp, InnerTagTypes[1], StringComparison.OrdinalIgnoreCase) == 0)
			{
				IRow val2 = val.CreateRow(num++);
				DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(Convert.ToInt32(tag.Tag_Reg.Split(';')[0]), tag.Tag_Kid);
				string typeDisp = new TagSrcType(2).TypeDisp;
				string cellValue = ((val3.Tag_HierId == 0) ? string.Empty : HierarchyPathDict[val3.Tag_HierId]);
				string cellValue2 = "";
				if (!InnerTagTypes.Contains(val3.Tag_Tp, StringComparer.OrdinalIgnoreCase))
				{
					typeDisp = new TagSrcType(0).TypeDisp;
					DIAE_eq equipmentObject = DIAE_eqSQLRepository.GetEquipmentObject(val3.Tag_Eqid);
					DIAE_pgMapModel val4 = DIAE_pgSQLRepository.GetObject(Convert.ToInt32(equipmentObject.pgid), equipmentObject.kid);
					cellValue = ((val4 == null) ? "" : HierarchyPathDict[val4.hier]);
					cellValue2 = equipmentObject.eqnm;
				}
				val2.CreateCell(0).SetCellValue((double)TagIndexDict[tag.Tag_Name][tag.Tag_HierId]);
				val2.CreateCell(1).SetCellValue(tag.Tag_Name);
				val2.CreateCell(2).SetCellValue(typeDisp);
				val2.CreateCell(3).SetCellValue(cellValue);
				val2.CreateCell(4).SetCellValue(cellValue2);
				val2.CreateCell(5).SetCellValue(val3.Tag_Name);
			}
		}
		AutoFitColumeWidth(val, headerList);
	}

	private static void CreateScriptVarSheet()
	{
		ISheet val = _workbook.CreateSheet("script");
		List<string> headerList = new List<string>
		{
			"Tag Index", "Tag Name(opt)", "Script Name", "Var Name", "Var Type", "Device Hierarchy", "Device Name(opt)", "Tag Name/Value", "Scan Type", "Accumulated/Average",
			"Scan Interval"
		};
		CreateHeaderRow(val, headerList);
		int num = 1;
		foreach (DIAE_TAGMapModel tag in _tagList)
		{
			if (string.Compare(tag.Tag_Tp, "script", StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			string text = tag.Tag_Reg.Split(';')[0];
			List<DIAE_paralistmapMapModel> list = DIAE_scriptSQLRepository.GetObject(text, tag.Tag_id);
			if (list.Count <= 0)
			{
				continue;
			}
			IRow val2 = val.CreateRow(num);
			int num2 = 0;
			foreach (DIAE_paralistmapMapModel item in list)
			{
				if (!TagIndexDict.ContainsKey(tag.Tag_Name) || !TagIndexDict[tag.Tag_Name].ContainsKey(tag.Tag_HierId))
				{
					continue;
				}
				if (num2 != 0)
				{
					val2 = val.CreateRow(num);
				}
				val2.CreateCell(0).SetCellValue((double)TagIndexDict[tag.Tag_Name][tag.Tag_HierId]);
				val2.CreateCell(1).SetCellValue(tag.Tag_Name);
				val2.CreateCell(2).SetCellValue(_scriptNameDict[text]);
				val2.CreateCell(3).SetCellValue(item.name);
				string typeDisp = new TagSrcType(((DIAE_paralistmap)item).type).TypeDisp;
				if (2 == ((DIAE_paralistmap)item).type && tag.Tag_Name.Equals(item.tagnm))
				{
					typeDisp = new TagSrcType(4).TypeDisp;
				}
				val2.CreateCell(4).SetCellValue(typeDisp);
				string text2 = item.tagnm;
				string cellValue = "";
				if (string.Compare(typeDisp, new TagSrcType(0).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
				{
					DIAE_TAGMapModel objectForDeviceTagWithHier = DIAE_tagSQLRepository.GetObjectForDeviceTagWithHier(((DIAE_paralistmap)item).tid, item.kid);
					_ = objectForDeviceTagWithHier.Tag_HierId;
					cellValue = ((!HierarchyPathDict.ContainsKey(objectForDeviceTagWithHier.Tag_HierId)) ? string.Empty : HierarchyPathDict[objectForDeviceTagWithHier.Tag_HierId]);
				}
				else if (string.Compare(typeDisp, new TagSrcType(1).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
				{
					text2 = ((DIAE_paralistmap)item).tid.ToString();
				}
				else if (string.Compare(typeDisp, new TagSrcType(2).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
				{
					DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetObject(((DIAE_paralistmap)item).tid, item.kid);
					cellValue = HierarchyPathDict[val3.Tag_HierId];
				}
				else if (string.Compare(typeDisp, new TagSrcType(10).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
				{
					DIAE_biMapModel val4 = DIAE_biSQLRepository.GetObject(((DIAE_paralistmap)item).tid);
					if (val4 != null)
					{
						cellValue = HierarchyPathDict[val4.hier_id];
					}
				}
				else if (string.Compare(typeDisp, new TagSrcType(20).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
				{
					string text3 = text2.Split('_')[1];
					int key = Convert.ToInt32(text3.Split('-')[0]);
					cellValue = HierarchyPathDict[key];
					DIAE_energytypeMapModel val5 = DIAE_energytypeSQLRepository.GetObject((short)Convert.ToInt32(text3.Split('-')[1]), item.kid);
					List<string> list2 = new List<string>();
					while (val5.parent >= 0)
					{
						list2.Add(val5.name);
						if (val5.parent == 0)
						{
							break;
						}
						val5 = DIAE_energytypeSQLRepository.GetObject(val5.parent, item.kid);
					}
					list2.Reverse();
					text2 = string.Join("/", list2);
				}
				val2.CreateCell(5).SetCellValue(cellValue);
				val2.CreateCell(6).SetCellValue(item.eqname);
				val2.CreateCell(7).SetCellValue(text2);
				ScanType scanType = new ScanType(((DIAE_paralistmap)item).scantype);
				val2.CreateCell(8).SetCellValue(scanType.TypeDisp);
				val2.CreateCell(9).SetCellValue((double)Convert.ToInt32(scanType.IsAcc));
				val2.CreateCell(10).SetCellValue((double)((DIAE_paralistmap)item).interval);
				num2++;
				num++;
			}
		}
		AutoFitColumeWidth(val, headerList);
	}

	private static void CreateTagSheet()
	{
		ISheet sheet = _workbook.CreateSheet("tag");
		int sheetIndex = _workbook.GetSheetIndex("tag");
		_workbook.SetActiveSheet(sheetIndex);
		_workbook.SetSelectedTab(sheetIndex);
		CreateHeaderRow(sheet, TagSheetHeadersList);
		InnsertTagContent();
		AutoFitColumeWidth(sheet, TagSheetHeadersList);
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
	}

	private static void AutoFitColumeWidth(ISheet sheet, ICollection<string> headerList)
	{
		for (int i = 0; i < headerList.Count; i++)
		{
			sheet.AutoSizeColumn(i);
		}
	}

	private static string ConvertTriggerTypeCodeToString(string triggerType)
	{
		return triggerType switch
		{
			"y" => TriggerTypes[4], 
			"m" => TriggerTypes[3], 
			"d" => TriggerTypes[2], 
			"h" => TriggerTypes[1], 
			_ => TriggerTypes[1], 
		};
	}

	private static void InnsertTagContent()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		IEnumerable<string> values = InnerTagTypes.Select((string x) => $"{x}");
		_tagList = DIAE_tagSQLRepository.GetItlTagCollectionBy(new DIAE_TAGQbeModel
		{
			Tag_Tp = string.Join(",", values)
		}).ToList();
		ISheet sheet = _workbook.GetSheet("tag");
		_scriptNameDict = new Dictionary<string, string>();
		int num = 0;
		for (int num2 = 0; num2 < _tagList.Count; num2++)
		{
			DIAE_TAGMapModel val = _tagList[num2];
			if (!HierarchyPathDict.ContainsKey(val.Tag_HierId))
			{
				continue;
			}
			num++;
			sheet.CreateRow(num);
			IRow row = sheet.GetRow(num);
			row.CreateCell(0).SetCellValue((double)num);
			row.CreateCell(1).SetCellValue(val.Tag_Name);
			HierarchyPathDict.TryGetValue(val.Tag_HierId, out var value);
			row.CreateCell(2).SetCellValue(value);
			if (!TagIndexDict.ContainsKey(val.Tag_Name))
			{
				TagIndexDict.Add(val.Tag_Name, new Dictionary<int, int>());
			}
			if (!TagIndexDict[val.Tag_Name].ContainsKey(val.Tag_HierId))
			{
				TagIndexDict[val.Tag_Name].Add(val.Tag_HierId, num);
			}
			else
			{
				TagIndexDict[val.Tag_Name][val.Tag_HierId] = num;
			}
			row.CreateCell(4).SetCellValue(val.Tag_Tp.ToLower());
			string[] array = val.Tag_Reg.Split(';');
			string text = array[0];
			string text2 = ((array.Length >= 2) ? array[1] : "0");
			string cellValue = "0";
			if (array.Length >= 3)
			{
				cellValue = array[2];
			}
			if (CommonExtensions.IsNumber(text2))
			{
				row.CreateCell(5).SetCellValue("counter");
				row.CreateCell(6).SetCellValue(text2);
			}
			else
			{
				row.CreateCell(5).SetCellValue(ConvertTriggerTypeCodeToString(text2));
			}
			row.CreateCell(7).SetCellValue(cellValue);
			if (string.Compare(val.Tag_Tp, InnerTagTypes[0], StringComparison.OrdinalIgnoreCase) == 0 && val.Tag_It != "3")
			{
				string text3 = text;
				if (!_scriptNameDict.TryGetValue(text3, out var value2))
				{
					value2 = DIAE_scriptSQLRepository.GetScriptName(text3);
					_scriptNameDict.Add(text3, value2);
				}
				row.CreateCell(3).SetCellValue(value2);
			}
			row.CreateCell(8).SetCellValue((double)val.Tag_Sc);
			row.CreateCell(9).SetCellValue(val.Tag_Unit);
			row.CreateCell(10).SetCellValue(val.Tag_Desc);
			row.CreateCell(11).SetCellValue(val.Tag_Re);
			row.CreateCell(12).SetCellValue(val.Tag_Search);
			string value3 = "";
			if (val.Tag_It == "3")
			{
				ShiftPathDict.TryGetValue(val.Tag_Table, out value3);
			}
			row.CreateCell(13).SetCellValue(value3);
			if (val.Tag_It == "3")
			{
				int result = 0;
				if (int.TryParse(val.Tag_Reg.Split(';')[0], out result))
				{
					DIAE_TAGMapModel val2 = DIAE_tagSQLRepository.GetObject(result, val.Tag_Kid);
					if (val2 != null)
					{
						bool num3 = InnerTagTypes.Contains(val2.Tag_Tp.ToLower());
						string cellValue2 = (num3 ? new ShiftTagSrcType(2).TypeDisp : new ShiftTagSrcType(0).TypeDisp);
						row.CreateCell(14).SetCellValue(cellValue2);
						string value4;
						if (!num3)
						{
							DIAE_TAGMapModel objectForDeviceTagWithHier = DIAE_tagSQLRepository.GetObjectForDeviceTagWithHier(result, val.Tag_Kid);
							HierarchyPathDict.TryGetValue(objectForDeviceTagWithHier.Tag_HierId, out value4);
							row.CreateCell(15).SetCellValue(value4);
							if (objectForDeviceTagWithHier.Tag_Eqid != 0)
							{
								DIAE_EQMapModel val3 = DIAE_eqSQLRepository.GetObject(objectForDeviceTagWithHier.Tag_Eqid);
								row.CreateCell(16).SetCellValue(val3.Eq_Name);
							}
							row.CreateCell(17).SetCellValue(objectForDeviceTagWithHier.Tag_Name);
						}
						else
						{
							HierarchyPathDict.TryGetValue(val2.Tag_HierId, out value4);
							row.CreateCell(15).SetCellValue(value4);
							row.CreateCell(17).SetCellValue(val2.Tag_Name);
						}
					}
				}
			}
			row.CreateCell(38).SetCellValue(val.Tag_Abbreviation);
			row.CreateCell(18).SetCellValue(val.Tag_Ae);
			if (Convert.ToBoolean(Convert.ToInt32((val.Tag_Ae == "") ? "0" : val.Tag_Ae)))
			{
				InsertAlarmRelatedInfoRow(row, val);
			}
		}
	}

	private static void InsertAlarmRelatedInfoRow(IRow row, DIAE_TAGMapModel tag)
	{
		DIAE_alm val = DIAE_almSQLRepository.GetObject(tag.Tag_id, tag.Tag_Kid);
		if (val != null)
		{
			row.CreateCell(19).SetCellValue(val.hhe);
			row.CreateCell(20).SetCellValue((val.hhe == "1") ? val.hhv.ToString() : "");
			row.CreateCell(21).SetCellValue(val.hhc);
			row.CreateCell(22).SetCellValue(val.he);
			row.CreateCell(23).SetCellValue((val.he == "1") ? val.hv.ToString() : "");
			row.CreateCell(24).SetCellValue(val.hc);
			row.CreateCell(25).SetCellValue(val.le);
			row.CreateCell(26).SetCellValue((val.le == "1") ? val.lv.ToString() : "");
			row.CreateCell(27).SetCellValue(val.lc);
			row.CreateCell(28).SetCellValue(val.lle);
			row.CreateCell(29).SetCellValue((val.lle == "1") ? val.llv.ToString() : "");
			row.CreateCell(30).SetCellValue(val.llc);
			row.CreateCell(31).SetCellValue(val.pi.HasValue ? val.pi.ToString() : "");
			row.CreateCell(32).SetCellValue(val.hpe);
			row.CreateCell(33).SetCellValue((val.hpe == "1") ? val.hpv.ToString() : "");
			row.CreateCell(34).SetCellValue(val.hpc);
			row.CreateCell(35).SetCellValue(val.lpe);
			row.CreateCell(36).SetCellValue((val.lpe == "1") ? val.lpv.ToString() : "");
			row.CreateCell(37).SetCellValue(val.lpc);
		}
		else
		{
			row.CreateCell(19).SetCellValue(0.0);
			row.CreateCell(20).SetCellValue(0.0);
			row.CreateCell(21).SetCellValue("");
			row.CreateCell(22).SetCellValue(0.0);
			row.CreateCell(23).SetCellValue(0.0);
			row.CreateCell(24).SetCellValue("");
			row.CreateCell(25).SetCellValue(0.0);
			row.CreateCell(26).SetCellValue(0.0);
			row.CreateCell(27).SetCellValue("");
			row.CreateCell(28).SetCellValue(0.0);
			row.CreateCell(29).SetCellValue(0.0);
			row.CreateCell(30).SetCellValue("");
			row.CreateCell(31).SetCellValue(0.0);
			row.CreateCell(32).SetCellValue(0.0);
			row.CreateCell(33).SetCellValue(0.0);
			row.CreateCell(34).SetCellValue("");
			row.CreateCell(35).SetCellValue(0.0);
			row.CreateCell(36).SetCellValue(0.0);
			row.CreateCell(37).SetCellValue("");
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

	private static void CreateHeaderRow(ISheet sheet, IList<string> headerList)
	{
		IRow val = sheet.CreateRow(0);
		ICellStyle val2 = _workbook.CreateCellStyle();
		val2.FillForegroundColor = IndexedColors.Aqua.Index;
		val2.FillPattern = (FillPattern)1;
		for (int i = 0; i < headerList.Count; i++)
		{
			ICell obj = val.CreateCell(i);
			obj.SetCellValue(headerList[i]);
			obj.CellStyle = val2;
		}
		sheet.CreateFreezePane(0, 1);
	}

	private static void ValidateTagSheet()
	{
		ISheet sheet = _workbook.GetSheet("tag");
		ValidateUsableScriptName(sheet, 3);
		AddSingleColumnDataConstraint(sheet, 4, InnerTagTypes);
		AddSingleColumnDataConstraint(sheet, 5, TriggerTypes);
		string[] constraintInput = (from x in Enumerable.Range(0, 6)
			select x.ToString()).ToArray();
		AddSingleColumnDataConstraint(sheet, 8, constraintInput);
		string constraintInput2 = string.Format("{0}!$A$1:$A${1}", "unit", UnitMap.Count);
		AddSingleColumnDataConstraint(sheet, 9, constraintInput2);
		ValidateZeroOneColumn(sheet, 7);
		ValidateZeroOneColumn(sheet, 11);
		ValidateZeroOneColumn(sheet, 12);
		constraintInput2 = string.Format("{0}!$A$1:$A${1}", "shift", ShiftMap.Count);
		AddSingleColumnDataConstraint(sheet, 13, constraintInput2);
		string[] constraintInput3 = CommonExtensions.ToArray((ICollection<string>)new ShiftTagSrcType().GetTagSrcDict().Values);
		AddSingleColumnDataConstraint(sheet, 14, constraintInput3);
		constraintInput2 = string.Format("{0}!$A$1:$A${1}", "hierarchyMap", HierarchyPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 15, constraintInput2);
		ValidateZeroOneColumn(sheet, 18);
		ValidateZeroOneColumn(sheet, 19);
		ValidateZeroOneColumn(sheet, 22);
		ValidateZeroOneColumn(sheet, 25);
		ValidateZeroOneColumn(sheet, 28);
		ValidateZeroOneColumn(sheet, 32);
		ValidateZeroOneColumn(sheet, 35);
		constraintInput2 = string.Format("{0}!$A$1:$A${1}", "hierarchyMap", HierarchyPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 2, constraintInput2);
	}

	private static void ValidateZeroOneColumn(ISheet sheet, int columnNum)
	{
		string[] constraintInput = new string[2] { "0", "1" };
		AddSingleColumnDataConstraint(sheet, columnNum, constraintInput);
	}

	private static void ValidateScriptVarSheet()
	{
		ISheet sheet = _workbook.GetSheet("script");
		ValidateUsableScriptName(sheet, 2);
		string[] constraintInput = CommonExtensions.ToArray((ICollection<string>)new TagSrcType().GetTagSrcDict().Values);
		AddSingleColumnDataConstraint(sheet, 4, constraintInput);
		string[] constraintInput2 = CommonExtensions.ToArray((ICollection<string>)new ScanType().GetScanTypeDict().Values);
		AddSingleColumnDataConstraint(sheet, 8, constraintInput2);
		ValidateZeroOneColumn(sheet, 9);
		string[] constraintInput3 = (from x in Enumerable.Range(0, 60)
			select x.ToString()).ToArray();
		AddSingleColumnDataConstraint(sheet, 10, constraintInput3);
		string constraintInput4 = string.Format("{0}!$A$1:$A${1}", "hierarchyMap", HierarchyPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 5, constraintInput4);
	}

	private static void ValidateUsableScriptName(ISheet sheet, int columnNum)
	{
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "scriptMap", _allScriptCanChoose.Count);
		AddSingleColumnDataConstraint(sheet, columnNum, constraintInput);
	}

	private static void ValidataDemandSheet()
	{
		ISheet sheet = _workbook.GetSheet("demand");
		string typeDisp = new TagSrcType(0).TypeDisp;
		string typeDisp2 = new TagSrcType(2).TypeDisp;
		string[] constraintInput = new string[2] { typeDisp, typeDisp2 };
		AddSingleColumnDataConstraint(sheet, 2, constraintInput);
		string constraintInput2 = string.Format("{0}!$A$1:$A${1}", "hierarchyMap", HierarchyPathDict.Count);
		AddSingleColumnDataConstraint(sheet, 3, constraintInput2);
	}

	private static void ValidateWeatherSheet()
	{
		ISheet sheet = _workbook.GetSheet("weather");
		string constraintInput = string.Format("{0}!$A$1:$A${1}", "location", LocationDict.Count);
		AddSingleColumnDataConstraint(sheet, 2, constraintInput);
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

	private static void CreateLocationHiddenSheet()
	{
		ISheet val = _workbook.CreateSheet("location");
		List<CountryCityMapModel> countryCityMapping = DIAE_wlSQLRepository.GetCountryCityMapping("en-us");
		for (int i = 0; i < countryCityMapping.Count; i++)
		{
			IRow obj = val.CreateRow(i);
			CountryCityMapModel val2 = countryCityMapping[i];
			string text = $"{val2.CountryName}/{val2.CityName}";
			obj.CreateCell(0).SetCellValue(text);
			obj.CreateCell(1).SetCellValue(val2.CityCode);
			if (!LocationDict.ContainsKey(val2.CityCode))
			{
				LocationDict.Add(val2.CityCode, text);
			}
		}
		HiddenSheet("location");
	}

	private static void CreateScriptHiddenSheet()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		_allScriptCanChoose = DIAE_scriptSQLRepository.GetCollectionBy(new DIAE_scriptQbeModel()).ToList();
		ISheet val = _workbook.CreateSheet("scriptMap");
		for (int i = 0; i < _allScriptCanChoose.Count; i++)
		{
			IRow obj = val.CreateRow(i);
			obj.CreateCell(0).SetCellValue(_allScriptCanChoose[i].name);
			obj.CreateCell(1).SetCellValue((double)_allScriptCanChoose[i].scid);
		}
		HiddenSheet("scriptMap");
	}

	private static void CreateShiftHiddenSheet()
	{
		List<DIAE_shiftMapModel> list = DIAE_shiftSQLRepository.GetCollection().ToList();
		ISheet val = _workbook.CreateSheet("shift");
		ShiftMap.Add("0");
		ShiftPathDict.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			IRow obj = val.CreateRow(i);
			obj.CreateCell(0).SetCellValue(list[i].name);
			obj.CreateCell(1).SetCellValue((double)list[i].sid);
			ShiftMap.Add(list[i].name);
			ShiftPathDict.Add(list[i].sid, list[i].name);
		}
		HiddenSheet("shift");
	}

	private static void CreateUnitHiddenSheet()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		int pTotal;
		List<DIAE_unMapModel> list = DIAE_unSQLRepository.GetCollectionby(new DIAE_unQbeModel
		{
			lang = "en-us",
			OrderBy = "unm"
		}, out pTotal).ToList();
		ISheet val = _workbook.CreateSheet("unit");
		for (int i = 0; i < list.Count; i++)
		{
			IRow obj = val.CreateRow(i);
			obj.CreateCell(0).SetCellValue(list[i].unm);
			obj.CreateCell(1).SetCellValue((double)list[i].unid);
			UnitMap.Add(list[i].unm);
		}
		HiddenSheet("unit");
	}

	private static void HiddenSheet(string sheetName)
	{
		int sheetIndex = _workbook.GetSheetIndex(sheetName);
		_workbook.SetSheetHidden(sheetIndex, (SheetState)1);
	}
}
