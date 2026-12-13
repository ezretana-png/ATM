using ATM.Application.DTOs;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace ATM.Api.IntegrationTests;

public class AccountsControllerTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AccountsControllerTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAccounts_ReturnsSuccessAndData()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts");

        // Assert
        response.EnsureSuccessStatusCode(); // Valida que sea 200 OK
        var accounts = await response.Content.ReadFromJsonAsync<AccountDto[]>();

        Assert.NotNull(accounts);
        Assert.Equal(2, accounts.Length); // Sabemos que hay 2 por el SeedData
    }

    [Fact]
    public async Task Withdraw_InsufficientFunds_ReturnsConflict()
    {
        // Arrange
        var accountId = Guid.Parse("11111111-1111-1111-1111-111111111111"); // Cuenta con 1000
        var request = new WithdrawRequest(5000m); // Intentamos retirar más de lo que hay

        // Act
        var response = await _client.PostAsJsonAsync($"/api/accounts/{accountId}/withdraw", request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode); // Esperamos 409 Conflict
    }

    [Fact]
    public async Task Deposit_ValidAmount_ReturnsNoContent()
    {
        // Arrange
        var accountId = Guid.Parse("22222222-2222-2222-2222-222222222222"); // Cuenta con 500
        var request = new DepositRequest(100m);

        // Act
        var response = await _client.PostAsJsonAsync($"/api/accounts/{accountId}/deposit", request);

        // Assert
        // Esta línea captura el cuerpo del error si el código no es 204
        var errorContent = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == System.Net.HttpStatusCode.NoContent,
            $"Se esperaba NoContent (204) pero se obtuvo {response.StatusCode}. Detalle: {errorContent}");
    }

    [Fact]
    public async Task Withdraw_InvalidAmount_ReturnsBadRequest()
    {
        // Arrange
        var accountId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var request = new WithdrawRequest(-50m); // Monto negativo (FluentValidation debe fallar)

        // Act
        var response = await _client.PostAsJsonAsync($"/api/accounts/{accountId}/withdraw", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); // Esperamos 400 Bad Request
    }
}
