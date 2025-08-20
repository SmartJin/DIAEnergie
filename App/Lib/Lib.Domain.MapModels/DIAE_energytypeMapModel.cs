using System;

namespace Lib.Domain.MapModels;

public class DIAE_energytypeMapModel
{
	public short egy_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public byte tp { get; set; }

	public string kid { get; set; }

	public string descr { get; set; }

	public DateTime ts { get; set; }

	public int? egy_order { get; set; }

	public string path_name { get; set; }

	public string parentname { get; set; }
}
