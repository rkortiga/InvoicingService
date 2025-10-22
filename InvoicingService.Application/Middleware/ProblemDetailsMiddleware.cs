using InvoicingService.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace InvoicingService.Application.Middleware
{
	public class ProblemDetailsMiddleware
	{
		private readonly ILogger<ProblemDetailsMiddleware> _logger;
		private readonly RequestDelegate _next;

		public ProblemDetailsMiddleware(RequestDelegate next, ILogger<ProblemDetailsMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task Invoke(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (ArgumentException ex)
			{
				await WriteProblem(context, StatusCodes.Status422UnprocessableEntity, "ValidationError", ex.Message);
			}
			catch (ConflictException ex)
			{
				await WriteProblem(context, StatusCodes.Status409Conflict, "Conflict", ex.Message);
			}
			catch (DeleteRestrictedException ex)
			{
				await WriteProblem(context, StatusCodes.Status409Conflict, "DeleteRestricted", ex.Message);
			}
			catch (KeyNotFoundException ex)
			{
				await WriteProblem(context, StatusCodes.Status404NotFound, "NotFound", ex.Message);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unhandled error");
				await WriteProblem(context, StatusCodes.Status500InternalServerError, "ServerError",
					"An unexpected error occurred.");
			}
		}

		private static Task WriteProblem(HttpContext context, int status, string type, string detail)
		{
			var problem = new ProblemDetails
			{
				Status = status,
				Title = type,
				Detail = detail,
				Instance = context.TraceIdentifier
			};
			context.Response.StatusCode = status;
			context.Response.ContentType = "application/problem+json";
			var json = JsonSerializer.Serialize(problem);
			return context.Response.WriteAsync(json);
		}
	}
}
