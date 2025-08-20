using System;

namespace Lib.Domain.ViewModels.TableModels.TBodyModels;

public class DIAE_privfuncTBodyModel
{
	public int func_id { get; set; }

	public short parent { get; set; }

	public string name { get; set; }

	public string kid { get; set; }

	public DateTime ts { get; set; }
}
