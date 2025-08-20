using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_ud_src_btn_group
{
	public int bgid { get; set; }

	public string name { get; set; }

	public int active_tgid { get; set; }

	public virtual DIAE_tag_group DIAE_tag_group { get; set; }

	public virtual ICollection<DIAE_ud_src_btn_group_map> DIAE_ud_src_btn_group_map { get; set; }

	public DIAE_ud_src_btn_group()
	{
		DIAE_ud_src_btn_group_map = new HashSet<DIAE_ud_src_btn_group_map>();
	}
}
