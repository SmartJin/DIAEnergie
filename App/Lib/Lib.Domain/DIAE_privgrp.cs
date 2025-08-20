using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_privgrp
{
	public short grp_id { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }

	public string cm { get; set; }

	public string menu { get; set; }

	public virtual ICollection<DIAE_privfuncmap> DIAE_privfuncmap { get; set; }

	public virtual ICollection<DIAE_privgrphiermap> DIAE_privgrphiermap { get; set; }

	public virtual ICollection<DIAE_privusergrp> DIAE_privusergrp { get; set; }

	public virtual ICollection<DIAE_udctrlprivmap> DIAE_udctrlprivmap { get; set; }

	public DIAE_privgrp()
	{
		DIAE_privfuncmap = new HashSet<DIAE_privfuncmap>();
		DIAE_privgrphiermap = new HashSet<DIAE_privgrphiermap>();
		DIAE_privusergrp = new HashSet<DIAE_privusergrp>();
		DIAE_udctrlprivmap = new HashSet<DIAE_udctrlprivmap>();
	}
}
