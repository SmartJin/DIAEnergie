using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DiaBespokeException;
using DiaConst;
using DiaServerSentEventsContainer;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using WebGrease.Css.Extensions;

namespace DiaService;

public class ImportCalendarService : IImportService
{
	private static readonly object LockObject = new object();

	private const StringComparison ComparatorIgnore = StringComparison.OrdinalIgnoreCase;

	private readonly ExcelFetchService _excelService;

	private readonly Dictionary<string, string> _calendarMapDict;

	private const string SeperatorUnderScore = "_";

	private static string langCode = "";

	private static string currUser = "";

	public ImportCalendarService(string filePath)
	{
		_excelService = new ExcelFetchService(filePath);
		_calendarMapDict = new Dictionary<string, string>();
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
				IEnumerable<DIAE_hdMapModel> mappingModels = GetMappingModels(sheetTables);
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
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		List<string> source = new List<string> { "public", "weekoff" };
		Dictionary<string, DataTable> tables = source.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: false));
		List<string> source2 = new List<string> { "calendar" };
		int pTotal = 0;
		DIAE_hd_cldSQLRepository.GetCollectionby(new DIAE_hd_cldQbeModel(), out pTotal);
		if (pTotal != 0)
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
			{
				tables.Add(x.Key, x.Value);
			});
		}
		else
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.Where((string s) => s != "calendar").ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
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
			if (string.Compare(item.Key, "calendar", StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			foreach (DataRow item2 in item.Value.AsEnumerable())
			{
				if (!_calendarMapDict.ContainsKey(item2[0].ToString()))
				{
					_calendarMapDict.Add(item2[0].ToString(), item2[1].ToString());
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

	private short _GetCalendarIdColumn(string CaleName, string SheetName)
	{
		if (!_calendarMapDict.TryGetValue(CaleName, out var value))
		{
			List<string> paraList = new List<string> { CaleName, SheetName };
			throw new CaleImportException("invalidCalendarError", paraList, langCode);
		}
		return Convert.ToInt16(value);
	}

	private IEnumerable<DIAE_hdMapModel> GetMappingModels(IDictionary<string, DataTable> sheetTables)
	{
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Expected O, but got Unknown
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Expected O, but got Unknown
		string text = "ND;";
		DataTable dataTable = (sheetTables.ContainsKey("public") ? sheetTables["public"] : null);
		List<DIAE_hdMapModel> list = new List<DIAE_hdMapModel>();
		if (dataTable == null)
		{
			List<string> paraList = new List<string> { "public" };
			throw new CaleImportException("sheetNotFoundError", paraList, langCode);
		}
		DataTable dataTable2 = null;
		if (!_excelService.isHiddenSheet("weekoff"))
		{
			dataTable2 = (sheetTables.ContainsKey("weekoff") ? sheetTables["weekoff"] : null);
		}
		HashSet<string> hashSet = new HashSet<string>();
		string cty = DataHandlerDBCommon._GetPMTValue("CTY", DaoConst.KidValue);
		IList<string> list2 = new List<string>();
		IList<string> list3 = new List<string>();
		IList<string> list4 = new List<string>();
		IList<string> list5 = new List<string>();
		IList<string> list6 = new List<string>();
		IList<string> list7 = new List<string>();
		IList<string> list8 = new List<string>();
		IList<string> list9 = new List<string>();
		foreach (DataRow row in dataTable.Rows)
		{
			string item = row[0].ToString();
			string item2 = Convert.ToDateTime(row[1]).ToString("yyyy-MM-dd 00:00:00");
			if (list2.Count() == 0)
			{
				list2.Add(item);
			}
			else if (!list2.Contains(item))
			{
				list3.Add(item);
			}
			if (!list6.Contains(item))
			{
				list6.Add(item2);
			}
			else
			{
				list7.Add(item2);
			}
		}
		if (list3.Count() > 0)
		{
			List<string> paraList2 = new List<string>
			{
				"public",
				string.Join(",", list3)
			};
			throw new CaleImportException("differentCalendarError", paraList2, langCode);
		}
		if (list7.Count() > 0)
		{
			List<string> paraList3 = new List<string>
			{
				"public",
				string.Join(",", list7)
			};
			throw new CaleImportException("duplicatedTimeError", paraList3, langCode);
		}
		if (dataTable2 != null)
		{
			foreach (DataRow row2 in dataTable2.Rows)
			{
				string item3 = row2[0].ToString();
				string item4 = Convert.ToDateTime(row2[1]).ToString("yyyy-MM-dd 00:00:00");
				if (list4.Count() == 0)
				{
					list4.Add(item3);
				}
				else if (!list4.Contains(item3))
				{
					list5.Add(item3);
				}
				if (!list8.Contains(item3))
				{
					list8.Add(item4);
				}
				else
				{
					list9.Add(item4);
				}
			}
			if (list5.Count() > 0)
			{
				List<string> paraList4 = new List<string>
				{
					"weekoff",
					string.Join(",", list5)
				};
				throw new CaleImportException("differentCalendarError", paraList4, langCode);
			}
			if (list9.Count() > 0)
			{
				List<string> paraList5 = new List<string>
				{
					"weekoff",
					string.Join(",", list9)
				};
				throw new CaleImportException("duplicatedTimeError", paraList5, langCode);
			}
		}
		foreach (DataRow row3 in dataTable.Rows)
		{
			if (dataTable2 != null)
			{
				foreach (DataRow row4 in dataTable2.Rows)
				{
					if (row4[0].ToString() == row3[0].ToString() && row4[1].ToString() == row3[1].ToString())
					{
						List<string> paraList6 = new List<string>
						{
							row3[0].ToString(),
							row3[1].ToString()
						};
						throw new CaleImportException("duplicatedCalendarError", paraList6, langCode);
					}
				}
			}
			DIAE_hdMapModel val = new DIAE_hdMapModel();
			string text2 = row3[0].ToString();
			string text3 = Convert.ToDateTime(row3[1]).ToString("yyyy-MM-dd 00:00:00");
			string cm = text + row3[2].ToString();
			string item5 = text2 + "_" + text3;
			if (!hashSet.Contains(item5))
			{
				hashSet.Add(item5);
				short num = 0;
				if (!string.IsNullOrEmpty(text2))
				{
					num = _GetCalendarIdColumn(text2, "public");
					val.kid = DaoConst.KidValue;
					val.cty = cty;
					val.id_cld = num;
					val.ts = Convert.ToDateTime(text3);
					val.cm = cm;
					list.Add(val);
					continue;
				}
				List<string> paraList7 = new List<string> { "public" };
				throw new CaleImportException("CalendarNullError", paraList7, langCode);
			}
			List<string> paraList8 = new List<string> { text2, text3 };
			throw new CaleImportException("duplicatedCalendarError", paraList8, langCode);
		}
		if (dataTable2 != null)
		{
			foreach (DataRow row5 in dataTable2.Rows)
			{
				DIAE_hdMapModel val2 = new DIAE_hdMapModel();
				string text4 = row5[0].ToString();
				string text5 = Convert.ToDateTime(row5[1]).ToString("yyyy-MM-dd 00:00:00");
				string cm2 = row5[2].ToString();
				string item6 = text4 + "_" + text5;
				if (!hashSet.Contains(item6))
				{
					hashSet.Add(item6);
					short num2 = 0;
					if (!string.IsNullOrEmpty(text4))
					{
						num2 = _GetCalendarIdColumn(text4, "weekoff");
						val2.kid = DaoConst.KidValue;
						val2.cty = "Sat";
						val2.id_cld = num2;
						val2.ts = Convert.ToDateTime(text5);
						val2.cm = cm2;
						list.Add(val2);
						continue;
					}
					List<string> paraList9 = new List<string> { "weekoff" };
					throw new CaleImportException("CalendarNullError", paraList9, langCode);
				}
				List<string> paraList10 = new List<string> { text4, text5 };
				throw new CaleImportException("duplicatedCalendarError", paraList10, langCode);
			}
		}
		return list.AsEnumerable();
	}
}
