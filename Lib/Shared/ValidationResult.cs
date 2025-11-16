namespace Lib.Shared;

public record ValidationResult(string Message, int Code, string Field);

public class ValidationResultList
{
    private readonly Dictionary<int, string> _errors = new()
    {
        { 400001, "Entrada inválida" },
        { 400002, "Erro desconhecido" },
        { 422001, "Id do usuário não pode ser nulo."},
        { 422003, "Id de usuário inválido" },
        { 422004, "O usuário do pedido não foi encontrado." },
        { 422005, "O valor total do pedido não pode ser menor do que zero." },
        { 422006, "O nome do usuário não pode ser nulo ou vazio." },
        { 422007, "O nome não pode conter menos que 5 caracteres." },
        { 422008, "A senha não pode ser nula ou vazia." },
        { 422009, "A senha deve conter ao menos um caracter minusculo, um maiusculo, um especial, um numero e no minimo 8 digitos."},
        { 422010, "O email não pode ser nulo ou vazio." },
        { 422011, "O email tem que ser válido." },
        { 422012, "O email especificado já pertence a outro usuário." },
        { 404001, "Nenhum usuário foi encontrado com o email enviado." }
    };

    public List<ValidationResult> Validations { get; } = [];
    public bool IsValid => Validations.Count is 0;
    public int HttpStatusCode => GetValidationHttpStatusCode();
    public object Result {  get; internal set; }

    public void AddError(string field, int code, string? message = null)
    {
        if (message is null)
            if(_errors.TryGetValue(code,  out var error))
                message = error;
            else
            {
                message = _errors[400002];
                code = 400002;
            }

        var validation = new ValidationResult(message, code, field);
        
        Validations.Add(validation);
    }
    
    private int GetValidationHttpStatusCode()
    {
        if (Validations.Count == 0)
            return 200;

        var validationStatusCodes = Validations
            .Select(c => c.Code.ToString().Substring(0, 3))
            .Distinct()
            .ToArray();

        if (validationStatusCodes.Contains("404"))
            return 404;

        if (validationStatusCodes.Contains("400"))
            return 400;

        return Convert.ToInt32(validationStatusCodes.First());
    }

    public void SetResult(object result)
    {
        Result = result;
    }
}