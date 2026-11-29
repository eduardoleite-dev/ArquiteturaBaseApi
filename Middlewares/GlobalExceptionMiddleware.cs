using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ArquiteturaBaseApi.Common.Exceptions;

namespace ArquiteturaBaseApi.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exceção capturada no middleware global: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, detail) = exception switch
        {
            AppException appEx => (appEx.StatusCode, appEx.Message),
            FormatException => (StatusCodes.Status400BadRequest, "O formato do identificador informado é inválido."),
            MongoDuplicateKeyException => (StatusCodes.Status409Conflict, "Já existe um registro cadastrado com estas informações."),
            _ => (StatusCodes.Status500InternalServerError, "Ocorreu um erro inesperado. Tente novamente mais tarde.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = GetTitleForStatusCode(statusCode),
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static string GetTitleForStatusCode(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Requisição Inválida",
        StatusCodes.Status401Unauthorized => "Não Autorizado",
        StatusCodes.Status403Forbidden => "Acesso Proibido",
        StatusCodes.Status404NotFound => "Recurso Não Encontrado",
        StatusCodes.Status409Conflict => "Conflito de Dados",
        StatusCodes.Status422UnprocessableEntity => "Entidade Não Processável",
        StatusCodes.Status429TooManyRequests => "Muitas Requisições",
        StatusCodes.Status500InternalServerError => "Erro Interno do Servidor",
        _ => "Erro na Requisição"
    };
}
