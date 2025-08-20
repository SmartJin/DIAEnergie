using System;

namespace Lib.Domain.MapModels;

public class DIAE_line_message_settingsMapModel
{
	public int Id { get; set; }

	public short Type { get; set; }

	public string Name { get; set; }

	public string EventName { get; set; }

	public string WebhooksToken { get; set; }

	public short Deleted { get; set; }

	public DateTime Created { get; set; }

	public DateTime Updated { get; set; }

	public int UpdatedBy { get; set; }

	public int CreatedBy { get; set; }
}
