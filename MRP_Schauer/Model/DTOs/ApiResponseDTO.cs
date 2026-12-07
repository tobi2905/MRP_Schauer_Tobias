namespace MRP_Schauer.Model.DTOs;

public sealed class ApiResponseDTO
{
    public int Status{get;set;}
    public bool IsSuccess{get;set;}
    public string ErrorMessage{get;set;}
    public object? Content { get; set; }
    public ApiResponseDTO(int status, bool isSuccess, string errorMessage, object content)
    {
        Status = status;
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        Content = content;
    }
}