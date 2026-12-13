using System;

namespace ATM.Application.DTOs;

public record AccountDto(
    Guid Id,
    string Name,
    decimal Balance
);
