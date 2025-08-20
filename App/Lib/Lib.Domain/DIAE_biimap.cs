namespace Lib.Domain;

public class DIAE_biimap
{
	public int biimap_id { get; set; }

	public short hier_id { get; set; }

	public int bii_id { get; set; }

	public string kid { get; set; }

	public virtual DIAE_bii DIAE_bii { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
