using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using DiaBespokeException;
using DiaServerSentEventsContainer;
using Lib.Domain;
using Lib.Domain.MapModels;
using Lib.Domain.ViewModels.QbeModels;
using NPOI.SS.UserModel;
using WebGrease.Css.Extensions;

namespace DiaService;

public class ImportInternalTagService : IImportService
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

	private const string SeperatorUnderScore = "_";

	private const StringComparison ComparatorIgnore = StringComparison.OrdinalIgnoreCase;

	private static readonly object LockObject = new object();

	private readonly ExcelFetchService _excelService;

	private readonly Dictionary<int, DemandEntity> _demandMapDict;

	private readonly Dictionary<string, string> _hierarchyPathMapDict;

	private readonly Dictionary<string, string> _locationMapDict;

	private readonly Dictionary<int, List<ScriptEntity>> _scriptEntityDict;

	private readonly Dictionary<string, string> _scriptMapDict;

	private readonly Dictionary<int, string> _weatherMapDict;

	private readonly Dictionary<int, List<TcvEntity>> _tcvMapDict;

	private readonly Dictionary<string, string> _shiftMapDict;

	public ImportInternalTagService(string filePath)
	{
		_excelService = new ExcelFetchService(filePath);
		_scriptMapDict = new Dictionary<string, string>();
		_locationMapDict = new Dictionary<string, string>();
		_weatherMapDict = new Dictionary<int, string>();
		_demandMapDict = new Dictionary<int, DemandEntity>();
		_hierarchyPathMapDict = new Dictionary<string, string>();
		_scriptEntityDict = new Dictionary<int, List<ScriptEntity>>();
		_tcvMapDict = new Dictionary<int, List<TcvEntity>>();
		_shiftMapDict = new Dictionary<string, string>();
	}

	public Dictionary<string, DataTable> GetSheetTables()
	{
		List<string> source = new List<string> { "tag", "script", "weather", "demand", "valueMsgMap" };
		Dictionary<string, DataTable> tables = source.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: false));
		List<string> source2 = new List<string> { "scriptMap", "location", "hierarchyMap", "shift" };
		int pTotal = 0;
		DIAE_shiftSQLRepository.GetAll(out pTotal);
		if (pTotal != 0)
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
			{
				tables.Add(x.Key, x.Value);
			});
		}
		else
		{
			ListExtensions.ForEach<KeyValuePair<string, DataTable>>((IEnumerable<KeyValuePair<string, DataTable>>)source2.Where((string s) => s != "shift").ToDictionary((string x) => x, (string x) => ConvertSrcSheetToTable(x, isHiddenSheet: true)), (Action<KeyValuePair<string, DataTable>>)delegate(KeyValuePair<string, DataTable> x)
			{
				tables.Add(x.Key, x.Value);
			});
		}
		CacheTableDict(tables);
		return tables;
	}

	public void Import(string user, string lang)
	{
		lock (LockObject)
		{
			try
			{
				SseQueueContainer.EnqueueImportExport(user, "langInitImport");
				Dictionary<string, DataTable> sheetTables = GetSheetTables();
				SseQueueContainer.EnqueueImportExport(user, "langParseImportFile");
				Dictionary<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>> tagModels = (Dictionary<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>>)GetMappingModels(sheetTables)["tag"];
				SseQueueContainer.EnqueueImportExport(user, "langDoInsert");
				DoImportTags(tagModels);
				SseQueueContainer.EnqueueImportExport(user, "langCompelete");
			}
			catch (InternalTagsDaoException ex)
			{
				SseQueueContainer.RemoveImportExport(user);
				SseQueueContainer.EnqueueImportExport(user, "langAbort");
				throw new TagImportException("invalidVarNumber", ex.HelperParameterDict.Values.ToList());
			}
			finally
			{
				_excelService.Close();
			}
		}
	}

	private static void DoImportTags(Dictionary<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>> tagModels)
	{
		string kid = DataHandlerDBCommon.GetDeviceID();
		DIAE_tagSQLRepository.BatchCreate((from _003C_003Eh__TransparentIdentifier0 in tagModels.Select(delegate(KeyValuePair<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>> kvp)
			{
				KeyValuePair<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>> keyValuePair = kvp;
				return new
				{
					kvp = kvp,
					tag = keyValuePair.Key
				};
			})
			let tcvList = ((IEnumerable<TcvEntity>)kvp.Value.Item2).Select((Func<TcvEntity, DIAE_tcvMapModel>)((TcvEntity eachTcv) => new DIAE_tcvMapModel
			{
				tid = tag.tid,
				eid = 0,
				kid = kid,
				msg = eachTcv.Message,
				val = eachTcv.Value,
				tp = 1
			})).ToList()
			select new Tuple<DIAE_calcTagMapModel, DIAE_alm, List<DIAE_tcvMapModel>>(tag, kvp.Value.Item1, tcvList)).ToList());
	}

	public void BackupBeforeImport()
	{
		IWorkbook val = null;
		FileStream fileStream = null;
		string path = Path.Combine(ConfigurationManager.AppSettings["APPath"], "_internalTagsBak.xlsx");
		try
		{
			val = ExportInternalTagService.GetExportWorkbook();
			fileStream = new FileStream(path, FileMode.Create);
			val.Write((Stream)fileStream);
		}
		catch (Exception inner)
		{
			throw new TagImportException("backupError", new List<string>(), inner);
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
			fileStream?.Close();
		}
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
			throw new TagImportException("sheetNotFoundError", paraList, inner);
		}
	}

	private void CacheTableDict(Dictionary<string, DataTable> dtDict)
	{
		foreach (KeyValuePair<string, DataTable> item in dtDict)
		{
			if (string.Compare(item.Key, "scriptMap", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item2 in item.Value.AsEnumerable())
				{
					_scriptMapDict.Add(item2[0].ToString(), item2[1].ToString());
				}
			}
			else if (string.Compare(item.Key, "location", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item3 in item.Value.AsEnumerable())
				{
					if (!_locationMapDict.ContainsKey(item3[0].ToString()))
					{
						_locationMapDict.Add(item3[0].ToString(), item3[1].ToString());
					}
				}
			}
			else if (string.Compare(item.Key, "weather", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item4 in item.Value.AsEnumerable())
				{
					_weatherMapDict.Add(Convert.ToInt32(item4[0]), item4[2].ToString());
				}
			}
			else if (string.Compare(item.Key, "demand", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item5 in item.Value.AsEnumerable())
				{
					DemandEntity demandEntity = new DemandEntity
					{
						InnerTagIndex = Convert.ToInt32(item5[0]),
						InnerTagName = item5[1].ToString(),
						SrcTagType = item5[2].ToString(),
						HierarchyPath = item5[3].ToString(),
						SrcDeviceName = item5[4].ToString(),
						SrcTagName = item5[5].ToString()
					};
					_demandMapDict.Add(demandEntity.InnerTagIndex, demandEntity);
				}
			}
			else if (string.Compare(item.Key, "hierarchyMap", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item6 in item.Value.AsEnumerable())
				{
					if (!_hierarchyPathMapDict.ContainsKey(item6[0].ToString()))
					{
						_hierarchyPathMapDict.Add(item6[0].ToString(), item6[1].ToString());
					}
				}
			}
			else if (string.Compare(item.Key, "script", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item7 in item.Value.AsEnumerable())
				{
					ScriptEntity scriptEntity = new ScriptEntity
					{
						InnerTagIndex = Convert.ToInt32(item7[0]),
						InnerTagName = item7[1].ToString(),
						ScriptName = item7[2].ToString(),
						VarName = item7[3].ToString(),
						SrcTagType = item7[4].ToString(),
						HierarchyPath = item7[5].ToString(),
						SrcDeviceName = item7[6].ToString(),
						SrcTagName = item7[7].ToString(),
						ScanType = item7[8].ToString(),
						IsAcc = (item7[9].ToString() == "1"),
						ScanInterval = Convert.ToInt16(item7[10].ToString())
					};
					if (!_scriptEntityDict.ContainsKey(scriptEntity.InnerTagIndex))
					{
						_scriptEntityDict.Add(scriptEntity.InnerTagIndex, new List<ScriptEntity>());
					}
					_scriptEntityDict[scriptEntity.InnerTagIndex].Add(scriptEntity);
				}
			}
			else if (string.Compare(item.Key, "valueMsgMap", StringComparison.OrdinalIgnoreCase) == 0)
			{
				foreach (DataRow item8 in item.Value.AsEnumerable())
				{
					int key = Convert.ToInt32(item8[0]);
					if (!_tcvMapDict.ContainsKey(key))
					{
						_tcvMapDict[key] = new List<TcvEntity>();
					}
					_tcvMapDict[key].Add(new TcvEntity
					{
						Value = item8[2].ToString(),
						Message = item8[3].ToString()
					});
				}
			}
			else
			{
				if (string.Compare(item.Key, "shift", StringComparison.OrdinalIgnoreCase) != 0)
				{
					continue;
				}
				foreach (DataRow item9 in item.Value.AsEnumerable())
				{
					if (!_shiftMapDict.ContainsKey(item9[0].ToString()))
					{
						_shiftMapDict.Add(item9[0].ToString(), item9[1].ToString());
					}
				}
			}
		}
	}

	private Dictionary<string, object> GetMappingModels(IDictionary<string, DataTable> sheetTables)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		DataTable obj = (sheetTables.ContainsKey("tag") ? sheetTables["tag"] : null);
		Dictionary<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>> dictionary = new Dictionary<DIAE_calcTagMapModel, Tuple<DIAE_alm, List<TcvEntity>>>();
		if (obj == null)
		{
			List<string> paraList = new List<string> { "tag" };
			throw new TagImportException("sheetNotFoundError", paraList);
		}
		IList<string> tagSheetHeadersList = ExportInternalTagService.TagSheetHeadersList;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DataRow row in obj.Rows)
		{
			DIAE_calcTagMapModel val = new DIAE_calcTagMapModel();
			int tagIdx = Convert.ToInt32(row.Field<string>(tagSheetHeadersList[0]));
			string text = row.Field<string>(tagSheetHeadersList[1]);
			string text2 = row.Field<string>(tagSheetHeadersList[2]);
			string item = text + "_" + text2;
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
				val.tagnm = text;
				string strA = (val.tp = row.Field<string>(tagSheetHeadersList[4]).ToUpper());
				val.reg = _GetRegColumn(val.tp, row);
				if (!string.IsNullOrEmpty(val.reg))
				{
					short tag_HierId = (val.hier_id = _GetHierIdColumn(text2, text));
					IEnumerable<string> values = ExportInternalTagService.InnerTagTypes.Select((string x) => $"{x}");
					IEnumerable<DIAE_TAGMapModel> itlTagCollectionBy = DIAE_tagSQLRepository.GetItlTagCollectionBy(new DIAE_TAGQbeModel
					{
						Tag_Name = text,
						Tag_HierId = tag_HierId,
						Tag_Tp = string.Join(",", values)
					});
					if (itlTagCollectionBy != null && itlTagCollectionBy.Any())
					{
						List<string> paraList2 = new List<string> { text, "tag" };
						throw new TagImportException("duplicatedTagError", paraList2);
					}
					val.sc = Convert.ToInt32(row.Field<string>(tagSheetHeadersList[8]));
					val.un = row.Field<string>(tagSheetHeadersList[9]);
					val.cm = row.Field<string>(tagSheetHeadersList[10]);
					val.re = row.Field<string>(tagSheetHeadersList[11]);
					val.search = row.Field<string>(tagSheetHeadersList[12]);
					int num2 = 0;
					if (!string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[13])))
					{
						num2 = _GetShiftIdColumn(row.Field<string>(tagSheetHeadersList[13]), text);
					}
					val.tbid = num2;
					val.it = ((string.Compare(strA, "weather", StringComparison.OrdinalIgnoreCase) == 0) ? "2" : ((num2 != 0) ? "3" : "1"));
					val.su = "1";
					val.sts = 1;
					val.del = "0";
					val.iuid = "0";
					val.ae = row.Field<string>(tagSheetHeadersList[18]);
					val.abbreviation = row.Field<string>(tagSheetHeadersList[38]);
					if (string.Compare(strA, "script", StringComparison.OrdinalIgnoreCase) == 0)
					{
						val.paralistmap = GetParalistmapList(tagIdx, val.reg, text);
					}
					DIAE_alm alarm = GetAlarm(text, row);
					List<TcvEntity> tcvs = GetTcvs(tagIdx);
					dictionary.Add(val, new Tuple<DIAE_alm, List<TcvEntity>>(alarm, tcvs));
				}
				continue;
			}
			List<string> paraList3 = new List<string> { text, "tag" };
			throw new TagImportException("duplicatedTagError", paraList3);
		}
		return new Dictionary<string, object> { { "tag", dictionary } };
	}

	private List<TcvEntity> GetTcvs(int tagIdx)
	{
		if (!_tcvMapDict.TryGetValue(tagIdx, out var value))
		{
			return new List<TcvEntity>();
		}
		return value;
	}

	private static DIAE_alm GetAlarm(string tagName, DataRow row)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		DIAE_alm val = new DIAE_alm
		{
			del = "0",
			ee = "0",
			eemd = "0",
			pe = "0",
			pv = 0f,
			pc = "",
			oe = "0",
			ov = 0f,
			oc = "",
			fe = "0",
			fv = 0f,
			fc = "",
			de = "0",
			dv = 0f,
			dc = "",
			we = "0",
			wv = 0f,
			wc = "",
			me = "0",
			mv = 0f,
			mc = "",
			ye = "0",
			yv = 0f,
			yc = ""
		};
		IList<string> tagSheetHeadersList = ExportInternalTagService.TagSheetHeadersList;
		try
		{
			val.hhe = row.Field<string>(tagSheetHeadersList[19]);
			string value = row.Field<string>(tagSheetHeadersList[20]);
			if (string.IsNullOrEmpty(value))
			{
				val.hhv = null;
			}
			else
			{
				val.hhv = Convert.ToSingle(value);
			}
			val.hhc = row.Field<string>(tagSheetHeadersList[21]);
			val.he = row.Field<string>(tagSheetHeadersList[22]);
			value = row.Field<string>(tagSheetHeadersList[23]);
			if (string.IsNullOrEmpty(value))
			{
				val.hv = null;
			}
			else
			{
				val.hv = Convert.ToSingle(value);
			}
			val.hc = row.Field<string>(tagSheetHeadersList[24]);
			val.le = row.Field<string>(tagSheetHeadersList[25]);
			value = row.Field<string>(tagSheetHeadersList[26]);
			if (string.IsNullOrEmpty(value))
			{
				val.lv = null;
			}
			else
			{
				val.lv = Convert.ToSingle(value);
			}
			val.lc = row.Field<string>(tagSheetHeadersList[27]);
			val.lle = row.Field<string>(tagSheetHeadersList[28]);
			value = row.Field<string>(tagSheetHeadersList[29]);
			if (string.IsNullOrEmpty(value))
			{
				val.llv = null;
			}
			else
			{
				val.llv = Convert.ToSingle(value);
			}
			val.llc = row.Field<string>(tagSheetHeadersList[30]);
			val.pi = Convert.ToSingle(row.Field<string>(tagSheetHeadersList[31]));
			val.hpe = row.Field<string>(tagSheetHeadersList[32]);
			value = row.Field<string>(tagSheetHeadersList[33]);
			if (string.IsNullOrEmpty(value))
			{
				val.hpv = null;
			}
			else
			{
				val.hpv = Convert.ToSingle(value);
			}
			val.hpc = row.Field<string>(tagSheetHeadersList[34]);
			val.lpe = row.Field<string>(tagSheetHeadersList[35]);
			value = row.Field<string>(tagSheetHeadersList[36]);
			if (string.IsNullOrEmpty(value))
			{
				val.lpv = null;
			}
			else
			{
				val.lpv = Convert.ToSingle(value);
			}
			val.lpc = row.Field<string>(tagSheetHeadersList[37]);
			return val;
		}
		catch (Exception)
		{
			List<string> paraList = new List<string> { tagName, "tag" };
			throw new TagImportException("invalidAlarmError", paraList);
		}
	}

	private List<DIAE_paralistmap> GetParalistmapList(int tagIdx, string reg, string tagName)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		List<DIAE_paralistmap> list = new List<DIAE_paralistmap>();
		if (!_scriptEntityDict.TryGetValue(tagIdx, out var value))
		{
			return list;
		}
		string value2 = reg.Split(';')[0];
		DIAE_paralistQbeModel val = new DIAE_paralistQbeModel
		{
			scid = Convert.ToInt32(value2)
		};
		Dictionary<string, DIAE_paralist> paralistDict = new Dictionary<string, DIAE_paralist>();
		ListExtensions.ForEach<DIAE_paralist>(DIAE_paralistSQLRepository.GetCollectionBy(val), (Action<DIAE_paralist>)delegate(DIAE_paralist x)
		{
			paralistDict.Add(x.name, x);
		});
		foreach (ScriptEntity entity in value)
		{
			DIAE_paralistmap val2 = new DIAE_paralistmap();
			if (paralistDict.TryGetValue(entity.VarName, out var value3))
			{
				val2.sn = value3.sn;
				val2.interval = entity.ScanInterval;
				int key = new ScanType().GetScanTypeDict().FirstOrDefault((KeyValuePair<int, string> x) => string.Compare(x.Value, entity.ScanType, StringComparison.OrdinalIgnoreCase) == 0).Key;
				val2.scantype = (entity.IsAcc ? ((short)(key + 10)) : ((short)key));
				Dictionary<int, string> tagSrcDict = new TagSrcType().GetTagSrcDict();
				int key2 = tagSrcDict.FirstOrDefault((KeyValuePair<int, string> x) => string.Compare(x.Value, entity.SrcTagType, StringComparison.OrdinalIgnoreCase) == 0).Key;
				val2.type = (short)key2;
				if (string.Compare(entity.SrcTagType, tagSrcDict[0], StringComparison.OrdinalIgnoreCase) == 0)
				{
					int hid = Convert.ToInt32(_hierarchyPathMapDict[entity.HierarchyPath]);
					DIAE_EQMapModel objectByNameAndHierarchy = DIAE_eqSQLRepository.GetObjectByNameAndHierarchy(entity.SrcDeviceName, hid);
					if (objectByNameAndHierarchy == null)
					{
						List<string> paraList = new List<string> { entity.VarName, tagName, entity.HierarchyPath };
						throw new TagImportException("invalidVarHierError", paraList);
					}
					int pTotal;
					DIAE_TAGMapModel val3 = DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel
					{
						Tag_Eqid = objectByNameAndHierarchy.Eq_id,
						Tag_Name = entity.SrcTagName
					}, out pTotal).FirstOrDefault();
					if (val3 == null)
					{
						List<string> paraList2 = new List<string> { entity.VarName, entity.InnerTagName };
						throw new TagImportException("invalidVarError", paraList2);
					}
					val2.tid = val3.Tag_id;
				}
				else if (string.Compare(entity.SrcTagType, tagSrcDict[1], StringComparison.OrdinalIgnoreCase) == 0)
				{
					val2.tid = Convert.ToInt32(entity.SrcTagName);
				}
				else if (string.Compare(entity.SrcTagType, tagSrcDict[4], StringComparison.OrdinalIgnoreCase) == 0)
				{
					val2.tid = -1;
				}
				else if (string.Compare(entity.SrcTagType, tagSrcDict[2], StringComparison.OrdinalIgnoreCase) == 0)
				{
					IEnumerable<string> values = ExportInternalTagService.InnerTagTypes.Select((string x) => $"'{x}'");
					string tag_Tp = string.Join(",", values);
					DIAE_TAGMapModel val4 = DIAE_tagSQLRepository.GetItlTagCollectionBy(new DIAE_TAGQbeModel
					{
						Tag_Name = entity.SrcTagName,
						Tag_HierId = Convert.ToInt16(_hierarchyPathMapDict[entity.HierarchyPath]),
						Tag_Tp = tag_Tp
					}).FirstOrDefault();
					if (val4 == null)
					{
						List<string> paraList3 = new List<string> { entity.SrcTagName, "script" };
						throw new TagImportException("internalTagNotFoundError", paraList3);
					}
					val2.tid = val4.Tag_id;
				}
				else if (string.Compare(entity.SrcTagType, tagSrcDict[10], StringComparison.OrdinalIgnoreCase) == 0)
				{
					string factoryItem = entity.SrcTagName;
					DIAE_bii val5 = (from x in DIAE_biiSQLRepository.GetBiiItemsBy(Convert.ToInt16(_hierarchyPathMapDict[entity.HierarchyPath]))
						where x.name == factoryItem
						select x).First();
					if (val5 != null)
					{
						val2.tid = val5.bii_id;
					}
				}
				list.Add(val2);
				continue;
			}
			List<string> paraList4 = new List<string> { entity.VarName, tagName };
			throw new TagImportException("invalidVarError", paraList4);
		}
		return list;
	}

	private short _GetHierIdColumn(string hierPath, string tagName)
	{
		if (!_hierarchyPathMapDict.TryGetValue(hierPath, out var value))
		{
			List<string> paraList = new List<string> { tagName, "tag" };
			throw new TagImportException("invalidHierarchyError", paraList);
		}
		return Convert.ToInt16(value);
	}

	private int _GetShiftIdColumn(string shiftName, string tagName)
	{
		if (!_shiftMapDict.TryGetValue(shiftName, out var value))
		{
			List<string> paraList = new List<string> { tagName, "tag" };
			throw new TagImportException("invalidShiftError", paraList);
		}
		return Convert.ToInt16(value);
	}

	private string _GetRegColumn(string tp, DataRow row)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		string result = "";
		IList<string> tagSheetHeadersList = ExportInternalTagService.TagSheetHeadersList;
		int key = Convert.ToInt32(row.Field<string>(tagSheetHeadersList[0]));
		string text = row.Field<string>(tagSheetHeadersList[1]);
		string input = row.Field<string>(tagSheetHeadersList[5]);
		string text2 = row.Field<string>(tagSheetHeadersList[7]);
		string text3 = _GetTriggerTypeInitialCharOrCounterLength(input, row);
		if (string.Compare(tp, "script", StringComparison.OrdinalIgnoreCase) == 0)
		{
			_scriptMapDict.TryGetValue((row.Field<string>(tagSheetHeadersList[3]) == null) ? "" : row.Field<string>(tagSheetHeadersList[3]), out var value);
			Dictionary<int, string> tagSrcDict = new TagSrcType().GetTagSrcDict();
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[13])))
				{
					throw new TagImportException("scriptNotFoundError", new List<string> { text, "script" });
				}
				bool flag = false;
				string strA = row.Field<string>(tagSheetHeadersList[14]);
				if (!string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[14])))
				{
					if (string.Compare(strA, tagSrcDict[0], StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (!string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[17])) && !string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[16])) && !string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[15])))
						{
							flag = true;
						}
					}
					else if (string.Compare(strA, tagSrcDict[2], StringComparison.OrdinalIgnoreCase) == 0 && !string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[17])) && !string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[15])))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new TagImportException("Shift Script Source NotFoundError", new List<string> { text, "script" });
				}
				int hid = Convert.ToInt32(_hierarchyPathMapDict[row.Field<string>(tagSheetHeadersList[15])]);
				DIAE_EQMapModel val = new DIAE_EQMapModel();
				if (string.Compare(strA, tagSrcDict[0], StringComparison.OrdinalIgnoreCase) == 0)
				{
					val = DIAE_eqSQLRepository.GetObjectByNameAndHierarchy(row.Field<string>(tagSheetHeadersList[16]), hid);
					if (val == null)
					{
						List<string> paraList = new List<string>
						{
							row.Field<string>(tagSheetHeadersList[16]),
							row.Field<string>(tagSheetHeadersList[17]),
							row.Field<string>(tagSheetHeadersList[15])
						};
						throw new TagImportException("invalidShiftHierError", paraList);
					}
				}
				else if (string.Compare(strA, tagSrcDict[2], StringComparison.OrdinalIgnoreCase) == 0)
				{
					val = new DIAE_EQMapModel();
					val.Eq_id = -1;
				}
				int pTotal;
				DIAE_TAGMapModel obj = DIAE_tagSQLRepository.GetCollectionby(new DIAE_TAGQbeModel
				{
					Tag_Eqid = val.Eq_id,
					Tag_Name = row.Field<string>(tagSheetHeadersList[17])
				}, out pTotal).FirstOrDefault();
				if (obj == null)
				{
					List<string> paraList2 = new List<string>
					{
						row.Field<string>(tagSheetHeadersList[15]),
						row.Field<string>(tagSheetHeadersList[17])
					};
					throw new TagImportException("invalidVarError", paraList2);
				}
				value = obj.Tag_id.ToString();
			}
			if (string.IsNullOrEmpty(text2))
			{
				throw new TagImportException("Process Variables Null", new List<string> { text, "script" });
			}
			if (!string.IsNullOrEmpty(row.Field<string>(tagSheetHeadersList[13])))
			{
				text3 = "1";
			}
			result = $"{value};{text3};{text2}";
		}
		else if (string.Compare(tp, "weather", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (!_weatherMapDict.TryGetValue(key, out var value2) || !_locationMapDict.TryGetValue(value2, out var value3))
			{
				throw new TagImportException("invilidCityError", new List<string> { text, "weather" });
			}
			if (string.IsNullOrEmpty(text2))
			{
				throw new TagImportException("Process Variables Null", new List<string> { text, "weather" });
			}
			result = $"{value3};{text3};{text2}";
		}
		else if (string.Compare(tp, "demand", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (!_demandMapDict.TryGetValue(key, out var value4))
			{
				throw new TagImportException("invilidDemandError", new List<string> { text, "demand" });
			}
			if (!_hierarchyPathMapDict.TryGetValue(value4.HierarchyPath, out var value5))
			{
				throw new TagImportException("invalidHierarchyError", new List<string> { text, "demand" });
			}
			if (string.IsNullOrEmpty(text2))
			{
				throw new TagImportException("Process Variables Null", new List<string> { text, "demand" });
			}
			string text4 = _GetTagIdForDemandEntity(text, value4, value5);
			if (string.IsNullOrEmpty(text4))
			{
				throw new TagImportException("internalTagNotFoundError", new List<string> { value4.SrcTagName, "demand" });
			}
			if (!int.TryParse(text3, out var result2))
			{
				result2 = 15;
			}
			result = $"{text4};{result2};{text2}";
		}
		return result;
	}

	private static string _GetTagIdForDemandEntity(string tagname, DemandEntity demand, string hid)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		DIAE_TAGQbeModel pQbe;
		if (string.Compare(demand.SrcTagType, new TagSrcType(0).TypeDisp, StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.IsNullOrEmpty(demand.SrcDeviceName) || string.IsNullOrEmpty(demand.SrcTagName))
			{
				throw new TagImportException("invilidDemandError", new List<string> { tagname, "demand" });
			}
			DIAE_EQMapModel objectByNameAndHierarchy = DIAE_eqSQLRepository.GetObjectByNameAndHierarchy(demand.SrcDeviceName, Convert.ToInt32(hid));
			if (objectByNameAndHierarchy == null)
			{
				throw new TagImportException("invalidDeviceOrHierError", new List<string> { tagname, "demand" });
			}
			pQbe = new DIAE_TAGQbeModel
			{
				Tag_Name = demand.SrcTagName,
				Tag_Eqid = objectByNameAndHierarchy.Eq_id
			};
		}
		else
		{
			if (string.Compare(demand.SrcTagType, new TagSrcType(2).TypeDisp, StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new TagImportException("invalidSrcTypeError", new List<string> { tagname, "demand" });
			}
			pQbe = new DIAE_TAGQbeModel
			{
				Tag_HierId = Convert.ToInt16(hid),
				Tag_Name = demand.SrcTagName
			};
		}
		int pTotal;
		IEnumerable<DIAE_TAGMapModel> collectionby = DIAE_tagSQLRepository.GetCollectionby(pQbe, out pTotal);
		if (pTotal > 0)
		{
			return collectionby.FirstOrDefault().Tag_id.ToString();
		}
		return string.Empty;
	}

	private static string _GetTriggerTypeInitialCharOrCounterLength(string input, DataRow row)
	{
		string[] triggerTypes = ExportInternalTagService.TriggerTypes;
		if (string.Compare(input, triggerTypes[0], StringComparison.OrdinalIgnoreCase) == 0)
		{
			string text = row.Field<string>(ExportInternalTagService.TagSheetHeadersList[6]);
			if (!int.TryParse(text, out var _))
			{
				throw new TagImportException("invalidTimeLengthError", new List<string> { "script" });
			}
			return text;
		}
		if (string.Compare(input, triggerTypes[1], StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "h";
		}
		if (string.Compare(input, triggerTypes[2], StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "d";
		}
		if (string.Compare(input, triggerTypes[3], StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "m";
		}
		if (string.Compare(input, triggerTypes[4], StringComparison.OrdinalIgnoreCase) == 0)
		{
			return "y";
		}
		throw new TagImportException("invalidTriggerTypeError", new List<string> { "script" });
	}
}
