namespace Skyline.DataMiner.SDM.Registration.UDAPI
{
	internal static class Routes
	{
		public const string Base = "sdm/registration";

		public static class V1
		{
			public const string Version = "v1";
			public const string Prefix = Base + "/" + Version;
			public const string Solutions = Prefix + "/solutions";
			public const string Models = Prefix + "/models";
		}
	}
}
