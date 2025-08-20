using System.ComponentModel.DataAnnotations;

namespace Lib.Domain.QueryModels;

public class DiaQueryEbillConditionModel
{
	public int ID { get; set; }

	public int WIDTH { get; set; }

	public int HEIGHT { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string TITLE { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string START { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string END { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string BASE { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string BACKTRACK { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string INTERVAL { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string REFRESH { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string KID { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string TYPE { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string EQSRC { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string KWHSRC { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string PFSRC { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string SHOWNAME { get; set; }

	public int EBTYPE { get; set; }

	public int VOLTYPE { get; set; }
}
