using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DiaBespokeException;
using DiaServerSentEventsContainer;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using Lib.Domain.ViewModels.QbeModels;
using WebGrease.Css.Extensions;

namespace DiaService;

public class ImportCarbonService : IImportService
{
	private enum ExcelCarbonColumns
	{
		types,
		rowNumber,
		Area,
		Name,
		Unit,
		Reference,
		Remark,
		Class
	}

	private enum ExcelCarbonDetailColumns
	{
		rowNumber,
		Year,
		Month,
		Value
	}

	private static readonly object LockObject = new object();

	private const StringComparison ComparatorIgnore = StringComparison.OrdinalIgnoreCase;

	private readonly ExcelFetchService _excelService;

	private readonly Dictionary<string, string> _carbonMapDict;

	private readonly Dictionary<string, int> _carbonAreaMapDict;

	private readonly Dictionary<string, int> _unitMapDict;

	private readonly Dictionary<string, int> _classMapDict;

	private const string SeperatorUnderScore = "_";

	private static string langCode = "";

	private static string currUser = "";

	public ImportCarbonService(string filePath)
	{
		_excelService = new ExcelFetchService(filePath);
		_carbonMapDict = new Dictionary<string, string>();
		_carbonAreaMapDict = new Dictionary<string, int>();
		_unitMapDict = new Dictionary<string, int>();
		_classMapDict = new Dictionary<string, int>();
	}

	public void Import(string user, string lang)
	{
		langCode = ((lang == "") ? "en-us" : lang);
		lock (LockObject)
		{
			try
			{
				SseQueueContainer.EnqueueImportExport(user, "langInitImport");
				Dictionary<string, DataTable> sheetTables = GetSheetTables();
				SseQueueContainer.EnqueueImportExport(user, "langParseImportFile");
				Dictionary<string, Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>> mappingModels = GetMappingModels(sheetTables);
				SseQueueContainer.EnqueueImportExport(user, "langDoInsert");
				DoImportCales(mappingModels);
				SseQueueContainer.EnqueueImportExport(user, "langCompelete");
			}
			catch (InternalTagsDaoException ex)
			{
				SseQueueContainer.RemoveImportExport(user);
				SseQueueContainer.EnqueueImportExport(user, "langAbort");
				throw new CaleImportException("invalidVarNumber", ex.HelperParameterDict.Values.ToList(), langCode);
			}
			finally
			{
				_excelService.Close();
			}
		}
	}

