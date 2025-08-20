using System;
using DiaConst;
using Lib.Domain.ChartModels;
using Lib.Domain.MapModels;
using Lib.Domain.MessageModels;

namespace DiaService;

public class UITextBoxService
{
	private static void _requiredParamsCheck(ChartSaveModel model)
	{
		if (model.hid == "" || model.hid == null)
		{
			throw new ArgumentNullException("UITextBoxSaveName");
		}
	}

	public MessageModel UITextBox_SaveName(ChartSaveModel model)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		_requiredParamsCheck(model);
		new MessageModel().IsCompleted = true;
		return DIAE_udSQLRepository.Modify(new DIAE_udMapModel
		{
			hid = model.hid,
			udnm = model.udnm,
			kid = DaoConst.KidValue,
			ts = DateTime.Now
		});
	}
}
