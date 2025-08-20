using System;
using System.Collections.Generic;

namespace Lib.Domain;

public class DIAE_hierarchy
{
	public short hier_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public short fp_id { get; set; }

	public short cr_id { get; set; }

	public double contract { get; set; }

	public DateTime ts { get; set; }

	public string dmdctrl_en { get; set; }

	public string descr { get; set; }

	public int? hier_order { get; set; }

	public short id_cld { get; set; }

	public virtual ICollection<DIAE_bi> DIAE_bi { get; set; }

	public virtual ICollection<DIAE_biimap> DIAE_biimap { get; set; }

	public virtual ICollection<DIAE_loopmap> DIAE_loopmap { get; set; }

	public virtual ICollection<DIAE_pg> DIAE_pg { get; set; }

	public virtual ICollection<DIAE_privgrphiermap> DIAE_privgrphiermap { get; set; }

	public virtual ICollection<DIAE_udloopmap> DIAE_udloopmap { get; set; }

	public virtual ICollection<DIAE_ecchiermap> DIAE_ecchiermap { get; set; }

	public virtual ICollection<DIAE_demand_mapping> DIAE_demand_mapping { get; set; }

	public virtual ICollection<DIAE_demand_setting> DIAE_demand_setting { get; set; }

	public virtual DIAE_hd_cld DIAE_hd_cld { get; set; }

	public DIAE_hierarchy()
	{
		DIAE_bi = new HashSet<DIAE_bi>();
		DIAE_biimap = new HashSet<DIAE_biimap>();
		DIAE_loopmap = new HashSet<DIAE_loopmap>();
		DIAE_pg = new HashSet<DIAE_pg>();
		DIAE_privgrphiermap = new HashSet<DIAE_privgrphiermap>();
		DIAE_udloopmap = new HashSet<DIAE_udloopmap>();
		DIAE_ecchiermap = new HashSet<DIAE_ecchiermap>();
		DIAE_demand_mapping = new HashSet<DIAE_demand_mapping>();
		DIAE_demand_setting = new HashSet<DIAE_demand_setting>();
	}
}
