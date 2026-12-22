namespace Skyline.DataMiner.SDM.Registration.Install.DOM.Registration
{
	using System;
	using System.Collections.Generic;

	using Shared;

	using Skyline.DataMiner.Net;

	internal class RegistrationInstaller : BaseMigrator
	{
		public RegistrationInstaller(IConnection connection, Action<string> logMethod = null)
			: base(
				  connection,
				  ModelRegistrationDomMapper.ModuleId,
				  new Dictionary<SdmVersion, DomMigration>
				  {
					  [new SdmVersion(1, 0, 1)] = new Registration_V1_0_1(connection, logMethod),
					  [new SdmVersion(1, 0, 2)] = new Registration_V1_0_2(connection, logMethod),
					  [new SdmVersion(1, 0, 3)] = new Registration_V1_0_3(connection, logMethod),
					  [new SdmVersion(2, 0, 0, null, "rc1")] = new Registration_V2_0_0_rc1(connection, logMethod),
					  [new SdmVersion(2, 0, 0)] = new Registration_V2_0_0(connection, logMethod),
					  [new SdmVersion(2, 0, 1)] = new Registration_V2_0_1(connection, logMethod),
					  [new SdmVersion(2, 0, 2)] = new Registration_V2_0_2(connection, logMethod),
					  [new SdmVersion(2, 0, 3)] = new Registration_V2_0_3(connection, logMethod),
					  [new SdmVersion(2, 0, 4)] = new Registration_V2_0_4(connection, logMethod),
					  [new SdmVersion(2, 0, 5)] = new Registration_V2_0_5(connection, logMethod),
					  [new SdmVersion(2, 1, 0)] = new Registration_V2_1_0(connection, logMethod),
					  [new SdmVersion(2, 1, 1)] = new Registration_V2_1_1(connection, logMethod),
					  [new SdmVersion(2, 1, 2)] = new Registration_V2_1_2(connection, logMethod),
					  [new SdmVersion(2, 1, 3)] = new Registration_V2_1_3(connection, logMethod),
					  [new SdmVersion(2, 2, 0)] = new Registration_V2_2_0(connection, logMethod),
					  [new SdmVersion(2, 3, 0)] = new Registration_V2_3_0(connection, logMethod),
				  },
				  logMethod)
		{
		}
	}
}
