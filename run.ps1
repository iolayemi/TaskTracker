#!/usr/bin/env pwsh
<#
.SYNOPSIS
  Convenience runner for Task Tracker.
.PARAMETER Command
  local    - dotnet run the API (default)
  docker   - docker compose up --build
  test     - run all tests
  coverage - run tests with coverage and open report
  ef-add   - add an EF migration; requires -Name
.EXAMPLE
  ./run.ps1 local
  ./run.ps1 docker
  ./run.ps1 test
  ./run.ps1 coverage
  ./run.ps1 ef-add -Name AddSomething
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('local', 'docker', 'docker-down', 'test', 'coverage', 'ef-add')]
    [string]$Command = 'local',

    [string]$Name
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

switch ($Command) {
    'local' {
        Write-Host "Starting API at http://localhost:5080  (Swagger: /swagger)" -ForegroundColor Cyan
        dotnet run --project (Join-Path $root 'src/TaskTracker.Api')
    }
    'docker' {
        Write-Host "docker compose up --build" -ForegroundColor Cyan
        docker compose -f (Join-Path $root 'docker/docker-compose.yml') up --build
    }
    'docker-down' {
        docker compose -f (Join-Path $root 'docker/docker-compose.yml') down -v
    }
    'test' {
        dotnet test (Join-Path $root 'TaskTracker.slnx') --nologo
    }
    'coverage' {
        $results = Join-Path $root 'TestResults'
        if (Test-Path $results) { Remove-Item $results -Recurse -Force }
        dotnet test (Join-Path $root 'TaskTracker.slnx') `
            --nologo `
            --collect:"XPlat Code Coverage" `
            --results-directory $results `
            --settings (Join-Path $root 'coverlet.runsettings')
        $cobertura = Get-ChildItem -Path $results -Filter 'coverage.cobertura.xml' -Recurse |
            Select-Object -First 1
        if ($cobertura) {
            Write-Host "`nCoverage report: $($cobertura.FullName)" -ForegroundColor Green
            Write-Host "Use 'reportgenerator -reports:$($cobertura.FullName) -targetdir:coverage-html'" -ForegroundColor DarkGray
        }
    }
    'ef-add' {
        if (-not $Name) { throw "Provide -Name <MigrationName>" }
        dotnet ef migrations add $Name `
            --project (Join-Path $root 'src/TaskTracker.Infrastructure') `
            --startup-project (Join-Path $root 'src/TaskTracker.Api') `
            --output-dir Persistence/Migrations
    }
}
