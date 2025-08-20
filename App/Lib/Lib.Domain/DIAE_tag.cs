using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_tag
{
	public int tid { get; set; }

	public string kid { get; set; }

	public string tagnm { get; set; }

	public int eid { get; set; }

	public string reg { get; set; }

	public int? rd { get; set; }

	public string tp { get; set; }

	public string su { get; set; }

	public string it { get; set; }

	public int sc { get; set; }

	public string un { get; set; }

	public int rw { get; set; }

	public string re { get; set; }

	public string ae { get; set; }

	public int tbid { get; set; }

	public string cm { get; set; }

	public string del { get; set; }

	public int sts { get; set; }

	public string iuid { get; set; }

	public string search { get; set; }

	public DateTime ts { get; set; }

	public string reserve1 { get; set; }

	public string reserve2 { get; set; }

	public short? hier_id { get; set; }

	public byte recalculate { get; set; }

	public double scale { get; set; }

	public double offset { get; set; }

	public byte? untp { get; set; }

	public virtual ICollection<DIAE_agouttagmap> DIAE_agouttagmap { get; set; }

	public virtual ICollection<DIAE_agtagmap> DIAE_agtagmap { get; set; }

	public virtual ICollection<DIAE_udlooptagmap> DIAE_udlooptagmap { get; set; }

	public virtual ICollection<DIAE_tcv> DIAE_tcv { get; set; }

	public virtual ICollection<DIAE_demand_mapping> DIAE_demand_mapping { get; set; }

	public DIAE_tag()
	{
		DIAE_agouttagmap = new HashSet<DIAE_agouttagmap>();
		DIAE_agtagmap = new HashSet<DIAE_agtagmap>();
		DIAE_udlooptagmap = new HashSet<DIAE_udlooptagmap>();
		DIAE_tcv = new HashSet<DIAE_tcv>();
		DIAE_demand_mapping = new HashSet<DIAE_demand_mapping>();
	}
}
