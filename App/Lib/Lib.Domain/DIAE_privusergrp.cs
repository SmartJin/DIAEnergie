using System;

namespace Lib.Domain;

public class DIAE_privusergrp
{
	public int usergrp_id { get; set; }

	public int uid { get; set; }

	public short grp_id { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_privgrp DIAE_privgrp { get; set; }

	public virtual DIAE_us DIAE_us { get; set; }
}
