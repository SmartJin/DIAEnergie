namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_dmdmapQbeModel : GenericQbeModel
{
	public string kid { get; set; }

	public short hier_id { get; set; }

	public short load_type { get; set; }

	public int demand_tag { get; set; }

	public string del { get; set; }
}
