using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DiaBespokeException;
using DiaServerSentEventsContainer;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using WebGrease.Css.Extensions;

namespace DiaService;

public class ImportAFDDRulesService
{
	private static readonly object LockObject = new object();

	private const StringComparison ComparatorIgnore = StringComparison.OrdinalIgnoreCase;

	private readonly ExcelFetchService _excelService;

	private readonly Dictionary<string, string> _hierarchyMapDict;

	private readonly Dictionary<string, string> _equipmentMapDict;

	private readonly Dictionary<string, string> _tagMapDict;

	private readonly Dictionary<string, string> _pageMapDict;

	private const string SeperatorUnderScore = "_";

	private static string langCode = "";

	private static string currUser = "";

	public ImportAFDDRulesService(string filePath)
	{
		_excelService = new ExcelFetchService(filePath);
		_hierarchyMapDict = new Dictionary<string, string>();
		_equipmentMapDict = new Dictionary<string, string>();
		_tagMapDict = new Dictionary<string, string>();
		_pageMapDict = new Dictionary<string, string>();
	}

	public IEnumerable<AFDDRuleMapModels> Import(string user)
	{
		IEnumerable<AFDDRuleMapModels> enumerable = null;
		lock (LockObject)
		{
			try
			{
				SseQueueContainer.EnqueueImportExport(user, "langInitImport");
				Dictionary<string, DataTable> sheetTables = GetSheetTables();
				SseQueueContainer.EnqueueImportExport(user, "langParseImportFile");
				enumerable = GetMappingModels(sheetTables);
				SseQueueContainer.EnqueueImportExport(user, "langCompelete");
				return enumerable;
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
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		List<string> source = new List<string> { "AFDDRule" };
		Dictionary<string, DataTable> tables = source.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: false));
		List<string> source2 = new List<string> { "hierarchyMap", "Equipment", "tag", "Page" };
		int pTotal = 0;
		DIAE_hierarchySQLRepository.GetCollectionby(new DIAE_hierarchyQbeModel(), out pTotal);
		if (pTotal != 0)
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
			{
				tables.Add(x.Key, x.Value);
			});
		}
		else
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.Where((string s) => s != "hierarchyMap").ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
			{
				tables.Add(x.Key, x.Value);
			});
		}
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
			if (string.Compare(item.Key, "hierarchyMap", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item2 in item.Value.AsEnumerable())
				{
					if (!_hierarchyMapDict.ContainsKey(item2[0].ToString()))
					{
						_hierarchyMapDict.Add(item2[0].ToString(), item2[1].ToString());
					}
				}
			}
			else if (string.Compare(item.Key, "Equipment", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item3 in item.Value.AsEnumerable())
				{
					if (!_equipmentMapDict.ContainsKey(item3[0].ToString()))
					{
						_equipmentMapDict.Add(item3[0].ToString(), item3[1].ToString());
					}
				}
			}
			else if (string.Compare(item.Key, "tag", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item4 in item.Value.AsEnumerable())
				{
					if (!_tagMapDict.ContainsKey(item4[0].ToString()))
					{
						_tagMapDict.Add(item4[0].ToString(), item4[1].ToString());
					}
				}
			}
			else
			{
				if (string.Compare(item.Key, "Page", StringComparison.OrdinalIgnoreCase) != 0)
				{
					continue;
				}
				foreach (DataRow item5 in item.Value.AsEnumerable())
				{
					if (!_pageMapDict.ContainsKey(item5[0].ToString()))
					{
						_pageMapDict.Add(item5[0].ToString(), item5[1].ToString());
					}
				}
			}
		}
	}

	private static void DoImportCales(IEnumerable<DIAE_hdMapModel> caleModels)
	{
		DIAE_hdSQLRepository.BatchCreate(caleModels);
	}

	public void BackupBeforeImport()
	{
	}

	private short _GetHierarchyIdColumn(string hierName, string SheetName)
	{
		hierName = hierName.Replace('\\', '/');
		if (hierName.Length > 1 && hierName.Substring(hierName.Length - 1, 1) == "/")
		{
			hierName = hierName.Substring(0, hierName.Length - 1);
		}
		if (!_hierarchyMapDict.TryGetValue(hierName, out var value))
		{
			List<string> paraList = new List<string> { hierName, SheetName };
			throw new CaleImportException("invalidHierarchyError", paraList, langCode);
		}
		return Convert.ToInt16(value);
	}

	private int _GetEquipmentIdColumn(string equipName, string SheetName)
	{
		if (!_equipmentMapDict.TryGetValue(equipName, out var value))
		{
			List<string> paraList = new List<string> { equipName, SheetName };
			throw new CaleImportException("invalidEquipmentError", paraList, langCode);
		}
		return Convert.ToInt32(value);
	}

	private int _GetPageIdColumn(string pageName, string SheetName)
	{
		pageName = pageName.Replace('(', ':').Replace(')', ' ');
		string[] array = pageName.Split(':');
		_pageMapDict.TryGetValue(array[0], out var value);
		return Convert.ToInt32(value);
	}

	private int _GetTagIdColumn(string tagName, string SheetName)
	{
		if (!_tagMapDict.TryGetValue(tagName, out var value))
		{
			List<string> paraList = new List<string> { tagName, SheetName };
			throw new CaleImportException("invalidTagError", paraList, langCode);
		}
		return Convert.ToInt32(value);
	}

	private IEnumerable<AFDDRuleMapModels> GetMappingModels(IDictionary<string, DataTable> sheetTables)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		DataTable obj = (sheetTables.ContainsKey("AFDDRule") ? sheetTables["AFDDRule"] : null);
		List<AFDDRuleMapModels> list = new List<AFDDRuleMapModels>();
		if (obj == null)
		{
			List<string> paraList = new List<string> { "AFDDRule" };
			throw new CaleImportException("sheetNotFoundError", paraList, langCode);
		}
		short num = 1;
		foreach (DataRow row in obj.Rows)
		{
			AFDDRuleMapModels val = new AFDDRuleMapModels();
			string text = row[5].ToString();
			string text2 = row[6].ToString();
			string text3 = row[7].ToString();
			string text4 = row[8].ToString();
			if (!(text == ""))
			{
				short num2 = 0;
				if (string.IsNullOrEmpty(text))
				{
					List<string> paraList2 = new List<string> { "AFDDRule" };
					throw new CaleImportException("HierarchyNullError", paraList2, langCode);
				}
				num2 = _GetHierarchyIdColumn(text, "hierarchyMap");
				int num3 = 0;
				if (string.IsNullOrEmpty(text2))
				{
					List<string> paraList3 = new List<string> { "AFDDRule" };
					throw new CaleImportException("EquipmentNullError", paraList3, langCode);
				}
				num3 = _GetEquipmentIdColumn(text2, "Equipment");
				int num4 = 0;
				if (string.IsNullOrEmpty(text3))
				{
					List<string> paraList4 = new List<string> { "AFDDRule" };
					throw new CaleImportException("TagNullError", paraList4, langCode);
				}
				num4 = _GetTagIdColumn(text3, "tag");
				int pgid = 0;
				if (!string.IsNullOrEmpty(text4))
				{
					pgid = _GetPageIdColumn(text4, "Page");
				}
				val.id = num;
				val.hierid = num2;
				val.eid = num3;
				val.tid = num4;
				val.pgid = pgid;
				val.hierName = text;
				val.equipName = text2;
				val.tagName = text3;
				val.pgName = text4;
				int result = 0;
				int result2 = 0;
				int.TryParse(row[9].ToString(), out result);
				int.TryParse(row[10].ToString(), out result2);
				val.pgH = result;
				val.pgW = result2;
				list.Add(val);
				num++;
			}
		}
		return list.AsEnumerable();
	}
}
