using Core.Net9.Converters;
using Core.Net9.Installers;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using Minio;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Globalization;
using System.Text;
using System.Text.Json;
try
{
    var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// ============================================================================
// 1. CORE SERVICES & CONFIGURATION
// ============================================================================

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

// --- 1.1 Server Limits ---
const long maxRequestBodySize = 52428800; // 50MB
builder.Services.Configure<IISServerOptions>(options => options.MaxRequestBodySize = maxRequestBodySize);
builder.Services.Configure<KestrelServerOptions>(options => options.Limits.MaxRequestBodySize = maxRequestBodySize);
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = maxRequestBodySize);

builder.Services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });

// --- 1.2 MongoDB ---
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var connectionString = configuration["DbSettings:ConnectionString"];
    var databaseName = configuration["DbSettings:DatabaseName"];

    if (string.IsNullOrEmpty(connectionString) || string.IsNullOrEmpty(databaseName))
        throw new InvalidOperationException("⚠️ Chưa cấu hình DbSettings trong appsettings.json!");

    var client = new MongoClient(connectionString);
    return client.GetDatabase(databaseName);
});

// --- 1.3 MinIO ---
var minioSection = configuration.GetSection("MinioSettings");
builder.Services.AddMinio(configureClient =>
{
    configureClient.WithEndpoint(minioSection["End_Point"] ?? "localhost:9000")
                   .WithCredentials(minioSection["Access_Key"], minioSection["Secret_Key"]);

    if (minioSection.GetValue<bool>("UseSSL")) configureClient.WithSSL();
});

// --- 1.4 Installers ---
builder.Services.InstallServicesInAssembly(configuration);

// ============================================================================
// 2. WEB FRAMEWORK CONFIGURATION
// ============================================================================

// --- 2.1 Controllers ---
builder.Services.AddControllers(options =>
{
    options.AllowEmptyInputInBodyModelBinding = true;
})
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
        options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
        options.SerializerSettings.Converters.Add(new TimeConvertExtension());
    });

// --- 2.2 FluentValidation ---
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// --- 2.3 Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Core.Net9 API", Version = "v1" });
});

// --- 2.4 CORS ---
var allowedOrigins = configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", b => b
        .WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
    );
});

// ============================================================================
// 3. BUILD APP
// ============================================================================
var app = builder.Build();

