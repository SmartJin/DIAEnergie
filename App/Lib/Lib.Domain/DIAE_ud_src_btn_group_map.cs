namespace Lib.Domain;

public class DIAE_ud_src_btn_group_map
{
	public int id { get; set; }

	public int bgid { get; set; }

	public string btn_hid { get; set; }

	public string kid { get; set; }

	public int tgid { get; set; }

	public virtual DIAE_tag_group DIAE_tag_group { get; set; }

	public virtual DIAE_ud_src_btn_group DIAE_ud_src_btn_group { get; set; }

	public virtual DIAE_ud DIAE_ud { get; set; }
}
