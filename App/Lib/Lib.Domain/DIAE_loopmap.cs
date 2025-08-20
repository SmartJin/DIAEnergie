using System;

namespace Lib.Domain;

public class DIAE_loopmap
{
	public short loop_id { get; set; }

	public bool is_loop { get; set; }

	public short egy_id { get; set; }

	public short hier_id { get; set; }

	public int eid { get; set; }

	public int tid { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_energytype DIAE_energytype { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
