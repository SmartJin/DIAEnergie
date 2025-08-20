using System;

namespace Lib.Domain.MapModels;

public class DIAE_regMapModel
{
	public int sn { get; set; }

	public string name { get; set; }

	public int tagid { get; set; }

	public string tagtp { get; set; }

	public string datetp { get; set; }

	public DateTime sdate { get; set; }

	public DateTime edate { get; set; }

	public string del { get; set; }

	public string model { get; set; }

	public string yname { get; set; }

	public string formula { get; set; }

	public string coefficient { get; set; }

	public string constant { get; set; }

	public string verify_r { get; set; }

	public string verify_f { get; set; }

	public string digcoef { get; set; }
}
