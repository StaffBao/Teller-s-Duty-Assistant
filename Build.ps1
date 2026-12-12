param([Parameter(Mandatory=$true)][string]$GameDir,
      [string]$Output="$PSScriptRoot\bin",
      [string]$RuntimeDir,
      [ValidateSet('Release','ChangeTests')][string]$Mode='Release')
# Build with PowerShell 7 and its bundled Roslyn compiler. Reads local references only.
$ErrorActionPreference='Stop'
$base=$PSScriptRoot
$loader=Join-Path $GameDir 'MelonLoader'
$interop=Join-Path $loader 'Il2CppAssemblies'
# Use the loader's own runtime when available, or an installed x64 runtime.
if (!$IsWindows -or ![Environment]::Is64BitProcess) {throw 'Run with PowerShell 7 x64 on Windows.'}
$roots=@("$GameDir\dotnet","$loader\Dependencies\dotnet",$env:DOTNET_ROOT,"$env:ProgramFiles\dotnet")
if ($RuntimeDir) {
    $rt=Get-Item -LiteralPath $RuntimeDir
} else {
    foreach($folder in $roots) {
        if(!$folder){continue}
        $rt=Get-ChildItem -LiteralPath "$folder\shared\Microsoft.NETCore.App" -Directory -Filter '6.*' -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -match '^6\.0\.\d+$' } | Sort-Object { [version]$_.Name } | Select-Object -Last 1
        if($rt){ break }
    }
}
if (!$rt -or $rt.Name -notmatch '^6\.0\.\d+$' -or !(Test-Path -LiteralPath "$($rt.FullName)\System.Private.CoreLib.dll")) {
    throw 'Missing .NET 6 references. Supply -RuntimeDir pointing at shared\Microsoft.NETCore.App\6.0.x.'
}
if($Mode -eq 'Release' -and !(Test-Path -LiteralPath "$interop\Il2CppRuntime.dll")) {
    throw 'Launch the game with MelonLoader first and wait for IL2CPP bindings to be generated.'
}
foreach ($assembly in 'Microsoft.CodeAnalysis','Microsoft.CodeAnalysis.CSharp') {
    [void][Reflection.Assembly]::LoadFrom("$PSHOME\$assembly.dll")
}
$refs=[Collections.Generic.List[Microsoft.CodeAnalysis.MetadataReference]]::new()
$trees=[Collections.Generic.List[Microsoft.CodeAnalysis.SyntaxTree]]::new()
$libs=@(Get-ChildItem -LiteralPath $rt.FullName -Filter '*.dll')
$parse=[Microsoft.CodeAnalysis.CSharp.CSharpParseOptions]::Default.WithLanguageVersion([Microsoft.CodeAnalysis.CSharp.LanguageVersion]::CSharp10)
if ($Mode -eq 'ChangeTests') {
    $sources=Get-Item -LiteralPath "$base\src\Change.cs","$base\tests\ChangeTests.cs"
    $name='ChangeTests'
    $kind=[Microsoft.CodeAnalysis.OutputKind]::ConsoleApplication
} else {
    $libs+=@(Get-Item -LiteralPath "$loader\net6\MelonLoader.dll","$loader\net6\Il2CppInterop.Runtime.dll")
    $libs+=@(Get-ChildItem -LiteralPath $interop -Filter '*.dll' | Where-Object Name -Match '^(Unity|Il2Cpp|Assembly-CSharp)')
    $sources=@(Get-ChildItem -LiteralPath "$base\src" -Filter '*.cs' | Sort-Object Name)
    $name='TellerAssistant'
    $kind=[Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary
}
foreach($file in $libs) {
    try { [void][Reflection.AssemblyName]::GetAssemblyName($file.FullName) }
    catch [BadImageFormatException] { continue }
    $refs.Add([Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($file.FullName))
}
foreach($src in $sources) {
    $trees.Add([Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($src.FullName),$parse,$src.Name))
}
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new($kind).WithOptimizationLevel([Microsoft.CodeAnalysis.OptimizationLevel]::Release).WithDeterministic($true)
$build=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create($name,$trees,$refs,$options)
[void][IO.Directory]::CreateDirectory($Output)
$stream=[IO.MemoryStream]::new()
try {
    $result=$build.Emit($stream)
    $result.Diagnostics | Where-Object Severity -in @('Warning','Error') | ForEach-Object ToString
    if(!$result.Success){throw 'Compilation failed'}
    [IO.File]::WriteAllBytes("$Output\$name.dll",$stream.ToArray())
} finally { $stream.Dispose() }
if ($Mode -eq 'ChangeTests') {
    $config=@{runtimeOptions=@{tfm='net6.0';framework=@{name='Microsoft.NETCore.App';version=$rt.Name}}}
    [IO.File]::WriteAllText("$Output\$name.runtimeconfig.json",($config | ConvertTo-Json -Depth 4))
    & "$($rt.Parent.Parent.Parent.FullName)\dotnet.exe" "$Output\$name.dll"
    if($LASTEXITCODE -ne 0){throw 'Change tests failed'}
}
(Get-FileHash -LiteralPath "$Output\$name.dll").Hash
