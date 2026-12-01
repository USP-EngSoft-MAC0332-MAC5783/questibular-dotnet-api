namespace Portfolio.Api.Features.Exams.Contracts;

public record ExamResultQuestionDto(
    string Title,
    int Index,
    string? Discipline,
    string? Language,
    int Year,
    string Context,
    IEnumerable<string> Files,
    string CorrectAlternative,
    string? SelectedAlternative, // Pode ser nulo se o aluno não respondeu
    bool IsCorrect,
    string AlternativesIntroduction,
    IEnumerable<AlternativeDto> Alternatives,
    // Resolução gerada por IA (fork enem-api-ia), repassada sem alteração para a tela de revisão.
    // Opcional e no final para não quebrar quem já cria este DTO sem ela.
    string? Resolucao = null,
    // Subtópicos da questão (fork enem-api-ia), usados no índice de dificuldades do "Meu desempenho".
    IEnumerable<string>? Subtopicos = null);