var builder = WebApplication.CreateBuilder(args);

// 添加控制器服务
builder.Services.AddControllers();

// 添加 Swagger/OpenAPI 支持
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 注册 Oracle 数据库连接服务（单例）
builder.Services.AddSingleton<OracleDb>();

// 注册自定义的 Repository（作用域服务，每次请求创建一个新实例）
builder.Services.AddScoped<ActivityParticipationRepository>();
builder.Services.AddScoped<ActivityRepository>();
builder.Services.AddScoped<MedicalRepository>();

var app = builder.Build();

// 开发环境启用 Swagger 文档 UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 启用 HTTPS 重定向
app.UseHttpsRedirection();

// 启用授权中间件（如无特殊配置可保留）
app.UseAuthorization();

// 映射控制器路由
app.MapControllers();

// 启动应用
app.Run();
