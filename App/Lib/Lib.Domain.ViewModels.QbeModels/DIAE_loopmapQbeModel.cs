namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_loopmapQbeModel : GenericQbeModel
{
	public bool is_loop { get; set; }

	public short egy_id { get; set; }

	public short hier_id { get; set; }

	public int eid { get; set; }

	public int tid { get; set; }

	public string kid { get; set; }
}
