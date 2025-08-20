using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Web;
using Lib.Domain.ComboModels;
using Lib.Domain.MapModels;
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;

public class OPCUAClient
{
	public class NodeInformation
	{
		public ReferenceDescription referenceD;

		public NodeId NodeId = NodeId.op_Implicit("");

		public NodeId ParentNodeId = NodeId.op_Implicit("");

		public string ParentDisplayName = "";

		public string group = "";

		public string type = "";

		public string ParentType = "";

		public string DisplayName = "";

		public bool isLeaf;

		public List<NodeInformation> children = new List<NodeInformation>();

		public string error = "";
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<NodeInformation, _003C_003Ef__AnonymousType25<NodeId>> _003C_003E9__11_0;

		public static Func<IGrouping<_003C_003Ef__AnonymousType25<NodeId>, NodeInformation>, NodeInformation> _003C_003E9__11_1;

		public static Func<NodeInformation, _003C_003Ef__AnonymousType25<NodeId>> _003C_003E9__12_0;

		public static Func<IGrouping<_003C_003Ef__AnonymousType25<NodeId>, NodeInformation>, NodeInformation> _003C_003E9__12_1;

		public static CertificateValidationEventHandler _003C_003E9__19_0;

		public static CertificateValidationEventHandler _003C_003E9__19_1;

		internal _003C_003Ef__AnonymousType25<NodeId> _003CBrowseOPCUANode1_003Eb__11_0(NodeInformation p)
		{
			return new { p.NodeId };
		}

		internal NodeInformation _003CBrowseOPCUANode1_003Eb__11_1(IGrouping<_003C_003Ef__AnonymousType25<NodeId>, NodeInformation> g)
		{
			return g.First();
		}

		internal _003C_003Ef__AnonymousType25<NodeId> _003CBrowseOPCUANode_003Eb__12_0(NodeInformation p)
		{
			return new { p.NodeId };
		}

		internal NodeInformation _003CBrowseOPCUANode_003Eb__12_1(IGrouping<_003C_003Ef__AnonymousType25<NodeId>, NodeInformation> g)
		{
			return g.First();
		}

		internal void _003Cinitial1_003Eb__19_0(CertificateValidator sender, CertificateValidationEventArgs eventArgs)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (ServiceResult.IsGood(eventArgs.Error))
			{
				eventArgs.Accept = true;
				return;
			}
			StatusCode statusCode = eventArgs.Error.StatusCode;
			if (((StatusCode)(ref statusCode)).Code != 2149187584u)
			{
				throw new Exception($"Failed to validate certificate with error code {eventArgs.Error.Code}: {eventArgs.Error.AdditionalInfo}");
			}
			eventArgs.Accept = true;
		}

