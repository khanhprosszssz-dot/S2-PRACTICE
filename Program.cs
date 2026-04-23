var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// =======================
// 1. Trang chủ
// =======================
app.MapGet("/", () => "Xin chào ASP.NET Core");

// =======================
// 2. Thông tin Request
// =======================
app.MapGet("/info", (HttpContext context) =>
{
    var method = context.Request.Method;
    var path = context.Request.Path;

    return $"Method: {method} - Path: {path}";
});

// =======================
// 3. Header Request
// =======================
app.MapGet("/header", (HttpContext context) =>
{
    var headers = context.Request.Headers;

    string result = "";
    foreach (var h in headers)
    {
        result += $"{h.Key}: {h.Value}\n";
    }

    return result;
});

// =======================
// 4. Response Header
// =======================
app.MapGet("/set-header", (HttpContext context) =>
{
    context.Response.Headers.Add("MyHeader", "HelloHeader");
    return "Đã thêm header!";
});

// =======================
// 5. Status Code
// =======================
app.MapGet("/status", (HttpContext context) =>
{
    context.Response.StatusCode = 404;
    return "Không tìm thấy!";
});

// =======================
// 6. Query String
// =======================
app.MapGet("/hello", (HttpContext context) =>
{
    var name = context.Request.Query["name"];
    return $"Hello {name}";
});

// =======================
// 7. GET
// =======================
app.MapGet("/product", () =>
{
    return "Danh sách sản phẩm";
});

// =======================
// 8. GET có ID
// =======================
app.MapGet("/product/{id}", (int id) =>
{
    return $"Product ID: {id}";
});

// =======================
// 9. POST
// =======================
app.MapPost("/product", () =>
{
    return "Đã thêm sản phẩm!";
});

app.Run();