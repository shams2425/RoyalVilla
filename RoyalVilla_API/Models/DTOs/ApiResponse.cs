using System.Collections.Generic;

namespace RoyalVilla_API.Models.DTOs;

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; } = true;
    public int StatusCode { get; set; }
    public List<string> ErrorMessages { get; set; } = new();
    public T? Result { get; set; }
}

public class ApiResponse : ApiResponse<object?> { }