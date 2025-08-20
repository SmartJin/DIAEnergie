using System;

namespace Lib.Domain.MapModels;

public class DIAE_biMapModel
{
	public int bi_id { get; set; }

	public int bii_id { get; set; }

	public string kid { get; set; }

	public double value { get; set; }

	public DateTime ts { get; set; }

	public int bi_type { get; set; }

	public short hier_id { get; set; }

	public virtual DIAE_bii DIAE_bii { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
