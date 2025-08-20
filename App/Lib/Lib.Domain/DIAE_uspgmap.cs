using System;

namespace Lib.Domain;

public class DIAE_uspgmap
{
	public int upgid { get; set; }

	public int uid { get; set; }

	public int pgid { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_pg DIAE_pg { get; set; }

	public virtual DIAE_us DIAE_us { get; set; }
}
