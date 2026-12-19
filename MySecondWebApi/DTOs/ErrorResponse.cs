namespace MySecondWebApi.DTOs;


public record ErrorResponse
(
    int Status,
    string Message,
    DateTime TimeStamp
);