using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_ud
{
	public string kid { get; set; }

	public string udnm { get; set; }

	public string tid { get; set; }

	public string udtp { get; set; }

	public int? fre { get; set; }

	public string hid { get; set; }

	public int? ct { get; set; }

	public int? cl { get; set; }

	public string tp { get; set; }

	public int pgid { get; set; }

	public string hl { get; set; }

	public int? iw { get; set; }

	public int? ih { get; set; }

	public int? iz { get; set; }

	public int? ft { get; set; }

	public int? fc { get; set; }

	public string html { get; set; }

	public string kl { get; set; }

	public string maphtml { get; set; }

	public string cm { get; set; }

	public DateTime ts { get; set; }

	public virtual DIAE_pg DIAE_pg { get; set; }

	public virtual ICollection<DIAE_ud_src_btn_group_map> DIAE_ud_src_btn_group_map { get; set; }

	public virtual ICollection<DIAE_udctrlprivmap> DIAE_udctrlprivmap { get; set; }

	public virtual ICollection<DIAE_udgroupmap> DIAE_udgroupmap { get; set; }

	public DIAE_ud()
	{
		DIAE_ud_src_btn_group_map = new HashSet<DIAE_ud_src_btn_group_map>();
		DIAE_udctrlprivmap = new HashSet<DIAE_udctrlprivmap>();
		DIAE_udgroupmap = new HashSet<DIAE_udgroupmap>();
	}
}
