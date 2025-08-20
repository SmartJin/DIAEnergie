using System;
using System.Collections.Generic;

namespace Lib.Domain.ViewModels.TableModels.TBodyModels;

public class DIAE_usTBodyModel
{
	public int uid { get; set; }

	public string unm { get; set; }

	public string pw { get; set; }

	public string cnm { get; set; }

	public string mp { get; set; }

	public string em { get; set; }

	public short log_pg { get; set; }

	public int hm_pg { get; set; }

	public string log_page { get; set; }

	public string hm_page { get; set; }

	public DateTime ts { get; set; }

	public string dept { get; set; }

	public IEnumerable<short> DynamicValues { get; set; }
}
