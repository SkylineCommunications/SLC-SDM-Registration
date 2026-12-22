namespace Skyline.DataMiner.SDM.Registration.UDAPI
{
	using Microsoft.Extensions.DependencyInjection;

	using Skyline.DataMiner.Automation;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit;

	internal static class ServicesExtensions
	{
		public static UserDefinedApiBuilder AddRepositories(this UserDefinedApiBuilder builder)
		{
			builder.ConfigureServices(services =>
			{
				services.AddScoped<SdmRegistrar>((sp) => sp.GetRequiredService<IAccessor<IEngine>>().Value.GetSdmRegistrar());
				services.AddScoped<ISolutionRepository>((sp) => sp.GetRequiredService<IAccessor<IEngine>>().Value.GetSdmRegistrar().Solutions);
				services.AddScoped<IModelRepository>((sp) => sp.GetRequiredService<IAccessor<IEngine>>().Value.GetSdmRegistrar().Models);
			});

			return builder;
		}
	}
}
