using NonogramGenerator.Domain.Nonogram.Services;
using NonogramGenerator.Infrastructure.Nonogram;
using NonogramGenerator.Application.Nonogram.Services;
using Microsoft.OpenApi.Models;

namespace NonogramGenerator;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Nonogram Generator API",
                Version = "v1",
                Description = "API for generating nonogram puzzles from images"
            });
            // Add support for file upload in Swagger
            c.OperationFilter<FileUploadOperationFilter>();
        });
        builder.Services.AddScoped<INonogramGenerator, ImageSharpNonogramGenerator>();
        builder.Services.AddScoped<INonogramRenderingService, ImageSharpNonogramRenderingService>();

        var app = builder.Build();

        // Enable Swagger in all environments for debugging
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Nonogram Generator API V1");
            c.RoutePrefix = "swagger";
        });

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}

// Custom operation filter for file uploads
public class FileUploadOperationFilter : Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter
{
    public void Apply(OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    {
        if (operation is null)
            return;

        if (context is null)
            return;

        var fileParameters = context.MethodInfo.GetParameters()
            .Where(p => p.ParameterType == typeof(IFormFile))
            .ToList();

        if (!fileParameters.Any())
            return;

        operation.RequestBody = new OpenApiRequestBody
        {
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Properties = context.MethodInfo.GetParameters().ToDictionary(
                            p => p.Name ?? "unknown",
                            p => p.ParameterType == typeof(IFormFile)
                                ? new OpenApiSchema { Type = "string", Format = "binary" }
                                : new OpenApiSchema { Type = "integer" }),
                        Required = new HashSet<string>(context.MethodInfo.GetParameters()
                            .Where(p => !p.IsOptional)
                            .Select(p => p.Name ?? "unknown"))
                    }
                }
            }
        };
    }


    //public void Apply(OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    //{
    //    if (operation is null)
    //        return;

    //    if (context is null)
    //        return;

    //    if (!HaveParameters(context))
    //        return;

    //    operation.RequestBody = new OpenApiRequestBody
    //    {
    //        Content = new Dictionary<string, OpenApiMediaType>
    //        {
    //            ["multipart/form-data"] = new OpenApiMediaType
    //            {
    //                Schema = new OpenApiSchema
    //                {
    //                    Type = "object",
    //                    Properties = GetParameterSchemas(context),
    //                    Required = GetRequiredParameters(context)
    //                }
    //            }
    //        }
    //    };
    //}

    //private bool HaveParameters(Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context) => context.MethodInfo.GetParameters()
    //    .Where(p => p.ParameterType == typeof(IFormFile))
    //    .ToList().Any();

    //private IDictionary<string, OpenApiSchema> GetParameterSchemas(Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    //{
    //    return context.MethodInfo.GetParameters().ToDictionary(
    //        p => p.Name ?? "unknown",
    //        p => p.ParameterType == typeof(IFormFile)
    //            ? new OpenApiSchema { Type = "string", Format = "binary" }
    //            : new OpenApiSchema { Type = "integer" });
    //}

    //private ISet<string> GetRequiredParameters(Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    //{
    //    return new HashSet<string>(context.MethodInfo.GetParameters()
    //        .Where(p => !p.IsOptional)
    //        .Select(p => p.Name ?? "unknown"));
    //}
}