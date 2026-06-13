param(
    [switch]$Coverage
)

$testProject = ".\tests\EnviosRapidosGT.Api.Tests\EnviosRapidosGT.Api.Tests.csproj"

if ($Coverage) {
    dotnet test $testProject --collect "XPlat Code Coverage"
} else {
    dotnet test $testProject
}
