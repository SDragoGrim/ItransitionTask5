namespace ItransitionTask5.Server.Classes.Responses;

public record LoginResponse(
    string Token,
    string Email,
    string Fio
);
