namespace Lib.Domain;

public class DIAE_tag_group_map
{
	public long id { get; set; }

	public int tgid { get; set; }

	public int tid { get; set; }

	public virtual DIAE_tag_group DIAE_tag_group { get; set; }
}
