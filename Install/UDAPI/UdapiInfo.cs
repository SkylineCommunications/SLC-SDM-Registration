namespace Skyline.DataMiner.SDM.Registration.Install.UDAPI
{
	using System;

	internal class UdapiInfo
	{
		public string ToolkitVersion { get; set; }

		public string ScriptName { get; set; }

		public RouteInfo[] Routes { get; set; } = Array.Empty<RouteInfo>();
	}
}
