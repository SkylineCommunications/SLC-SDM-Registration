namespace Skyline.DataMiner.SDM.Registration.UDAPI.Controllers
{
	using System;
	using System.Linq;

	using Microsoft.Extensions.Logging;

	using Skyline.DataMiner.Net.Messages.SLDataGateway;
	using Skyline.DataMiner.SDM.Registration.UDAPI.Models;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit;

	[ApiController]
	[Route(Routes.V1.Solutions)]
	public class SolutionRegistrationController : ControllerBase
	{
		private readonly ISolutionRepository _repository;
		private readonly ILogger<SolutionRegistrationController> _logger;

		public SolutionRegistrationController(
			ISolutionRepository repository,
			ILogger<SolutionRegistrationController> logger)
		{
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		[HttpGet]
		[ProducesResponseType(typeof(SolutionRegistrationDto[]), 200)]
		[ProducesResponseType(typeof(ProblemDetails), 400)]
		[ProducesResponseType(typeof(ProblemDetails), 401)]
		[ProducesResponseType(typeof(ProblemDetails), 403)]
		[ProducesResponseType(typeof(ProblemDetails), 404)]
		[ProducesResponseType(typeof(ProblemDetails), 500)]
		public IApiResult Read()
		{
			var registrations = _repository.ReadPaged(new TRUEFilterElement<SolutionRegistration>(), 100);
			return Ok(registrations
				.SelectMany(page =>
					page.Select(registration => registration.ToDto()))
				.ToArray());
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(SolutionRegistrationDto), 200)]
		[ProducesResponseType(typeof(ProblemDetails), 400)]
		[ProducesResponseType(typeof(ProblemDetails), 401)]
		[ProducesResponseType(typeof(ProblemDetails), 403)]
		[ProducesResponseType(typeof(ProblemDetails), 404)]
		[ProducesResponseType(typeof(ProblemDetails), 500)]
		public IApiResult ReadById(string id)
		{
			var registration = _repository.Read(SolutionRegistrationExposers.ID.Equal(id)).FirstOrDefault();
			if (registration is null)
			{
				return NotFound(new ProblemDetails
				{
					title = "Solution registration not found",
					status = 404,
					detail = $"No solution registration found with ID '{id}'.",
					instance = $"/{Request.Route}",
				});
			}

			return Ok(registration.ToDto());
		}
	}
}
