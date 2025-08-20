namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_astQbeModel : GenericQbeModel
{
	public string kid { get; set; }

	public int eid { get; set; }

	public int tid { get; set; }

	public int tp { get; set; }

	public double vl { get; set; }

	public short hier_id { get; set; }

	public int agid { get; set; }

	public string ack_sdate { get; set; }

	public string ack_edate { get; set; }

	public string rtn_sdate { get; set; }

	public string rtn_edate { get; set; }

	public string cfm_sdate { get; set; }

	public string cfm_edate { get; set; }

	public string qry_tp { get; set; }

	public string hiers { get; set; }
}
