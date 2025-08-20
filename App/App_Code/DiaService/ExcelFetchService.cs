using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using NPOI;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExcelFetchService : IDisposable
{
	private static XSSFWorkbook _workbook;

	public ExcelFetchService(string filePath)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		_workbook = new XSSFWorkbook((Stream)new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
	}

	public DataTable GetTableBySheetName(string sheetName)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected I4, but got Unknown
		ISheet sheet = _workbook.GetSheet(sheetName);
		DataTable dataTable = new DataTable();
		IRow row = sheet.GetRow(0);
		short lastCellNum = row.LastCellNum;
		foreach (DataColumn item in ((IEnumerable<ICell>)row).Select((ICell val2) => new DataColumn(val2.StringCellValue)))
		{
			dataTable.Columns.Add(item);
		}
		for (int num = sheet.FirstRowNum + 1; num < sheet.LastRowNum + 1; num++)
		{
			IRow row2 = sheet.GetRow(num);
			DataRow dataRow = dataTable.NewRow();
			for (short num2 = row2.FirstCellNum; num2 < lastCellNum; num2++)
			{
				ICell cell = row2.GetCell((int)num2);
				XSSFFormulaEvaluator val = new XSSFFormulaEvaluator(_workbook);
				if (cell != null)
				{
					val.EvaluateInCell(cell);
					CellType cellType = cell.CellType;
					switch ((int)cellType)
					{
					case 2:
						dataRow[num2] = cell.NumericCellValue;
						break;
					case 0:
					case 1:
					case 3:
					case 4:
					case 5:
						dataRow[num2] = ((object)cell).ToString();
						break;
					}
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public DataTable GetTableBySheetNameWithoutColumnName(string sheetName)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected I4, but got Unknown
		ISheet sheet = _workbook.GetSheet(sheetName);
		DataTable dataTable = new DataTable();
		IRow row = sheet.GetRow(0);
		short lastCellNum = row.LastCellNum;
		for (int i = 0; i < row.LastCellNum; i++)
		{
			DataColumn column = new DataColumn(i.ToString());
			dataTable.Columns.Add(column);
		}
		for (int j = sheet.FirstRowNum; j < sheet.LastRowNum + 1; j++)
		{
			IRow row2 = sheet.GetRow(j);
			DataRow dataRow = dataTable.NewRow();
			for (short num = row2.FirstCellNum; num < lastCellNum; num++)
			{
				ICell cell = row2.GetCell((int)num);
				XSSFFormulaEvaluator val = new XSSFFormulaEvaluator(_workbook);
				if (cell != null)
				{
					val.EvaluateInCell(cell);
					CellType cellType = cell.CellType;
					switch ((int)cellType)
					{
					case 2:
						dataRow[num] = cell.NumericCellValue;
						break;
					case 0:
					case 1:
					case 3:
					case 4:
					case 5:
						dataRow[num] = ((object)cell).ToString();
						break;
					}
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public bool isHiddenSheet(string sheetName)
	{
		int sheetIndex = _workbook.GetSheetIndex(sheetName);
		return _workbook.IsSheetHidden(sheetIndex);
	}

	public void Close()
	{
		if (_workbook != null)
		{
			((POIXMLDocument)_workbook).Close();
			_workbook = null;
		}
	}

	public void Dispose()
	{
		if (_workbook != null)
		{
			((POIXMLDocument)_workbook).Close();
			_workbook = null;
		}
	}
}
