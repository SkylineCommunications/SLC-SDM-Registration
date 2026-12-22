namespace Skyline.DataMiner.SDM.Registration.Install
{
	using System;
	using System.Collections.Generic;
	using System.IO;

	using Skyline.AppInstaller;
	using Skyline.AppInstaller.ContentParser;
	using Skyline.DataMiner.Net;
	using Skyline.DataMiner.Net.AppPackages;

	internal class UdapiInstaller
	{
		private readonly IConnection connection;
		private readonly AppInstallContext context;

		public UdapiInstaller(IConnection connection, AppInstallContext context)
		{
			this.connection = connection ?? throw new ArgumentNullException(nameof(connection));
			this.context = context ?? throw new ArgumentNullException(nameof(context));
		}

		public void Install(IEnumerable<ParsedAutomationScript> scripts)
		{
			if (scripts == null)
			{
				throw new ArgumentNullException(nameof(scripts));
			}

			var tempContentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
			var scriptsDirectory = Path.Combine(tempContentPath, "Scripts");
			try
			{
				Directory.CreateDirectory(scriptsDirectory);
				var scriptIndex = 0;
				foreach (var script in scripts)
				{
					var scriptPath = Path.Combine(scriptsDirectory, $"{scriptIndex++}.xml");
					File.WriteAllText(scriptPath, script.XmlContents);
				}

				var appDetailsPath = Path.Combine(context.AppContentPath, "AppDetails.json");
				if (File.Exists(appDetailsPath))
				{
					File.Copy(appDetailsPath, Path.Combine(tempContentPath, "AppDetails.json"));
				}

				var filteredContext = new AppInstallContext(tempContentPath, context.AppInfo);
				var installer = new AppInstaller(connection, filteredContext);
				installer.InstallAutomationScripts();
				installer.InvalidateScriptRunners();
			}
			finally
			{
				if (Directory.Exists(tempContentPath))
				{
					Directory.Delete(tempContentPath, recursive: true);
				}
			}
		}
	}
}
