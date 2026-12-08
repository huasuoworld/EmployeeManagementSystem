namespace EmployeeManagentSystem.tests
{
    using System.Security.Authentication;
    using System.Text.Json;
    using EmployeeManagentSystem.Middleware;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging.Abstractions;
    using Xunit;

    public class ApiExceptionHandlerTest
    {
        [Fact]
        public async Task Known_exceptions_return_safe_problem_details()
        {
            var cases = new (Exception Exception, int StatusCode, string Title)[]
            {
                (new ArgumentException("internal argument"), StatusCodes.Status400BadRequest, "Bad Request"),
                (new AuthenticationException("password must not be exposed"), StatusCodes.Status401Unauthorized, "Unauthorized"),
                (new UnauthorizedAccessException("private path"), StatusCodes.Status403Forbidden, "Forbidden"),
                (new FileNotFoundException("private file path"), StatusCodes.Status404NotFound, "Not Found"),
                (new InvalidOperationException("internal state"), StatusCodes.Status409Conflict, "Conflict")
            };

            var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
            foreach (var testCase in cases)
            {
                var context = new DefaultHttpContext();
                context.Response.Body = new MemoryStream();

                var handled = await handler.TryHandleAsync(
                    context,
                    testCase.Exception,
                    CancellationToken.None);

                Assert.True(handled);
                Assert.Equal(testCase.StatusCode, context.Response.StatusCode);
                Assert.StartsWith("application/problem+json", context.Response.ContentType);

                context.Response.Body.Position = 0;
                using var problem = await JsonDocument.ParseAsync(context.Response.Body);
                Assert.Equal(testCase.StatusCode, problem.RootElement.GetProperty("status").GetInt32());
                Assert.Equal(testCase.Title, problem.RootElement.GetProperty("title").GetString());
                Assert.DoesNotContain(
                    testCase.Exception.Message,
                    problem.RootElement.GetProperty("detail").GetString());
            }
        }

        [Fact]
        public async Task Unknown_exceptions_are_left_for_the_default_handler()
        {
            var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);
            var context = new DefaultHttpContext();

            var handled = await handler.TryHandleAsync(
                context,
                new Exception("internal error"),
                CancellationToken.None);

            Assert.False(handled);
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        }
    }
}
