namespace Lib.Domain;

public class DIAE_ecchiermap
{
	public int ecchierid { get; set; }

	public short hier_id { get; set; }

	public int eccid { get; set; }

	public string kid { get; set; }

	public string ecckid { get; set; }

	public virtual DIAE_eccoefficient DIAE_eccoefficient { get; set; }

	public virtual DIAE_hierarchy DIAE_hierarchy { get; set; }
}
