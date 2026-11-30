namespace Portfolio.Api.Features.ExamResults;

public static class ExamResultsModule
{
    public static IServiceCollection AddExamResultsFeature(this IServiceCollection services)
    {
        services.AddScoped<IExamResultService, ExamResultService>();
        services.AddScoped<ITeacherStudentService, TeacherStudentService>();
        services.AddHttpClient<IEnemQuestionsClient, EnemQuestionsClient>(client =>
        {
            // Antes: client.BaseAddress = new Uri("https://api.enem.dev/v1/");
            // Agora usa o fork enem-api-ia (github.com/RodrigoRLS2/enem-api-ia), compatível com a
            // api.enem.dev: mesmas rotas, dados e erros; só acrescenta `resolucao` e `subtopicos`.
            client.BaseAddress = new Uri("https://enem-api-ia.vercel.app/v1/");
            client.Timeout = TimeSpan.FromSeconds(15);
        });
        return services;
    }
}
