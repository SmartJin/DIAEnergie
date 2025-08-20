using System;
using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_slogQbeModel : GenericQbeModel
{
	public long sid { get; set; }

	public string kid { get; set; }

	public string msg { get; set; }

	public int tp { get; set; }

	public string sdate { get; set; }

	public string edate { get; set; }

	public DateTime ts { get; set; }

	public IEnumerable<string> msgs { get; set; }
}
