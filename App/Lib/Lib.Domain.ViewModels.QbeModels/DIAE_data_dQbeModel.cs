using System;
using System.Collections.Generic;

namespace Lib.Domain.ViewModels.QbeModels;

public class DIAE_data_dQbeModel
{
	public int tid { get; set; }

	public IEnumerable<int> tids { get; set; }

	public DateTime stime { get; set; }

	public DateTime etime { get; set; }
}
