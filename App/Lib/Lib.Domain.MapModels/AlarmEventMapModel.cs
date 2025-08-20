using System;

namespace Lib.Domain.MapModels;

public class AlarmEventMapModel
{
	public DateTime ts { get; set; }

	public string tagnm { get; set; }

	public string eqnm { get; set; }

	public string msg { get; set; }
}
