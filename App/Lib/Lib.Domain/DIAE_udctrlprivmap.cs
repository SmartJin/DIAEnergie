using System;

namespace Lib.Domain;

public class DIAE_udctrlprivmap
{
	public string hid { get; set; }

	public string kid { get; set; }

	public short grp_id { get; set; }

	public DateTime ts { get; set; }

	public int udgrpid { get; set; }

	public virtual DIAE_privgrp DIAE_privgrp { get; set; }

	public virtual DIAE_ud DIAE_ud { get; set; }
}
