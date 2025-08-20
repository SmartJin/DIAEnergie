using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MultiModels;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace DiaService;

public class ExportHistoryMultiTagsService
{
	private static IWorkbook _workbook;

	private static readonly object LockObj = new object();

	public static readonly IList<string> SheetHeadersList = new List<string> { "langLblTitle", "langCalDate", "langCalExp" };

	public static byte[] getFileStream(ChartDownloadMultiModel res)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		IWorkbook val = (IWorkbook)new XSSFWorkbook();
		val = GetExportWorkbook(res);
		using MemoryStream memoryStream = new MemoryStream();
		val.Write((Stream)memoryStream);
		byte[] result = memoryStream.ToArray();
		memoryStream.Close();
		return result;
	}

	public static IWorkbook GetExportWorkbook(ChartDownloadMultiModel res, bool withChart = true, bool withStatistics = false, bool withData = true)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		lock (LockObj)
		{
			_workbook = (IWorkbook)new XSSFWorkbook();
			CreatePublicSheet(res, withChart, withStatistics, withData);
			return _workbook;
		}
	}

	private static void CreatePublicSheet(ChartDownloadMultiModel res, bool withChart, bool withStatistics, bool withData)
	{
		ISheet sheet = _workbook.CreateSheet("Info");
		int sheetIndex = _workbook.GetSheetIndex("Info");
		_workbook.SetActiveSheet(sheetIndex);
		_workbook.SetSelectedTab(sheetIndex);
		int startRow = 0;
		byte[] image = Convert.FromBase64String(res.image);
		if (withChart)
		{
			CreatePictureRow(sheet, image, res.datas);
			startRow = 1;
		}
		if (withData)
		{
			CreateHeaderRow(sheet, res.datas, res.lang, startRow);
			InnsertPublicContent(res, startRow, withStatistics);
		}
		AutoFitColumeWidth(sheet, SheetHeadersList);
	}

	private static void AutoFitColumeWidth(ISheet sheet, ICollection<string> headerList)
	{
		for (int i = 0; i < headerList.Count; i++)
		{
			sheet.AutoSizeColumn(i);
		}
	}

	private static void CreatePictureRow(ISheet sheet, byte[] image, List<ChartSeriesMultiModel> datas)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IRow val = sheet.CreateRow(0);
			ICellStyle obj = _workbook.CreateCellStyle();
			obj.FillForegroundColor = IndexedColors.Aqua.Index;
			obj.FillPattern = (FillPattern)1;
			for (int i = 0; i < datas[0].data.Count(); i++)
			{
				val.CreateCell(i);
			}
			int num = _workbook.AddPicture(image, (PictureType)6);
			IDrawing obj2 = sheet.CreateDrawingPatriarch();
			XSSFClientAnchor val2 = new XSSFClientAnchor(0, 0, 0, 0, 2, 0, 0, 0);
			XSSFPicture val3 = (XSSFPicture)obj2.CreatePicture((IClientAnchor)(object)val2, num);
			val3.GetImageDimension();
			ChartExportModel exportProperty = DataHandlerCommon.GetExportProperty();
			val.HeightInPoints = ((exportProperty == null) ? 350 : exportProperty.HeightInPoints);
			val3.Resize();
		}
		catch (Exception ex)
		{
			ex.Message.ToString();
		}
	}

	private static void CreateHeaderRow(ISheet sheet, IList<ChartSeriesMultiModel> headerList, string lang, int startRow)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		IRow val = sheet.CreateRow(startRow);
		ICellStyle val2 = _workbook.CreateCellStyle();
		val2.FillForegroundColor = IndexedColors.Aqua.Index;
		val2.FillPattern = (FillPattern)1;
		XSSFFont val3 = (XSSFFont)_workbook.CreateFont();
		val3.Boldweight = 700;
		val2.SetFont((IFont)(object)val3);
		ICell obj = val.CreateCell(0);
		obj.SetCellValue("DateTime");
		obj.CellStyle = val2;
		int num = 1;
		SheetHeadersList.Clear();
		SheetHeadersList.Add("DateTime");
		foreach (ChartSeriesMultiModel header in headerList)
		{
			if (!header.seriesname.StartsWith("Series"))
			{
				ICell obj2 = val.CreateCell(num);
				obj2.SetCellValue(header.seriesname);
				obj2.CellStyle = val2;
				SheetHeadersList.Add(header.seriesname);
			}
			num++;
		}
		sheet.CreateFreezePane(1, 0);
	}

	private static void InnsertPublicContent(ChartDownloadMultiModel res, int startRow, bool withStatistics)
	{
		List<ChartSeriesMultiModel> list = new List<ChartSeriesMultiModel>();
		list = res.datas;
		try
		{
			ISheet sheet = _workbook.GetSheet("Info");
			int num = 0;
			IRow row = sheet.GetRow(0);
			double? num2 = 0.0;
			double? num3 = 0.0;
			double? num4 = 0.0;
			double? num5 = 0.0;
			int digits = 3;
			bool flag = false;
			int num6 = startRow;
			string[] datetimes = res.datetimes;
			foreach (string text in datetimes)
			{
				if (text != "DateTime")
				{
					num6++;
					sheet.CreateRow(num6);
					row = sheet.GetRow(num6);
					row.CreateCell(0).SetCellValue(text);
				}
			}
			if (withStatistics)
			{
				sheet.CreateRow(startRow + num6 + 1);
				row = sheet.GetRow(startRow + num6 + 1);
				row.CreateCell(0).SetCellValue("Total");
				sheet.CreateRow(startRow + num6 + 2);
				row = sheet.GetRow(startRow + num6 + 2);
				row.CreateCell(0).SetCellValue("Average");
				sheet.CreateRow(startRow + num6 + 3);
				row = sheet.GetRow(startRow + num6 + 3);
				row.CreateCell(0).SetCellValue("Maximum");
				sheet.CreateRow(startRow + num6 + 4);
				row = sheet.GetRow(startRow + num6 + 4);
				row.CreateCell(0).SetCellValue("Minimum");
			}
			foreach (ChartSeriesMultiModel item in list)
			{
				if (flag && num > 0)
				{
					continue;
				}
				int num7 = startRow;
				datetimes = res.datetimes;
				foreach (string text2 in datetimes)
				{
					num7++;
					row = sheet.GetRow(num7);
					for (int j = 0; j < item.data.Count(); j++)
					{
						double result = 0.0;
						DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
						if (!double.TryParse(item.data[j].datetime, out result))
						{
							if (num == 0)
							{
								flag = true;
							}
						}
						else
						{
							dateTime = dateTime.AddMilliseconds(result);
						}
						if (dateTime.ToString("yyyy-MM-dd HH:mm:ss") == text2)
						{
							if (!item.data[j].value.HasValue)
							{
								row.CreateCell(num + 1).SetCellType((CellType)3);
								row.CreateCell(num + 1).SetCellValue("");
							}
							else
							{
								row.CreateCell(num + 1).SetCellType((CellType)0);
								row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(item.data[j].value));
							}
						}
					}
				}
				if (withStatistics && !flag)
				{
					row = sheet.GetRow(startRow + num6 + 1);
					num2 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Sum();
					if (num2.HasValue && num2.ToString().Split('.').Length > 1)
					{
						digits = num2.ToString().Split('.')[1].Length;
					}
					row.CreateCell(num + 1).SetCellType((CellType)0);
					if (num2.HasValue)
					{
						row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num2));
					}
					row = sheet.GetRow(startRow + num6 + 2);
					num3 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Average();
					row.CreateCell(num + 1).SetCellType((CellType)0);
					if (num3.HasValue)
					{
						row.CreateCell(num + 1).SetCellValue(Math.Round(Convert.ToDouble(num3), digits));
					}
					row = sheet.GetRow(startRow + num6 + 3);
					num4 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Max();
					row.CreateCell(num + 1).SetCellType((CellType)0);
					if (num4.HasValue)
					{
						row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num4));
					}
					row = sheet.GetRow(startRow + num6 + 4);
					num5 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Min();
					row.CreateCell(num + 1).SetCellType((CellType)0);
					if (num5.HasValue)
					{
						row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num5));
					}
				}
				num++;
			}
			if (!flag)
			{
				return;
			}
			num = 0;
			int num8 = startRow;
			foreach (ChartSeriesMultiModel item2 in list)
			{
				for (int num9 = 0; num9 < item2.data.Count(); num9++)
				{
					num8++;
					row = sheet.GetRow(num8);
					if (!item2.data[num9].value.HasValue)
					{
						row.CreateCell(num + 1).SetCellType((CellType)3);
						row.CreateCell(num + 1).SetCellValue("");
					}
					else
					{
						row.CreateCell(num + 1).SetCellType((CellType)0);
						row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(item2.data[num9].value));
					}
				}
			}
			if (withStatistics)
			{
				row = sheet.GetRow(startRow + num6 + 1);
				num2 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Sum();
				if (num2.HasValue && num2.ToString().Split('.').Length > 1)
				{
					digits = num2.ToString().Split('.')[1].Length;
				}
				row.CreateCell(num + 1).SetCellType((CellType)0);
				if (num2.HasValue)
				{
					row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num2));
				}
				row = sheet.GetRow(startRow + num6 + 2);
				num3 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Average();
				row.CreateCell(num + 1).SetCellType((CellType)0);
				if (num3.HasValue)
				{
					row.CreateCell(num + 1).SetCellValue(Math.Round(Convert.ToDouble(num3), digits));
				}
				row = sheet.GetRow(startRow + num6 + 3);
				num4 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Max();
				row.CreateCell(num + 1).SetCellType((CellType)0);
				if (num4.HasValue)
				{
					row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num4));
				}
				row = sheet.GetRow(startRow + num6 + 4);
				num5 = list[num].data.Select((ChartSeriesMapModel a) => a.value).Min();
				row.CreateCell(num + 1).SetCellType((CellType)0);
				if (num5.HasValue)
				{
					row.CreateCell(num + 1).SetCellValue(Convert.ToDouble(num5));
				}
			}
		}
		catch (Exception ex)
		{
			ex.Message.ToString();
		}
	}
}
