using System;

namespace Lib.Domain.MapModels;

public class DIAE_privfuncMapModel
{
	public int func_id { get; set; }

	public short parent { get; set; }

	public string parent_name { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public string levels { get; set; }

	public string func_page { get; set; }

	public string func_icon { get; set; }

	public string func_sort { get; set; }

	public DateTime ts { get; set; }
}
