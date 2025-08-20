using System;

namespace Lib.Domain.MapModels;

public class DIAE_weixin_settingsMapModel
{
	public int Id { get; set; }

	public string Name { get; set; }

	public string Appid { get; set; }

	public string Secret { get; set; }

	public string TemplateId { get; set; }

	public short Deleted { get; set; }

	public DateTime Created { get; set; }

	public DateTime Updated { get; set; }

	public int UpdatedBy { get; set; }

	public int CreatedBy { get; set; }
}
