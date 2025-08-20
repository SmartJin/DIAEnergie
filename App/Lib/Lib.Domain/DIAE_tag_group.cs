using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_tag_group
{
	public int tgid { get; set; }

	public string name { get; set; }

	public virtual ICollection<DIAE_tag_group_map> DIAE_tag_group_map { get; set; }

	public virtual ICollection<DIAE_ud_src_btn_group> DIAE_ud_src_btn_group { get; set; }

	public virtual ICollection<DIAE_ud_src_btn_group_map> DIAE_ud_src_btn_group_map { get; set; }

	public DIAE_tag_group()
	{
		DIAE_tag_group_map = new HashSet<DIAE_tag_group_map>();
		DIAE_ud_src_btn_group = new HashSet<DIAE_ud_src_btn_group>();
		DIAE_ud_src_btn_group_map = new HashSet<DIAE_ud_src_btn_group_map>();
	}
}
