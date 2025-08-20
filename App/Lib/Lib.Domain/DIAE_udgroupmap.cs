namespace Lib.Domain;

public class DIAE_udgroupmap
{
	public string hid { get; set; }

	public string kid { get; set; }

	public int groupid { get; set; }

	public int mapid { get; set; }

	public virtual DIAE_udgroup DIAE_udgroup { get; set; }

	public virtual DIAE_ud DIAE_ud { get; set; }
}
