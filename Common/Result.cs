namespace Backend.Common;

// Tipos de error que puede devolver un servicio
public enum ResultError
{
    None,
    NotFound,   // 404: no existe
    Conflict,   // 409: dato repetido o con registros relacionados
    Invalid,    // 400: regla de negocio no cumplida
}

// Resultado de una operación del servicio: el valor o el error con su mensaje
public record Result<T>(T? Value, ResultError Error = ResultError.None, string? Message = null)
{
    public bool IsSuccess => Error == ResultError.None;

    public static Result<T> Ok(T value) => new(value);
    public static Result<T> NotFound(string message) => new(default, ResultError.NotFound, message);
    public static Result<T> Conflict(string message) => new(default, ResultError.Conflict, message);
    public static Result<T> Invalid(string message) => new(default, ResultError.Invalid, message);
}
