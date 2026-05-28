var builder = WebApplication.CreateBuilder(args);

// 1. BẮT BUỘC: Đăng ký dịch vụ Controller vào hệ thống
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 2. BẮT BUỘC: Kích hoạt định tuyến để hệ thống tìm đến TransactionController
app.MapControllers();

app.Run();