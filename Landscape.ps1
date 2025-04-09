param (
    [string]$username,
    [string]$password
)

$repositories = @{
    "http://172.18.0.144/Landscape/Landscape/_git/Landscape" = "Landscape"
} 

Write-Host "==============================================================================="
Write-Host "Inizio dello script Landscape.ps1"
Write-Host "==============================================================================="

# Log per descrivere cosa sta facendo lo script
Write-Host "Determinazione del sistema operativo..."
# Determina se si è su Windows o Unix
$IsWindowsOS = $env:OS -eq "Windows_NT"

Write-Host "Impostazione del percorso di destinazione in base al sistema operativo..."
# Verifica se si è su Windows o Unix e adatta il percorso di destinazione
if ($IsWindowsOS) {
    $baseDestinationFolder = "C:\Beta80\release"
}
else {
    $baseDestinationFolder = "/home/beta80/release"

    Write-Host "Verifica se il comando sudo è disponibile su Unix..."
    # Verifica se il comando sudo è disponibile su Unix
    if (-not $IsWindowsOS -and -not (Get-Command sudo -ErrorAction SilentlyContinue)) {
        Write-Host "Errore: il comando 'sudo' non è disponibile. Non è possibile creare la cartella con privilegi elevati."
        exit 1
    }

}

Write-Host "Creazione della cartella di destinazione se non esiste..."
# Creazione della cartella di destinazione generale con privilegi elevati
if (-not (Test-Path $baseDestinationFolder -PathType Container)) {
    try {
        if ($IsWindowsOS) {
            Start-Process -FilePath "powershell.exe" -ArgumentList "-NoProfile", "-Command", "New-Item -Path '$baseDestinationFolder' -ItemType Directory -Force" -Verb RunAs -Wait
        }
        else {
            sudo mkdir -p $baseDestinationFolder
        }
        Write-Host "Cartella creata con successo: $baseDestinationFolder"
    }
    catch {
        Write-Host "Errore durante la creazione della cartella con privilegi elevati: $_"
        exit 1
    }
}

# Scarica nuget.exe se non esiste già
$nugetPath = Join-Path -Path $baseDestinationFolder -ChildPath "nuget.exe"
if (-not (Test-Path $nugetPath)) {
    Write-Host "Scaricamento di nuget.exe in $nugetPath..."
    try {
        Invoke-WebRequest -Uri "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe" -OutFile $nugetPath
        Write-Host "nuget.exe scaricato con successo in $nugetPath"
    }
    catch {
        Write-Host "Errore durante il download di nuget.exe: $_" -ForegroundColor Red
        return;
    }
}

Write-Host "Inizio clonazione dei repository..."
# Funzione per mostrare lo stato di avanzamento
function Show-Progress($message, $current, $total) {
    Write-Host "$message [$current / $total]"
}

# Itera attraverso gli URL dei repository e clonali nelle cartelle corrispondenti
foreach ($repositoryUrl in $repositories.Keys) {
    $destinationFolder = Join-Path -Path $baseDestinationFolder -ChildPath $repositories[$repositoryUrl]

    Show-Progress "Clonazione di ${repositoryUrl}" ($repositories.Keys.IndexOf($repositoryUrl) + 1) $repositories.Count

    try {
        $authUrl = $repositoryUrl -replace "^(http[s]?://)", "`$1${username}:${password}@"
        git clone $authUrl $destinationFolder -b Release
        Write-Host "Clonazione completata: $destinationFolder"
    }
    catch {
        Write-Host "Errore durante la clonazione di ${repositoryUrl}: $_" -ForegroundColor Red
    }
}

Write-Host "Tutte le operazioni di clonazione dei repository sono state completate."
Write-Host "==============================================================================="

Write-Host "Ripristino della solution nella cartella Microservizi..."
$microserviziFolder = Join-Path -Path $baseDestinationFolder -ChildPath "Landscape\Microservizi"
Write-Host "Percorso della cartella Microservizi: $microserviziFolder"
if (-not (Test-Path $microserviziFolder -PathType Container)) {
    Write-Host "Errore: la cartella Microservizi non esiste." -ForegroundColor Red
    exit 1
}
$solutionFile = Get-ChildItem -Path $microserviziFolder -Recurse -Filter "*.sln" | Select-Object -First 1

if ($null -eq $solutionFile) {
    Write-Host "Errore: Nessun file .sln trovato nella cartella Microservizi." -ForegroundColor Red
    exit 1
}

Write-Host "Trovato il file solution: $($solutionFile.FullName)"
try {
    Write-Host "Ripristino dei pacchetti NuGet per la solution..."
    & $nugetPath restore $solutionFile.FullName
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Errore durante il ripristino dei pacchetti NuGet per la solution." -ForegroundColor Red
        exit 1
    }
    Write-Host "Ripristino completato con successo per la solution."
} catch {
    Write-Host "Errore durante il ripristino della solution: $_" -ForegroundColor Red
    exit 1
}

Write-Host "Esecuzione della build per la solution..."
$msbuildPath = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe"

if (-not (Test-Path $msbuildPath)) {
    Write-Host "Errore: MSBuild non trovato al percorso $msbuildPath" -ForegroundColor Red
    exit 1
}

try {
    & $msbuildPath $solutionFile.FullName /p:Configuration=Release /p:Platform="Any CPU"
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Errore durante la build della solution: $($solutionFile.FullName)" -ForegroundColor Red
        exit 1
    }
    Write-Host "Build completata con successo per la solution: $($solutionFile.FullName)"
} catch {
    Write-Host "Errore durante la build della solution: $_" -ForegroundColor Red
    exit 1
}

Write-Host "Inizio del deploy per ogni sottocartella di Microservizi..."
$microserviziSubfolders = Get-ChildItem -Path $microserviziFolder -Directory

foreach ($subfolder in $microserviziSubfolders) {
    $publishProfilePath = Join-Path -Path $subfolder.FullName -ChildPath "Properties\PublishProfiles\FolderProfile.pubxml"

    if (-not (Test-Path $publishProfilePath)) {
        Write-Host "Nessun file FolderProfile.pubxml trovato in $($subfolder.FullName). Skipping..." -ForegroundColor Yellow
        continue
    }

    Write-Host "Trovato il file FolderProfile.pubxml in $($subfolder.FullName). Esecuzione del deploy..."
    try {
        & $msbuildPath $solutionFile.FullName `
            /p:DeployOnBuild=true `
            /p:PublishProfile=$publishProfilePath `
            /p:Configuration=Release `
            /p:Platform="Any CPU" `
            /p:VisualStudioVersion=16.0 `
            /p:AllowUntrustedCertificate=true `
            /p:UseWPP_CopyWebApplication=true `
            /p:PipelineDependsOnBuild=false
        if ($LASTEXITCODE -ne 0) {
            Write-Host "Errore durante il deploy per $($subfolder.FullName)." -ForegroundColor Red
            exit 1
        }
        Write-Host "Deploy completato con successo per $($subfolder.FullName)."
    } catch {
        Write-Host "Errore durante il deploy per $($subfolder.FullName): $_" -ForegroundColor Red
        exit 1
    }
}

Write-Host "Deploy completato per tutte le sottocartelle di Microservizi."
Write-Host "==============================================================================="