	public Dictionary<string, DataTable> GetSheetTables()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		List<string> source = new List<string> { "Carbon", "CarbonDetail" };
		Dictionary<string, DataTable> tables = source.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: false));
		List<string> source2 = new List<string> { "CarbonArea", "unit", "Class" };
		DIAE_carbonSQLRepository.GetCollectinBy(new DIAE_carbonQbeModel());
		ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.Where((string s) => s != "Carbon").ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
		{
			tables.Add(x.Key, x.Value);
		});
		CacheTableDict(tables);
		return tables;
	}

	public DataTable ConvertSrcSheetToTable(string sheetName, bool isHiddenSheet)
	{
		try
		{
			return isHiddenSheet ? _excelService.GetTableBySheetNameWithoutColumnName(sheetName) : _excelService.GetTableBySheetName(sheetName);
		}
		catch (NullReferenceException inner)
		{
			List<string> paraList = new List<string> { sheetName };
			throw new CaleImportException("sheetNotFoundError", paraList, langCode, inner);
		}
	}

	private void CacheTableDict(Dictionary<string, DataTable> dtDict)
	{
		foreach (KeyValuePair<string, DataTable> item in dtDict)
		{
			if (string.Compare(item.Key, "CarbonArea", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item2 in item.Value.AsEnumerable())
				{
					if (!_carbonAreaMapDict.ContainsKey(item2[0].ToString()))
					{
						_carbonAreaMapDict.Add(item2[0].ToString(), Convert.ToInt32(item2[1].ToString()));
					}
				}
			}
			else if (string.Compare(item.Key, "unit", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item3 in item.Value.AsEnumerable())
				{
					if (!_unitMapDict.ContainsKey(item3[0].ToString()))
					{
						_unitMapDict.Add(item3[0].ToString(), Convert.ToInt32(item3[1].ToString()));
					}
				}
			}
			else
			{
				if (string.Compare(item.Key, "Class", StringComparison.OrdinalIgnoreCase) != 0)
				{
					continue;
				}
				foreach (DataRow item4 in item.Value.AsEnumerable())
				{
					if (!_classMapDict.ContainsKey(item4[0].ToString()))
					{
						_classMapDict.Add(item4[0].ToString(), Convert.ToInt32(item4[1].ToString()));
					}
				}
			}
		}
	}

	private static void DoImportCales(Dictionary<string, Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>> carbons)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		List<DIAE_carbonMultiModel> list = new List<DIAE_carbonMultiModel>();
		List<DIAE_carbonMultiModel> list2 = new List<DIAE_carbonMultiModel>();
		DIAE_carbonMultiModel val = new DIAE_carbonMultiModel();
		List<CarbonDeleteModel> list3 = new List<CarbonDeleteModel>();
		CarbonDeleteModel val2 = new CarbonDeleteModel();
		foreach (KeyValuePair<string, Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>> carbon in carbons)
		{
			if (carbon.Key == "Add")
			{
				foreach (KeyValuePair<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> item in carbon.Value)
				{
					val = new DIAE_carbonMultiModel();
					val.DIAE_CarbonMap = item.Key;
					val.DIAE_CarbonDetailMaps = item.Value;
					list.Add(val);
				}
			}
			else if (carbon.Key == "Update")
			{
				foreach (KeyValuePair<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> item2 in carbon.Value)
				{
					val = new DIAE_carbonMultiModel();
					val.DIAE_CarbonMap = item2.Key;
					val.DIAE_CarbonDetailMaps = item2.Value;
					list2.Add(val);
				}
			}
			else
			{
				if (!(carbon.Key == "Delete"))
				{
					continue;
				}
				foreach (KeyValuePair<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> item3 in carbon.Value)
				{
					foreach (int item4 in item3.Value.Select((DIAE_carbonDetailMapModel a) => a.Year).Distinct())
					{
						val2 = new CarbonDeleteModel();
						val2.Id = item3.Key.Id;
						val2.Year = item4;
						list3.Add(val2);
					}
				}
			}
		}
		if (list.Count() > 0)
		{
			DIAE_carbonSQLRepository.BatchCreate(list);
		}
		if (list2.Count() > 0)
		{
			DIAE_carbonSQLRepository.BatchUpdate(list2);
		}
		if (list3.Count() > 0)
		{
			DIAE_carbonSQLRepository.Delete(list3.AsEnumerable());
		}
	}

	public void BackupBeforeImport()
	{
	}

	private Dictionary<string, Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>> GetMappingModels(IDictionary<string, DataTable> sheetTables)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		DataTable obj = (sheetTables.ContainsKey("Carbon") ? sheetTables["Carbon"] : null);
		DataTable dataTable = (sheetTables.ContainsKey("CarbonDetail") ? sheetTables["CarbonDetail"] : null);
		new Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>();
		Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> dictionary = new Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>();
		Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> dictionary2 = new Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>();
		Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>> dictionary3 = new Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>();
		if (obj == null)
		{
			List<string> paraList = new List<string> { "Carbon" };
			throw new CaleImportException("sheetNotFoundError", paraList, langCode);
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DataRow row in obj.Rows)
		{
			List<DIAE_carbonDetailMapModel> list = new List<DIAE_carbonDetailMapModel>();
			DIAE_carbonMapModel val = new DIAE_carbonMapModel();
			int id = Convert.ToInt32(row[1]);
			string text = row[3].ToString();
			string text2 = row[2].ToString();
			string item = text + "_" + text2;
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
				val.Id = id;
				val.Name = text;
				val.Remark = row[6].ToString();
				val.Reference = row[5].ToString();
				string text3 = row[4].ToString();
				int unitId = 0;
				if (!string.IsNullOrEmpty(text3))
				{
					unitId = _GetUnitIdColumn(text3, text);
				}
				val.UnitId = unitId;
				string text4 = row[7].ToString();
				int num = 0;
				if (!string.IsNullOrEmpty(text4))
				{
					num = _GetClassIdColumn(text4, text);
				}
				val.Class = num;
				new DIAE_carbonQbeModel().Name = text;
				int areaId = 0;
				if (!string.IsNullOrEmpty(row[2].ToString()))
				{
					areaId = _GetAreaIdColumn(row[2].ToString(), text);
				}
				val.AreaId = areaId;
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (row2[0].ToString() == row[1].ToString())
					{
						DIAE_carbonDetailMapModel val2 = new DIAE_carbonDetailMapModel();
						val2.CarbonId = Convert.ToInt32(row2[0].ToString());
						val2.Year = Convert.ToInt32(row2[1].ToString());
						val2.Month = Convert.ToInt16(row2[2].ToString());
						val2.Value = Convert.ToDecimal(row2[3].ToString());
						list.Add(val2);
					}
				}
				switch (row[0].ToString())
				{
				case "Delete":
					dictionary3.Add(val, list);
					break;
				case "Update":
					dictionary2.Add(val, list);
					break;
				case "Add":
					dictionary.Add(val, list);
					break;
				}
				continue;
			}
			List<string> paraList2 = new List<string> { text, "Carbon" };
			throw new CaleImportException("duplicatedNameError", paraList2, langCode);
		}
		return new Dictionary<string, Dictionary<DIAE_carbonMapModel, List<DIAE_carbonDetailMapModel>>>
		{
			{ "Add", dictionary },
			{ "Update", dictionary2 },
			{ "Delete", dictionary3 }
		};
	}

	private int _GetUnitIdColumn(string unitName, string carbonName)
	{
		int value = 0;
		if (!_unitMapDict.TryGetValue(unitName, out value))
		{
			List<string> paraList = new List<string> { carbonName, "Carbon" };
			throw new CaleImportException("invalidUnitError", paraList, langCode);
		}
		return value;
	}

	private int _GetClassIdColumn(string className, string carbonName)
	{
		int value = 0;
		if (!_classMapDict.TryGetValue(className, out value))
		{
			List<string> paraList = new List<string> { carbonName, "Carbon" };
			throw new CaleImportException("invalidUnitError", paraList, langCode);
		}
		return value;
	}

	private int _GetAreaIdColumn(string areaName, string carbonName)
	{
		int value = 0;
		if (!_carbonAreaMapDict.TryGetValue(areaName, out value))
		{
			List<string> paraList = new List<string> { carbonName, "Carbon" };
			throw new CaleImportException("invalidAreaError", paraList, langCode);
		}
		return value;
	}
}
