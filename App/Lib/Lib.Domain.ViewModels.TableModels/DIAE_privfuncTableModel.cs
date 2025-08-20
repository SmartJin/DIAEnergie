using System.Collections.Generic;
using Lib.Domain.ViewModels.TableModels.TBodyModels;
using Lib.Domain.ViewModels.TableModels.THeadModels;

namespace Lib.Domain.ViewModels.TableModels;

public class DIAE_privfuncTableModel
{
	public DIAE_privfuncTHeadModel HeadStruct { get; set; }

	public IEnumerable<DIAE_privfuncTBodyModel> BodyStruct { get; set; }

	public string Pager { get; set; }

	public DIAE_privfuncTableModel()
	{
		HeadStruct = new DIAE_privfuncTHeadModel();
	}
}