// ============================================================================
// 4. AUTO GENERATE POSTMAN COLLECTION (CHECK CHANGES ONLY)
// ============================================================================
app.Lifetime.ApplicationStarted.Register(async () =>
{
    var appUrl = app.Urls.FirstOrDefault() ?? "https://localhost:5001";
    string swaggerUrl = $"{appUrl.TrimEnd('/')}/swagger/v1/swagger.json";
    string outputPath = Path.Combine(
        Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.FullName ?? AppContext.BaseDirectory,
        "Core.Net9.postman_collection.json"
    );

    try
    {
        await Task.Delay(3000); // Đợi Server ổn định
        using var http = new HttpClient();
        using var handler = new HttpClientHandler { ServerCertificateCustomValidationCallback = (m, c, ch, e) => true };
        using var client = new HttpClient(handler);

        // 1. Lấy nội dung Swagger mới nhất từ API
        string swaggerJson = "";
        try
        {
            swaggerJson = await client.GetStringAsync(swaggerUrl);
        }
        catch
        {
            Console.WriteLine("⚠️ Không thể kết nối tới Swagger endpoint.");
            return;
        }

        using var doc = JsonDocument.Parse(swaggerJson);
        var root = doc.RootElement;
        var paths = root.GetProperty("paths");
        var schemas = root.TryGetProperty("components", out var comps) && comps.TryGetProperty("schemas", out var sc) ? sc : default;

        var grouped = new Dictionary<string, List<object>>();

        foreach (var pathItem in paths.EnumerateObject())
        {
            string path = pathItem.Name;
            foreach (var methodItem in pathItem.Value.EnumerateObject())
            {
                string method = methodItem.Name.ToUpper();
                var api = methodItem.Value;
                string controller = api.TryGetProperty("tags", out var tags) ? tags[0].GetString() ?? "Other" : "Other";
                string summary = api.TryGetProperty("summary", out var s) ? s.GetString() ?? path : path;

                string rawBody = "";
                if (api.TryGetProperty("requestBody", out var bodyJson)
                    && bodyJson.TryGetProperty("content", out var content)
                    && content.TryGetProperty("application/json", out var jsonBody)
                    && jsonBody.TryGetProperty("schema", out var schema))
                {
                    rawBody = GenerateExampleFromSchema(schema, schemas);
                }

                var item = new
                {
                    name = $"{method} {summary}",
                    request = new
                    {
                        method,
                        header = new object[] { new { key = "Content-Type", value = "application/json" } },
                        url = new { raw = $"{{{{baseUrl}}}}{path}", host = new[] { "{{baseUrl}}" }, path = path.Trim('/').Split('/') },
                        body = string.IsNullOrEmpty(rawBody) ? null : new { mode = "raw", raw = rawBody, options = new { raw = new { language = "json" } } },
                        description = summary
                    },
                    response = new object[] { }
                };

                if (!grouped.ContainsKey(controller)) grouped[controller] = new List<object>();
                grouped[controller].Add(item);
            }
        }

        var postmanCollection = new
        {
            info = new { name = "Core.Net9 API", schema = "https://schema.getpostman.com/json/collection/v2.1.0/collection.json" },
            item = grouped.Select(g => new { name = g.Key, item = g.Value })
        };

        // 2. Tạo nội dung JSON mới (Trong Memory)
        var newJsonContent = System.Text.Json.JsonSerializer.Serialize(postmanCollection, new JsonSerializerOptions { WriteIndented = true });

        // 3. Kiểm tra sự thay đổi
        bool shouldUpdate = true;
        if (File.Exists(outputPath))
        {
            var currentContent = await File.ReadAllTextAsync(outputPath, Encoding.UTF8);
            // Nếu nội dung file cũ giống hệt nội dung mới -> Không làm gì cả
            if (string.Equals(currentContent, newJsonContent, StringComparison.Ordinal))
            {
                shouldUpdate = false;
                Console.WriteLine("API không thay đổi -> Bỏ qua cập nhật Postman.");
            }
        }

        // 4. Ghi file nếu có thay đổi
        if (shouldUpdate)
        {
            await File.WriteAllTextAsync(outputPath, newJsonContent, Encoding.UTF8);
            Console.WriteLine($"API có thay đổi -> Đã cập nhật file Postman: {outputPath}");
        }
    }
    catch (Exception ex) { Console.WriteLine($"Postman Gen Error: {ex.Message}"); }

    string GenerateExampleFromSchema(JsonElement schema, JsonElement? allSchemas)
    {
        try
        {
            if (schema.TryGetProperty("$ref", out var refVal))
            {
                string schemaName = refVal.GetString()?.Split('/').Last() ?? "";
                if (allSchemas.HasValue && allSchemas.Value.TryGetProperty(schemaName, out var subSchema)) return GenerateExampleFromSchema(subSchema, allSchemas);
            }
            if (schema.TryGetProperty("properties", out var props))
            {
                var dict = new Dictionary<string, object>();
                foreach (var prop in props.EnumerateObject())
                {
                    dict[prop.Name] = prop.Value.TryGetProperty("type", out var type) ? type.GetString() switch { "string" => "string", "integer" => 0, "number" => 0.0, "boolean" => false, "array" => new object[] { }, "object" => new { }, _ => "" } : "";
                }
                return System.Text.Json.JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
            }
            return "{}";
        }
        catch { return "{}"; }
    }
});

// ============================================================================
// 5. MIDDLEWARE PIPELINE
// ============================================================================

app.Use(async (context, next) =>
{
    var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
    culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
    CultureInfo.CurrentCulture = culture;
    CultureInfo.CurrentUICulture = culture;
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Core V1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles();

var filesPath = Path.Combine(app.Environment.ContentRootPath, "Files");
if (!Directory.Exists(filesPath)) Directory.CreateDirectory(filesPath);
app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(filesPath),
    RequestPath = "/files",
    EnableDirectoryBrowsing = true
});

app.UseCors("CorsPolicy");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
}
catch (Exception ex)
{
    // KHI CÓ LỖI, NÓ SẼ DỪNG Ở ĐÂY VÀ HIỆN RA MÀN HÌNH
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("❌ ỨNG DỤNG BỊ CRASH KHI KHỞI ĐỘNG:");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine(ex.ToString());
    Console.WriteLine("--------------------------------------------------");
    Console.ResetColor();

    Console.WriteLine("Nhấn phím bất kỳ để thoát...");
    Console.ReadKey(); // Giữ màn hình lại để đọc lỗi
}