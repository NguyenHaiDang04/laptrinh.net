param([string]$Configuration = 'Release')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$root = $PSScriptRoot

$vswhere = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio\Installer\vswhere.exe'
$taskMSBuild = $null
if (Test-Path -LiteralPath $vswhere) {
    $taskMSBuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' |
        Select-Object -First 1
}
if (-not $taskMSBuild) { throw 'Can cai Visual Studio voi .NET desktop development.' }
$taskLocalDb = Get-Command SqlLocalDB.exe -ErrorAction SilentlyContinue
if (-not $taskLocalDb) { throw 'Can cai SQL Server Express LocalDB va them SqlLocalDB.exe vao PATH.' }
$taskVersions = & $taskLocalDb.Source versions
Write-Output $taskVersions
$taskInstalled = @($taskVersions | ForEach-Object {
    if ($_ -match '(\d+\.\d+\.\d+\.\d+)') { [version]$matches[1] }
})
$taskVersion = $taskInstalled | Where-Object { $_.Major -eq 16 } | Select-Object -First 1
if (-not $taskVersion) { $taskVersion = $taskInstalled | Sort-Object -Descending | Select-Object -First 1 }
if (-not $taskVersion) { throw 'Khong tim thay phien ban LocalDB da cai.' }

& $taskMSBuild (Join-Path $root 'BaiTap668.sln') /m /t:Build "/p:Configuration=$Configuration" /verbosity:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'Build khong thanh cong.' }

# Instance va thu muc rieng cho moi lan kiem thu.
$taskInstance = 'Bt668Verify_' + [guid]::NewGuid().ToString('N')
$taskTempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$taskTempDb = [IO.Path]::GetFullPath((Join-Path $taskTempRoot $taskInstance))
$images = Join-Path $root 'images'
[void][IO.Directory]::CreateDirectory($taskTempDb)
[void][IO.Directory]::CreateDirectory($images)
$created = $false
try {
    & $taskLocalDb.Source create $taskInstance $taskVersion.ToString(2)
    if ($LASTEXITCODE -ne 0) { throw 'Khong khoi tao duoc SQL Server LocalDB.' }
    $created = $true
    $connection = New-Object System.Data.SqlClient.SqlConnection(
        "Server=(localdb)\$taskInstance;Database=master;Integrated Security=True;Encrypt=False"
    )
    try {
        $taskConnected = $false
        foreach ($attempt in 1..3) {
            & $taskLocalDb.Source start $taskInstance
            try {
                $connection.Open()
                $taskConnected = $true
                break
            } catch {
                if ($attempt -lt 3) { Start-Sleep -Seconds 2 }
            }
        }
        if (-not $taskConnected) {
            $taskErrorLog = Join-Path $env:LOCALAPPDATA "Microsoft\Microsoft SQL Server Local DB\Instances\$taskInstance\error.log"
            if (Test-Path -LiteralPath $taskErrorLog) {
                $taskError = Get-Content -LiteralPath $taskErrorLog -Tail 60
                $taskError | Write-Output
                $taskError | Set-Content -LiteralPath (Join-Path $images 'localdb-startup.txt') -Encoding UTF8
            }
            throw 'LocalDB khong khoi dong duoc; xem images/localdb-startup.txt neu co.'
        }
        $sql = [IO.File]::ReadAllText((Join-Path $root 'Database\ScriptDB.sql'))
        foreach ($db in @('LibraryDB','ClinicDB','BilliardsDB')) {
            $taskLogName = $db + '_log'
            $file = (Join-Path $taskTempDb "$db.mdf").Replace("'", "''")
            $log = (Join-Path $taskTempDb ($taskLogName + '.ldf')).Replace("'", "''")
            $sql = $sql.Replace("CREATE DATABASE $db;", "CREATE DATABASE $db ON (NAME=N'$db', FILENAME=N'$file') LOG ON (NAME=N'$taskLogName', FILENAME=N'$log');")
        }
        foreach ($round in 1..2) {
            foreach ($batch in [regex]::Split($sql, '(?im)^\s*GO[ \t]*\r?$')) {
                if ([string]::IsNullOrWhiteSpace($batch)) { continue }
                $cmd = $connection.CreateCommand()
                try {
                    $cmd.CommandText = $batch
                    $cmd.CommandTimeout = 90
                    [void]$cmd.ExecuteNonQuery()
                } finally { $cmd.Dispose() }
            }
        }
    } finally { $connection.Dispose() }

    $exe = Join-Path $root "Verification\bin\$Configuration\Verification.exe"
    $configText = [IO.File]::ReadAllText((Join-Path $root 'Verification\App.config'))
    $configText = $configText.Replace('(localdb)\MSSQLLocalDB', "(localdb)\$taskInstance")
    [IO.File]::WriteAllText("$exe.config", $configText, (New-Object Text.UTF8Encoding($false)))

    $startInfo = New-Object Diagnostics.ProcessStartInfo
    $startInfo.FileName = $exe
    $startInfo.Arguments = '"' + $images + '"'
    $startInfo.UseShellExecute = $false
    $startInfo.CreateNoWindow = $true
    $startInfo.WindowStyle = [Diagnostics.ProcessWindowStyle]::Hidden
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.StandardOutputEncoding = New-Object Text.UTF8Encoding($false)
    $startInfo.StandardErrorEncoding = New-Object Text.UTF8Encoding($false)
    $process = New-Object Diagnostics.Process
    $process.StartInfo = $startInfo
    try {
        [void]$process.Start()
        $outputTask = $process.StandardOutput.ReadToEndAsync()
        $errorTask = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(120000)) {
            $process.Kill()
            $process.WaitForExit()
            throw 'Kiem thu qua 120 giay.'
        }
        $process.WaitForExit()
        [IO.File]::WriteAllText((Join-Path $images 'stdout.txt'), $outputTask.Result, (New-Object Text.UTF8Encoding($false)))
        [IO.File]::WriteAllText((Join-Path $images 'stderr.txt'), $errorTask.Result, (New-Object Text.UTF8Encoding($false)))
        Write-Output $outputTask.Result
        if ($errorTask.Result) { Write-Output $errorTask.Result }
        if ($process.ExitCode -ne 0) { throw 'Kiem thu khong dat; xem images/verification.txt.' }
    } finally { $process.Dispose() }
    foreach ($app in 'library','clinic','billiards') {
        foreach ($image in '01_main_screen.png','02_crud_screen.png','03_transaction_screen.png','04_report_screen.png','05_error_handling.png') {
            if (-not (Test-Path -LiteralPath (Join-Path $images "$app\$image"))) { throw "Thieu anh: $app/$image" }
        }
    }
    Write-Output ('Ket qua va 15 anh: ' + $images)
} finally {
    if ($created) {
        & $taskLocalDb.Source stop $taskInstance -k | Out-Null
        & $taskLocalDb.Source delete $taskInstance | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Khong xoa duoc instance kiem thu; giu file du lieu.' }
    }
    if ($taskInstance -notmatch '^Bt668Verify_[0-9a-f]{32}$' -or
        -not [string]::Equals([IO.Path]::GetDirectoryName($taskTempDb), $taskTempRoot.TrimEnd('\'), [StringComparison]::OrdinalIgnoreCase)) {
        throw 'Duong dan don dep CSDL tam khong hop le.'
    }
    if (Test-Path -LiteralPath $taskTempDb) { Remove-Item -LiteralPath $taskTempDb -Recurse -Force }
}