		internal void _003Cinitial1_003Eb__19_1(CertificateValidator s, CertificateValidationEventArgs e)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			e.Accept = e.Error.StatusCode == 2149187584u;
		}
	}

	private readonly string CertificateRootPath = "C://DIAEnergieDCS/Cert/opcua/client";

	private readonly string ApplicationCertificateName = "own";

	private readonly string AuthenticationnCertificateName = "usertoken";

	public Dictionary<string, Type> NodeDataType = new Dictionary<string, Type>();

	private List<string> ArrayNode = new List<string>();

	private Session session;

	private ReadValueIdCollection nodesToRead = new ReadValueIdCollection();

	private string error = "";

	public OPCUAClient(OPCUAAuthModel model)
	{
	}//IL_0038: Unknown result type (might be due to invalid IL or missing references)
	//IL_0042: Expected O, but got Unknown


	private List<ReferenceDescription> Browse(Session session, NodeId nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		List<ReferenceDescription> list = new List<ReferenceDescription>();
		BrowseDescription val = new BrowseDescription();
		val.NodeId = nodeId;
		val.ReferenceTypeId = ReferenceTypeIds.References;
		val.IncludeSubtypes = true;
		val.BrowseDirection = (BrowseDirection)2;
		val.NodeClassMask = 0u;
		val.ResultMask = 63u;
		BrowseDescriptionCollection val2 = new BrowseDescriptionCollection();
		((List<BrowseDescription>)(object)val2).Add(val);
		BrowseResultCollection val3 = null;
		DiagnosticInfoCollection val4 = null;
		ResponseHeader val5 = ((SessionClient)session).Browse((RequestHeader)null, (ViewDescription)null, 2u, val2, ref val3, ref val4);
		ClientBase.ValidateResponse((IList)val3, (IList)val2);
		ClientBase.ValidateDiagnosticInfos(val4, (IList)val2);
		if (StatusCode.IsBad(((List<BrowseResult>)(object)val3)[0].StatusCode))
		{
			throw ServiceResultException.Create(((List<BrowseResult>)(object)val3)[0].StatusCode, 0, val4, (IList<string>)val5.StringTable);
		}
		list.AddRange((IEnumerable<ReferenceDescription>)((List<BrowseResult>)(object)val3)[0].References);
		while (((List<BrowseResult>)(object)val3)[0].ContinuationPoint != null && ((List<BrowseResult>)(object)val3)[0].ContinuationPoint.Length != 0)
		{
			ByteStringCollection val6 = new ByteStringCollection();
			((List<byte[]>)(object)val6).Add(((List<BrowseResult>)(object)val3)[0].ContinuationPoint);
			val5 = ((SessionClient)session).BrowseNext((RequestHeader)null, false, val6, ref val3, ref val4);
			ClientBase.ValidateResponse((IList)val3, (IList)val6);
			ClientBase.ValidateDiagnosticInfos(val4, (IList)val6);
			if (!StatusCode.IsBad(((List<BrowseResult>)(object)val3)[0].StatusCode))
			{
				list.AddRange((IEnumerable<ReferenceDescription>)((List<BrowseResult>)(object)val3)[0].References);
				continue;
			}
			throw ServiceResultException.Create(((List<BrowseResult>)(object)val3)[0].StatusCode, 0, val4, (IList<string>)val5.StringTable);
		}
		return list;
	}

	public static ReferenceDescriptionCollection BrowseChild(Session session, BrowseDescription nodeToBrowse, bool throwOnError)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000f: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		try
		{
			BrowseResultCollection val = null;
			BrowseDescriptionCollection val2 = new BrowseDescriptionCollection();
			((List<BrowseDescription>)val2).Add(nodeToBrowse);
			BrowseDescriptionCollection val3 = val2;
			DiagnosticInfoCollection val4 = null;
			((SessionClient)session).Browse((RequestHeader)null, (ViewDescription)null, 0u, val3, ref val, ref val4);
			ClientBase.ValidateResponse((IList)val, (IList)val3);
			ClientBase.ValidateDiagnosticInfos(val4, (IList)val3);
			ReferenceDescriptionCollection val5 = new ReferenceDescriptionCollection();
			while (!StatusCode.IsBad(((List<BrowseResult>)(object)val)[0].StatusCode))
			{
				for (int i = 0; i < ((List<ReferenceDescription>)(object)((List<BrowseResult>)(object)val)[0].References).Count; i++)
				{
					((List<ReferenceDescription>)(object)val5).Add(((List<ReferenceDescription>)(object)((List<BrowseResult>)(object)val)[0].References)[i]);
					if (((IEnumerable<ReferenceDescription>)((List<BrowseResult>)(object)val)[0].References).Count() != 0 || ((List<BrowseResult>)(object)val)[0].ContinuationPoint != null)
					{
						ByteStringCollection val6 = new ByteStringCollection();
						((List<byte[]>)(object)val6).Add(((List<BrowseResult>)(object)val)[0].ContinuationPoint);
						((SessionClient)session).BrowseNext((RequestHeader)null, false, val6, ref val, ref val4);
						ClientBase.ValidateResponse((IList)val, (IList)val6);
						ClientBase.ValidateDiagnosticInfos(val4, (IList)val6);
						continue;
					}
					return val5;
				}
			}
			throw new ServiceResultException(ServiceResult.op_Implicit(((List<BrowseResult>)(object)val)[0].StatusCode));
		}
		catch (Exception ex)
		{
			if (throwOnError)
			{
				throw new ServiceResultException(ex, 2147549184u);
			}
			return null;
		}
	}

	public List<NodeInformation> BrowseOPCUANode1(OPCUAAuthModel model, string register)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Invalid comparison between Unknown and I4
		List<NodeInformation> list = new List<NodeInformation>();
		List<NodeInformation> list2 = new List<NodeInformation>();
		NodeInformation nodeInformation = new NodeInformation();
		string strError = "";
		BrowseDescription val = new BrowseDescription();
		ReferenceDescriptionCollection val2 = new ReferenceDescriptionCollection();
		if (register == "")
		{
			try
			{
				if (!Connection())
				{
					unInitial(out strError);
					if (!initial1(model, out strError))
					{
						nodeInformation.error = strError;
						list.Add(nodeInformation);
						Common.writeLog("BrowseOPCUANode", "can't create the session");
						return list;
					}
				}
				if (session != null)
				{
					byte[] array = default(byte[]);
					session.Browse((RequestHeader)null, (ViewDescription)null, ObjectIds.ObjectsFolder, 0u, (BrowseDirection)0, ReferenceTypeIds.HierarchicalReferences, true, 7u, ref array, ref val2);
					foreach (ReferenceDescription item in (List<ReferenceDescription>)(object)val2)
					{
						if ((int)item.NodeClass == 1 || (int)item.NodeClass == 2)
						{
							NodeInformation nodeInformation2 = new NodeInformation();
							nodeInformation2.NodeId = ExpandedNodeId.ToNodeId(item.NodeId, session.NamespaceUris);
							nodeInformation2.referenceD = item;
							nodeInformation2.ParentNodeId = NodeId.op_Implicit("0");
							nodeInformation2.DisplayName = ((object)item.DisplayName).ToString();
							nodeInformation2.isLeaf = true;
							list.Add(nodeInformation2);
						}
					}
					List<ReferenceDescription> list3 = new List<ReferenceDescription>();
					foreach (NodeInformation item2 in list)
					{
						list3 = Browse(session, item2.NodeId);
						if (list3.Count <= 0)
						{
							continue;
						}
						foreach (ReferenceDescription item3 in list3)
						{
							if ((int)item3.NodeClass == 1 || (int)item3.NodeClass == 2)
							{
								NodeInformation nodeInformation3 = new NodeInformation();
								nodeInformation3 = item2;
								nodeInformation3.isLeaf = false;
								List<NodeInformation> list4 = new List<NodeInformation>();
								NodeInformation nodeInformation4 = new NodeInformation();
								nodeInformation4.NodeId = ExpandedNodeId.ToNodeId(item3.NodeId, session.NamespaceUris);
								nodeInformation4.referenceD = item3;
								nodeInformation4.ParentNodeId = NodeId.op_Implicit("0");
								nodeInformation4.DisplayName = ((object)item3.DisplayName).ToString();
								nodeInformation4.isLeaf = true;
								list4.Add(nodeInformation4);
								nodeInformation3.children = list4;
								list2.Add(nodeInformation3);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("BrowserOPCUANode1", ex.Message.ToString());
			}
		}
		else
		{
			try
			{
				if (!Connection())
				{
					unInitial(out strError);
					if (!initial1(model, out strError))
					{
						nodeInformation.error = strError;
						list.Add(nodeInformation);
						Common.writeLog("BrowseOPCUANode", "can't create the session");
						return list;
					}
				}
				NodeId nodeId = DataHandlerCommon.ConvertToJsonObject<NodeId>(register);
				foreach (ReferenceDescription item4 in Browse(session, nodeId))
				{
					if ((int)item4.NodeClass == 1 || (int)item4.NodeClass == 2)
					{
						NodeInformation nodeInformation5 = new NodeInformation();
						nodeInformation5.NodeId = ExpandedNodeId.ToNodeId(item4.NodeId, session.NamespaceUris);
						nodeInformation5.referenceD = item4;
						nodeInformation5.ParentNodeId = val.NodeId;
						nodeInformation5.DisplayName = ((object)item4.DisplayName).ToString();
						list.Add(nodeInformation5);
					}
				}
			}
			catch (Exception ex2)
			{
				Common.writeLog("BrowseOPCUANode1", ex2.Message.ToString());
				nodeInformation.error = strError;
				list.Add(nodeInformation);
				Common.writeLog("BrowseOPCUANode", "can't create the session");
				return list;
			}
		}
		list2 = (from p in list2
			group p by new { p.NodeId } into g
			select g.First()).ToList();
		return list;
	}

	public List<NodeInformation> BrowseOPCUANode(OPCUAAuthModel model, string register)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Invalid comparison between Unknown and I4
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Invalid comparison between Unknown and I4
		List<NodeInformation> list = new List<NodeInformation>();
		NodeInformation nodeInformation = new NodeInformation();
		List<NodeInformation> list2 = new List<NodeInformation>();
		string strError = "";
		BrowseDescription val = new BrowseDescription();
		ReferenceDescriptionCollection val2 = new ReferenceDescriptionCollection();
		if (register == "")
		{
			try
			{
				if (!Connection())
				{
					unInitial(out strError);
					if (!initial1(model, out strError))
					{
						nodeInformation.error = strError;
						list.Add(nodeInformation);
						Common.writeLog("BrowseOPCUANode", "can't create the session");
						return list;
					}
				}
				if (session != null)
				{
					byte[] array = default(byte[]);
					session.Browse((RequestHeader)null, (ViewDescription)null, ObjectIds.ObjectsFolder, 0u, (BrowseDirection)0, ReferenceTypeIds.HierarchicalReferences, true, 7u, ref array, ref val2);
					foreach (ReferenceDescription item in (List<ReferenceDescription>)(object)val2)
					{
						if ((int)item.NodeClass == 1 || (int)item.NodeClass == 2)
						{
							NodeInformation nodeInformation2 = new NodeInformation();
							nodeInformation2.NodeId = ExpandedNodeId.ToNodeId(item.NodeId, session.NamespaceUris);
							nodeInformation2.referenceD = item;
							nodeInformation2.ParentNodeId = NodeId.op_Implicit("0");
							nodeInformation2.DisplayName = ((object)item.DisplayName).ToString();
							nodeInformation2.isLeaf = true;
							list.Add(nodeInformation2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Common.writeLog("BrowserOPCUANode", ex.Message.ToString());
			}
		}
		else
		{
			NodeId val3 = (val.NodeId = DataHandlerCommon.ConvertToJsonObject<NodeId>(register));
			val.BrowseDirection = (BrowseDirection)0;
			val.ReferenceTypeId = ReferenceTypeIds.References;
			val.IncludeSubtypes = true;
			val.NodeClassMask = 3u;
			val.ResultMask = 63u;
			if (!Connection())
			{
				unInitial(out strError);
				initial1(model, out strError);
			}
			Browser val5 = new Browser(session);
			try
			{
				val2 = val5.Browse(val3);
				foreach (ReferenceDescription item2 in (List<ReferenceDescription>)(object)val2)
				{
					if ((int)item2.NodeClass == 1 || (int)item2.NodeClass == 2)
					{
						NodeInformation nodeInformation3 = new NodeInformation();
						nodeInformation3.NodeId = ExpandedNodeId.ToNodeId(item2.NodeId, session.NamespaceUris);
						nodeInformation3.referenceD = item2;
						nodeInformation3.ParentNodeId = val.NodeId;
						nodeInformation3.DisplayName = ((object)item2.DisplayName).ToString();
						list.Add(nodeInformation3);
					}
				}
				foreach (NodeInformation item3 in list)
				{
					try
					{
						val2 = val5.Browse(item3.NodeId);
						foreach (ReferenceDescription item4 in (List<ReferenceDescription>)(object)val2)
						{
							if ((int)item4.NodeClass == 1 || (int)item4.NodeClass == 2)
							{
								NodeInformation nodeInformation4 = new NodeInformation();
								nodeInformation4 = item3;
								nodeInformation4.isLeaf = false;
								list2.Add(nodeInformation4);
							}
						}
					}
					catch (Exception ex2)
					{
						Common.writeLog("BrowseOPCUANode", ex2.Message.ToString());
					}
				}
			}
			catch (Exception ex3)
			{
				Common.writeLog("BrowseOPCUANode", ex3.Message.ToString());
			}
		}
		list2 = (from p in list2
			group p by new { p.NodeId } into g
			select g.First()).ToList();
		return list;
	}

	private bool Connection()
	{
		if (session == null)
		{
			return false;
		}
		return true;
	}

	public bool unInitial(out string strError)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		strError = "";
		if (session != null)
		{
			((ClientBase)session).TransportChannel.Close();
			((ClientBase)session).Close();
			session = null;
		}
		return true;
	}

	public List<DropDownMapModel> Discovery(string url, int browseTimeOut)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		List<DropDownMapModel> list = new List<DropDownMapModel>();
		DropDownMapModel val = new DropDownMapModel();
		OPCUAEndpointMapModel val2 = new OPCUAEndpointMapModel();
		try
		{
			string text = url;
			if (text.StartsWith("https") && !text.EndsWith("/discovery"))
			{
				text += "/discovery";
			}
			Uri uri = new Uri(text);
			EndpointConfiguration val3 = EndpointConfiguration.Create();
			val3.OperationTimeout = browseTimeOut * 1000;
			DiscoveryClient val4 = DiscoveryClient.Create(uri, val3);
			try
			{
				foreach (EndpointDescription item in (List<EndpointDescription>)(object)val4.GetEndpoints((StringCollection)null))
				{
					val = new DropDownMapModel();
					val.text = $"{item.Server.ApplicationName.Text}[{item.SecurityPolicyUri.Split('#')[1]}:{((object)item.SecurityMode/*cast due to .constrained prefix*/).ToString()}][{item.EndpointUrl}]";
					val2 = new OPCUAEndpointMapModel();
					val2.AppName = item.Server.ApplicationName.Text;
					val2.secM = ((object)item.SecurityMode/*cast due to .constrained prefix*/).ToString();
					val2.secU = item.SecurityPolicyUri.Split('#')[1];
					val2.url = item.EndpointUrl;
					val.value = DataHandlerCommon.ConvertToJsonString(val2);
					list.Add(val);
				}
				((ClientBase)val4).Close();
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			list = new List<DropDownMapModel>();
			_ = ex.Message;
		}
		return list;
	}

	public EndpointDescription SelectEndpoint(string discoveryUrl, string ApplicationName, string SecurityPolicyUri, string SecurityMode, string EndpointUrl, int operationTimeout = -1)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (discoveryUrl.StartsWith("https") && !discoveryUrl.EndsWith("/discovery"))
		{
			discoveryUrl += "/discovery";
		}
		Uri uri = new Uri(discoveryUrl);
		EndpointConfiguration val = EndpointConfiguration.Create();
		if (operationTimeout > 0)
		{
			val.OperationTimeout = operationTimeout;
		}
		EndpointDescription val2 = null;
		DiscoveryClient val3 = DiscoveryClient.Create(uri, val);
		try
		{
			EndpointDescriptionCollection endpoints = val3.GetEndpoints((StringCollection)null);
			foreach (EndpointDescription item in (List<EndpointDescription>)(object)endpoints)
			{
				if (!item.Server.ApplicationName.Text.Equals(ApplicationName) || !item.SecurityPolicyUri.Split('#')[1].Equals(SecurityPolicyUri) || !((object)item.SecurityMode/*cast due to .constrained prefix*/).ToString().Equals(SecurityMode))
				{
					continue;
				}
				if (EndpointUrl.Substring(EndpointUrl.Length - 1).Equals("/"))
				{
					if (!item.EndpointUrl.Equals(EndpointUrl.Substring(0, EndpointUrl.Length - 1)))
					{
						continue;
					}
				}
				else if (!item.EndpointUrl.Equals(EndpointUrl))
				{
					continue;
				}
				val2 = item;
				break;
			}
			if (val2 == null && ((List<EndpointDescription>)(object)endpoints).Count > 0)
			{
				val2 = ((List<EndpointDescription>)(object)endpoints)[0];
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return val2;
	}

	private string GetPFXFileName(string serverName)
	{
		string[] source = new string[2] { "basic128rsa15", "basic256" };
		string value = "basic256sha256";
		if (!serverName.ToLower().Contains(value))
		{
			source.Any((string x) => serverName.ToLower().Contains(x));
		}
		return "{CertificateRootPath}/{ApplicationCertificateName}/{pfxName}";
	}

	public bool initial1(OPCUAAuthModel _deviceData, out string strError)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected O, but got Unknown
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Expected O, but got Unknown
		bool result = false;
		strError = "";
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string password = "";
			switch (_deviceData.IdType)
			{
			case "Cert":
				text3 = "{CertificateRootPath}\\{AuthenticationnCertificateName}\\{_deviceData.eid}\\{_deviceData.Cert}";
				password = _deviceData.CertPassword;
				break;
			case "User":
				text = _deviceData.User;
				text2 = _deviceData.Password;
				break;
			}
			string text4 = HttpUtility.UrlDecode(_deviceData.server);
			string pFXFileName = GetPFXFileName(text4);
			CertificateIdentifier applicationCertificate = ((!File.Exists(pFXFileName)) ? new CertificateIdentifier
			{
				StoreType = "Directory",
				StorePath = "%CommonApplicationData%\\OPC Foundation\\CertificateStores\\MachineDefault",
				SubjectName = "DIAEnergie Client"
			} : new CertificateIdentifier(new X509Certificate2(pFXFileName, "", X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable)));
			CertificateValidator val = new CertificateValidator();
			object obj = _003C_003Ec._003C_003E9__19_0;
			if (obj == null)
			{
				CertificateValidationEventHandler val2 = delegate(CertificateValidator sender, CertificateValidationEventArgs eventArgs)
				{
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					if (ServiceResult.IsGood(eventArgs.Error))
					{
						eventArgs.Accept = true;
					}
					else
					{
						StatusCode statusCode = eventArgs.Error.StatusCode;
						if (((StatusCode)(ref statusCode)).Code != 2149187584u)
						{
							throw new Exception($"Failed to validate certificate with error code {eventArgs.Error.Code}: {eventArgs.Error.AdditionalInfo}");
						}
						eventArgs.Accept = true;
					}
				};
				_003C_003Ec._003C_003E9__19_0 = val2;
				obj = (object)val2;
			}
			val.CertificateValidation += (CertificateValidationEventHandler)obj;
			ApplicationConfiguration val3 = new ApplicationConfiguration();
			val3.ApplicationName = "DIAEnergie";
			val3.ApplicationUri = Utils.Format("urn:{0}:DIAEnergie", new object[1] { Dns.GetHostName() });
			val3.ApplicationType = (ApplicationType)1;
			val3.SecurityConfiguration = new SecurityConfiguration
			{
				ApplicationCertificate = applicationCertificate,
				TrustedIssuerCertificates = new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = "%CommonApplicationData%\\OPC Foundation\\CertificateStores\\UA Certificate Authorities"
				},
				TrustedPeerCertificates = new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = "%CommonApplicationData%\\OPC Foundation\\CertificateStores\\UA Applications"
				},
				RejectedCertificateStore = (CertificateStoreIdentifier)new CertificateTrustList
				{
					StoreType = "Directory",
					StorePath = "%CommonApplicationData%\\OPC Foundation\\CertificateStores\\RejectedCertificates"
				},
				AutoAcceptUntrustedCertificates = true,
				AddAppCertToTrustedStore = true
			};
			val3.TransportConfigurations = new TransportConfigurationCollection();
			val3.TransportQuotas = new TransportQuotas
			{
				OperationTimeout = 120000,
				MaxStringLength = 1048576,
				MaxByteStringLength = 4194304,
				MaxArrayLength = 65535,
				MaxMessageSize = 4194304,
				MaxBufferSize = 65535,
				ChannelLifetime = 120000,
				SecurityTokenLifetime = 3600000
			};
			val3.ClientConfiguration = new ClientConfiguration
			{
				DefaultSessionTimeout = 60000,
				MinSubscriptionLifetime = 10000
			};
			val3.TraceConfiguration = new TraceConfiguration
			{
				OutputFilePath = "%CommonApplicationData%\\OPC Foundation\\Logs\\DIAEnergieClient.log.txt"
			};
			ApplicationConfiguration val4 = val3;
			val4.Validate((ApplicationType)1);
			if (val4.SecurityConfiguration.AutoAcceptUntrustedCertificates)
			{
				CertificateValidator certificateValidator = val4.CertificateValidator;
				object obj2 = _003C_003Ec._003C_003E9__19_1;
				if (obj2 == null)
				{
					CertificateValidationEventHandler val5 = delegate(CertificateValidator s, CertificateValidationEventArgs e)
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						e.Accept = e.Error.StatusCode == 2149187584u;
					};
					_003C_003Ec._003C_003E9__19_1 = val5;
					obj2 = (object)val5;
				}
				certificateValidator.CertificateValidation += (CertificateValidationEventHandler)obj2;
			}
			new ApplicationInstance
			{
				ApplicationName = "DIAEnergie",
				ApplicationType = (ApplicationType)1,
				ApplicationConfiguration = val4
			};
			string pattern = "(.+?)\\[(.+?)\\:(.+?)\\]\\[(.+?)\\]";
			MatchCollection matchCollection = Regex.Matches(text4, pattern);
			EndpointDescription val6 = null;
			if (matchCollection.Count > 0 && matchCollection[0].Groups.Count > 4)
			{
				val6 = SelectEndpoint(_deviceData.url, matchCollection[0].Groups[1].Value, matchCollection[0].Groups[2].Value, matchCollection[0].Groups[3].Value, matchCollection[0].Groups[4].Value, 15000);
			}
			else
			{
				strError = "ServerName can't match pattern." + text4;
				Common.writeLog("opcuaclient initial1", "ServerName can't match pattern." + text4);
				val6 = SelectEndpoint(_deviceData.url, useSecurity: false, 15000);
			}
			val6.EndpointUrl = val6.EndpointUrl.Replace("localhost", _deviceData.IP);
			val6.EndpointUrl = val6.EndpointUrl.Replace("127.0.0.1", _deviceData.IP);
			if (_deviceData.IdType == "User" && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				UserIdentity val7 = new UserIdentity(text, text2);
				session = Session.Create(val4, new ConfiguredEndpoint((ConfiguredEndpointCollection)null, val6, EndpointConfiguration.Create(val4)), false, "", 60000u, (IUserIdentity)(object)val7, (IList<string>)null);
			}
			else if (_deviceData.IdType == "Cert" && File.Exists(text3))
			{
				UserIdentity val7 = new UserIdentity(new X509Certificate2(text3, password, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable));
				session = Session.Create(val4, new ConfiguredEndpoint((ConfiguredEndpointCollection)null, val6, EndpointConfiguration.Create(val4)), false, "", 60000u, (IUserIdentity)(object)val7, (IList<string>)null);
			}
			else
			{
				UserIdentity val7 = new UserIdentity((UserIdentityToken)new AnonymousIdentityToken());
				session = Session.Create(val4, new ConfiguredEndpoint((ConfiguredEndpointCollection)null, val6, EndpointConfiguration.Create(val4)), false, "", 60000u, (IUserIdentity)(object)val7, (IList<string>)null);
			}
			result = true;
		}
		catch (Exception ex)
		{
			strError = ex.Message;
			Common.writeLog("initial1", ex.Message.ToString());
		}
		return result;
	}

	public static EndpointDescription SelectEndpoint(string discoveryUrl, bool useSecurity, int operationTimeout = -1)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		if (discoveryUrl.StartsWith("https") && !discoveryUrl.EndsWith("/discovery"))
		{
			discoveryUrl += "/discovery";
		}
		Uri uri = new Uri(discoveryUrl);
		EndpointConfiguration val = EndpointConfiguration.Create();
		if (operationTimeout > 0)
		{
			val.OperationTimeout = operationTimeout;
		}
		EndpointDescription val2 = null;
		DiscoveryClient val3 = DiscoveryClient.Create(uri, val);
		try
		{
			EndpointDescriptionCollection endpoints = val3.GetEndpoints((StringCollection)null);
			for (int i = 0; i < ((List<EndpointDescription>)(object)endpoints).Count; i++)
			{
				EndpointDescription val4 = ((List<EndpointDescription>)(object)endpoints)[i];
				if (!val4.EndpointUrl.StartsWith(uri.Scheme))
				{
					continue;
				}
				if (useSecurity)
				{
					if ((int)val4.SecurityMode == 1 || SecurityPolicies.GetDisplayName(val4.SecurityPolicyUri) == null)
					{
						continue;
					}
				}
				else if ((int)val4.SecurityMode != 1)
				{
					continue;
				}
				if (val2 == null)
				{
					val2 = val4;
				}
				if (val4.SecurityLevel > val2.SecurityLevel)
				{
					val2 = val4;
				}
			}
			if (val2 == null && ((List<EndpointDescription>)(object)endpoints).Count > 0)
			{
				val2 = ((List<EndpointDescription>)(object)endpoints)[0];
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return val2;
	}

	public DataValueCollection ReadAllValue(List<NodeId> nodeIdList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		ReadValueIdCollection val = new ReadValueIdCollection();
		foreach (NodeId nodeId in nodeIdList)
		{
			((List<ReadValueId>)(object)val).Add(new ReadValueId
			{
				NodeId = nodeId,
				AttributeId = 13u,
				IndexRange = null,
				DataEncoding = null
			});
		}
		return ReadAllValue(val);
	}

	private DataValueCollection ReadAllValue(ReadValueIdCollection nodeToRead)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		DataValueCollection val = new DataValueCollection();
		try
		{
			DiagnosticInfoCollection val2 = new DiagnosticInfoCollection();
			((SessionClient)session).Read((RequestHeader)null, 0.0, (TimestampsToReturn)2, nodeToRead, ref val, ref val2);
			ClientBase.ValidateResponse((IList)val, (IList)nodeToRead);
			ClientBase.ValidateDiagnosticInfos(val2, (IList)nodeToRead);
			for (int i = 0; i < ((List<DataValue>)(object)val).Count; i++)
			{
				if (StatusCode.IsGood(((List<DataValue>)(object)val)[i].StatusCode))
				{
					CheckNodeDataType(((object)((List<ReadValueId>)(object)nodeToRead)[i].NodeId).ToString(), ((List<DataValue>)(object)val)[i]);
				}
			}
		}
		catch (Exception)
		{
		}
		return val;
	}

	private void CheckNodeDataType(string nodeId, DataValue value)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!NodeDataType.ContainsKey(nodeId))
		{
			Variant wrappedValue = value.WrappedValue;
			BuiltInType builtInType = ((Variant)(ref wrappedValue)).TypeInfo.BuiltInType;
			wrappedValue = value.WrappedValue;
			Type systemType = TypeInfo.GetSystemType(builtInType, ((Variant)(ref wrappedValue)).TypeInfo.ValueRank);
			NodeDataType.Add(nodeId, systemType);
			if (systemType.ToString().IndexOf("[]") != -1 && !ArrayNode.Contains(nodeId))
			{
				ArrayNode.Add(nodeId);
			}
		}
	}
}
