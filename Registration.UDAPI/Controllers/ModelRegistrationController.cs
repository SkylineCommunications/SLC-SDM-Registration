namespace Skyline.DataMiner.SDM.Registration.UDAPI.Controllers
{
	using System;
	using System.Linq;

	using Microsoft.Extensions.Logging;

	using Skyline.DataMiner.Net.Messages.SLDataGateway;
	using Skyline.DataMiner.SDM.Registration.UDAPI.Models;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit;

	[ApiController]
	[Route(Routes.V1.Models)]
	public class ModelRegistrationController : ControllerBase
	{
		private readonly IModelRepository _repository;
		private readonly ILogger<ModelRegistrationController> _logger;

		public ModelRegistrationController(
			IModelRepository repository,
			ILogger<ModelRegistrationController> logger)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		[HttpGet]
		[ProducesResponseType(typeof(ModelRegistrationDto[]), 200)]
		[ProducesResponseType(typeof(ProblemDetails), 400)]
		[ProducesResponseType(typeof(ProblemDetails), 401)]
		[ProducesResponseType(typeof(ProblemDetails), 403)]
		[ProducesResponseType(typeof(ProblemDetails), 404)]
		[ProducesResponseType(typeof(ProblemDetails), 500)]
		public IApiResult Read()
		{
			var registrations = _repository.ReadPaged(new TRUEFilterElement<ModelRegistration>(), 100);
			return Ok(registrations
				.SelectMany(page =>
					page.Select(registration => registration.ToDto()))
				.ToArray());
		}

		[HttpGet("{name}")]
		[ProducesResponseType(typeof(ModelRegistrationDto), 200)]
		[ProducesResponseType(typeof(ProblemDetails), 400)]
		[ProducesResponseType(typeof(ProblemDetails), 401)]
		[ProducesResponseType(typeof(ProblemDetails), 403)]
		[ProducesResponseType(typeof(ProblemDetails), 404)]
		[ProducesResponseType(typeof(ProblemDetails), 500)]
		public IApiResult ReadByName(string name)
		{
			var registration = _repository.Read(ModelRegistrationExposers.Name.Equal(name)).FirstOrDefault();
			if (registration is null)
			{
				return NotFound(new ProblemDetails
				{
					title = "Model registration not found",
					status = 404,
					detail = $"No model registration found with name '{name}'.",
					instance = $"/{Request.Route}",
				});
			}

			return Ok(registration.ToDto());
		}
	}
}
