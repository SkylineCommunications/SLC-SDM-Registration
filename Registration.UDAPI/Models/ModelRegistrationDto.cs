namespace Skyline.DataMiner.SDM.Registration.UDAPI.Models
{
	internal class ModelRegistrationDto
	{
		/// <summary>
		/// Gets or sets the unique name of the model.
		/// </summary>
		/// <value>
		/// A string containing the unique identifier name for the model within the SDM framework.
		/// This name should be unique across all registered models.
		/// </value>
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the display name of the model.
		/// </summary>
		/// <value>
		/// A string containing the human-readable name displayed to users in the UI.
		/// </value>
		public string DisplayName { get; set; }

		/// <summary>
		/// Gets or sets the version of the model.
		/// </summary>
		/// <value>
		/// A string representing the version number of the model (e.g., "1.0.0").
		/// Used for version tracking and compatibility checks.
		/// </value>
		public string Version { get; set; }

		/// <summary>
		/// Gets or sets the name of the automation script associated with the model.
		/// This script should be able to do CRUD operation on a model.
		/// </summary>
		/// <value>
		/// The name of the automation script that handles Create, Read, Update, and Delete operations for this model.
		/// </value>
		public string ApiScriptName { get; set; }

		/// <summary>
		/// Gets or sets the CRUD API endpoint for the model.
		/// </summary>
		/// <value>
		/// The URL or path to the API endpoint that handles CRUD operations for this model.
		/// </value>
		public string ApiEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the model's visualization.
		/// </summary>
		/// <value>
		/// The URL or path to the endpoint that displays or retrieves the model's visual representation.
		/// </value>
		public string VisualizationEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the creation of the model's visualization.
		/// </summary>
		/// <value>
		/// The URL or path to the endpoint used when creating a new visualization for the model.
		/// </value>
		public string VisualizationCreateEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the update of the model's visualization.
		/// </summary>
		/// <value>
		/// The URL or path to the endpoint used when updating an existing visualization for the model.
		/// </value>
		public string VisualizationUpdateEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the endpoint for the deletion of the model's visualization.
		/// </summary>
		/// <value>
		/// The URL or path to the endpoint used when deleting the model's visualization.
		/// </value>
		public string VisualizationDeleteEndpoint { get; set; }

		/// <summary>
		/// Gets or sets the reference to the solution registration this model belongs to.
		/// </summary>
		/// <value>
		/// An <see cref="SdmObjectReference{T}"/> that links this model to its parent <see cref="SolutionRegistration"/>.
		/// This establishes the hierarchical relationship between models and solutions.
		/// </value>
		public SdmObjectReference<SolutionRegistration> Solution { get; set; }
	}

	internal static class ModelRegistrationDtoExtensions
	{
		public static ModelRegistrationDto ToDto(this ModelRegistration registration)
		{
			return new ModelRegistrationDto
			{
				Name = registration.Name,
				DisplayName = registration.DisplayName,
				Version = registration.Version,
				ApiScriptName = registration.ApiScriptName,
				ApiEndpoint = registration.ApiEndpoint,
				VisualizationEndpoint = registration.VisualizationEndpoint,
				VisualizationCreateEndpoint = registration.VisualizationCreateEndpoint,
				VisualizationUpdateEndpoint = registration.VisualizationUpdateEndpoint,
				VisualizationDeleteEndpoint = registration.VisualizationDeleteEndpoint,
				Solution = registration.Solution,
			};
		}
	}
}
