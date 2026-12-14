param(
    [Parameter(Mandatory = $true)][string]$AdminPassword,
    [string]$AdminEmail = "admin@test.local",
    [string]$Database = "WaseetClaudeChatTest",
    [int]$Port = 5199
)
sqllocaldb start MSSQLLocalDB | Out-Null
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:$Port"
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=$Database;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
$env:Admin__Email = $AdminEmail
$env:Admin__Password = $AdminPassword
$env:Email__Enabled = "false"
Set-Location (Join-Path $PSScriptRoot "..\..\WaseetProject")
dotnet run --no-launch-profile
