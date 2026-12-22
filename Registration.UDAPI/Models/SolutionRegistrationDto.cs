namespace Skyline.DataMiner.SDM.Registration.UDAPI.Models
{
	using System.Collections.Generic;

	internal class SolutionRegistrationDto
	{
		/// <summary>
		/// Gets or sets the unique identifier of the solution.
		/// </summary>
		/// <value>
		/// The solution's unique identifier used for internal reference and tracking.
		/// </value>
		public string ID { get; set; }

		/// <summary>
		/// Gets or sets the display name of the solution.
		/// </summary>
		/// <value>
		/// The human-readable name of the solution shown in the user interface.
		/// </value>
		public string DisplayName { get; set; }

		/// <summary>
		/// Gets or sets the version of the solution.
		/// </summary>
		/// <value>
		/// The version string of the solution (e.g., "1.0.0").
		/// </value>
		public string Version { get; set; }

		/// <summary>
		/// Gets or sets the name of the default CRUD script associated with the solution.
		/// </summary>
		/// <value>
		/// The script name used for Create, Read, Update, and Delete operations.
		/// </value>
		public string DefaultApiScriptName { get; set; }

		/// <summary>
		/// Gets or sets the default CRUD API endpoint for the solution.
		/// </summary>
		/// <value>
		/// The base API endpoint URL for CRUD operations on this solution.
		/// </value>
		public string DefaultApiEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the solution's visualization.
		/// </summary>
		/// <value>
		/// The URL endpoint for accessing the solution's visualization interface.
		/// </value>
		public string VisualizationEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the creation of the solution's visualization.
		/// </summary>
		/// <value>
		/// The URL endpoint specifically for creating new visualization instances.
		/// </value>
		public string VisualizationCreateEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the update of the solution's visualization.
		/// </summary>
		/// <value>
		/// The URL endpoint specifically for updating existing visualization instances.
		/// </value>
		public string VisualizationUpdateEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the deletion of the solution's visualization.
		/// </summary>
		/// <value>
		/// The URL endpoint specifically for deleting visualization instances.
		/// </value>
		public string VisualizationDeleteEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the name of the script used to uninstall the solution.
		/// </summary>
		/// <value>
		/// The script name that handles the uninstallation process for this solution.
		/// </value>
		public string UninstallScript { get; set; }

		/// <summary>
		/// Gets or sets the collection of model registrations associated with this solution.
		/// </summary>
		/// <value>
		/// A read-only collection of references to <see cref="ModelRegistration"/> objects
		/// that are registered as part of this solution. This collection is initialized
		/// as an empty list and populated internally.
		/// </value>
		public IReadOnlyCollection<SdmObjectReference<ModelRegistration>> Models { get; internal set; } = new List<SdmObjectReference<ModelRegistration>>();
	}

	internal static class SolutionRegistrationDtoExtensions
	{
		public static SolutionRegistrationDto ToDto(this SolutionRegistration registration)
		{
			return new SolutionRegistrationDto
			{
				ID = registration.ID,
				DisplayName = registration.DisplayName,
				Version = registration.Version,
				DefaultApiScriptName = registration.DefaultApiScriptName,
				DefaultApiEndpoint = registration.DefaultApiEndpoint,
				VisualizationEndpoint = registration.VisualizationEndpoint,
				VisualizationCreateEndpoint = registration.VisualizationCreateEndpoint,
				VisualizationUpdateEndpoint = registration.VisualizationUpdateEndpoint,
				VisualizationDeleteEndpoint = registration.VisualizationDeleteEndpoint,
				UninstallScript = registration.UninstallScript,
				Models = new List<SdmObjectReference<ModelRegistration>>(registration.Models),
			};
		}
	}
}
