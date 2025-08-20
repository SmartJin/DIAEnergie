using System;

namespace Lib.Domain.MapModels;

public class DIAE_udloopmapMapModel
{
	public short udloopmapid { get; set; }

	public short hier_id { get; set; }

	public string hier_name { get; set; }

	public short egy_id { get; set; }

	public string egy_name { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }
}
