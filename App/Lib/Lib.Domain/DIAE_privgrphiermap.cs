using System;

namespace Lib.Domain;

public class DIAE_privgrphiermap
{
	public short grp_hier_id { get; set; }

	public short grp_id { get; set; }

	public short hier_id { get; set; }

	public DateTime ts { get; set; }

	public string kid { get; set; }

	public virtual DIAE_privgrp DIAE_privgrp { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
