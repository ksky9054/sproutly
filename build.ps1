param([switch]$Test,[switch]$Preview)
$ErrorActionPreference = 'Stop'
if (!$PSScriptRoot) { $PSScriptRoot = $PWD.Path }
Push-Location $PSScriptRoot
try {
    $framework = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
    $facade = "${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\Facades\System.Runtime.dll"
    $refs = 'Media','Foundation','Graphics','Globalization','Storage' | ForEach-Object { "/r:$env:WINDIR\System32\WinMetadata\Windows.$_.winmd" }
    New-Item -ItemType Directory -Force bin | Out-Null
    & "$framework\csc.exe" /nologo /nowarn:1701 "/r:$facade" /r:System.Runtime.WindowsRuntime.dll @refs /target:winexe /optimize+ /win32icon:assets/sproutly.ico /resource:assets/sproutly.png,sproutly.png /out:bin/Sproutly.exe src\*.cs
    if ($LASTEXITCODE) { throw 'Compilation failed' }
    if ($Test -or $Preview) {
        $options = if ($Preview) {'--test --preview'} else {'--test'}
        $p = Start-Process -FilePath "$PSScriptRoot\bin\Sproutly.exe" -ArgumentList $options -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -Wait -PassThru
        if ($p.ExitCode) { throw "Test failed ($($p.ExitCode))" }
        $offline = Start-Process -FilePath "$PSScriptRoot\bin\Sproutly.exe" -ArgumentList '--test --templates-only' -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -Wait -PassThru
        if ($offline.ExitCode) { throw "Template test failed ($($offline.ExitCode))" }
        Write-Output 'Tests passed with normal recognition and with Windows OCR disabled'
    }
} finally { Pop-Location }
