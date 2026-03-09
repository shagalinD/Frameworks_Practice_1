using StudyTasksService.Middleware;
using StudyTasksService.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// Регистрируем репозиторий как синглтон
builder.Services.AddSingleton<ITaskRepository, TaskRepository>();

var app = builder.Build();

// Настраиваем конвейер обработки запросов
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

// Порядок middleware важен!
app.UseMiddleware<RequestLoggingMiddleware>();    // 1. Логирование
app.UseMiddleware<ExceptionHandlingMiddleware>(); // 2. Обработка ошибок
app.UseMiddleware<RequestTimingMiddleware>();     // 3. Измерение времени

app.UseHttpsRedirection();
app.MapControllers();

app.Run();