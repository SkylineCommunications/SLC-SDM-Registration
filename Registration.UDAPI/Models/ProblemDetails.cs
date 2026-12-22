#pragma warning disable IDE1006 // Naming Styles
#pragma warning disable SA1300 // Element should begin with upper-case letter
namespace Skyline.DataMiner.SDM.Registration.UDAPI.Models
{
	/// <summary>
	/// Represents a machine-readable format for specifying errors in HTTP API responses based on https://tools.ietf.org/html/rfc7807.
	/// </summary>
	internal class ProblemDetails
	{
		public string type { get; set; }

		public string title { get; set; }

		public int? status { get; set; }

		public string detail { get; set; }

		public string instance { get; set; }
	}
}

#pragma warning restore SA1300 // Element should begin with upper-case letter
#pragma warning restore IDE1006 // Naming Styles