using System.ComponentModel.DataAnnotations;

namespace Lib.Domain.QueryModels;

public class DiaQueryConditionModel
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
	public string DRAWTYPE { get; set; }

	[DisplayFormat(ConvertEmptyStringToNull = false)]
	public string REFRESH { get; set; }

	public string[] KID { get; set; }

	public string[] TYPE { get; set; }

	public string[] EQSRC { get; set; }

	public string[] TAGSRC { get; set; }

	public string[] SHOWNAME { get; set; }

	public string[] CARBONSRC { get; set; }
}
