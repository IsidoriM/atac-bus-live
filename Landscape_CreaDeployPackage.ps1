param (
    [string]$username
)

$password = Read-Host "Inserisci la password" -AsSecureString
$baseDestinationFolder = "C:\Beta80\Release"
$possibleMsBuildPaths = @(
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
)
$repositories = @{
    "http://172.18.0.144/Landscape/Landscape/_git/Landscape" = "Landscape"
} 

Write-Host "==============================================================================="
Write-Host "Inizio dello script Landscape_CreaDeployPackage.ps1"
Write-Host "==============================================================================="

Write-Host "Creazione della cartella di destinazione se non esiste..."
# Creazione della cartella di destinazione generale con privilegi elevati
if (-not (Test-Path $baseDestinationFolder -PathType Container)) {
    try {
        Start-Process -FilePath "powershell.exe" -ArgumentList "-NoProfile", "-Command", "New-Item -Path '$baseDestinationFolder' -ItemType Directory -Force" -Verb RunAs -Wait
        Write-Host "Cartella creata con successo: $baseDestinationFolder"
    }
    catch {
        Write-Host "Errore durante la creazione della cartella con privilegi elevati: $_"
        exit 1
    }
}

Write-Host "==============================================================================="
Write-Host "Verifica della presenza di MSBuild..."
Write-Host "==============================================================================="

# Verifica se MSBuild esiste nel percorso predefinito
function Get-MSBuildPath {
    # Cerca msbuild.exe nei percorsi registrati in PATH
    $msbuildPath = Get-Command msbuild.exe -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source

    if (-not $msbuildPath) {
        foreach ($path in $possibleMsBuildPaths) {
            if (Test-Path $path) {
                $msbuildPath = $path
                break
            }
        }
    }

    if ($msbuildPath) {
        Write-Host "MSBuild trovato al percorso: $msbuildPath" -ForegroundColor Green
        return $msbuildPath
    }
    else {
        Write-Host "MSBuild non trovato. Assicurati che sia installato." -ForegroundColor Red
        return $null
    }
}
$msbuildPath = Get-MSBuildPath

Write-Host "==============================================================================="
write-host "Download nuget..."
Write-Host "==============================================================================="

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

Write-Host "==============================================================================="
write-host "Download git..."
Write-Host "==============================================================================="

# Verifica se Git è già installato nel sistema
$gitCommand = Get-Command git -ErrorAction SilentlyContinue
if ($gitCommand) {
    $systemGitPath = $gitCommand.Source
    Write-Host "Git è già installato nel sistema: $systemGitPath"
    $gitPath = $systemGitPath
}
else {
    # Scarica Git se non esiste già
    $gitPath = Join-Path -Path $baseDestinationFolder -ChildPath "PortableGit\bin\git.exe"
    if (-not (Test-Path $gitPath)) {
        Write-Host "Scaricamento di Git in $baseDestinationFolder..."
        try {
            $gitZipPath = Join-Path -Path $baseDestinationFolder -ChildPath "PortableGit-2.49.0-64-bit.7z.exe"
            Invoke-WebRequest -Uri "https://github.com/git-for-windows/git/releases/download/v2.49.0.windows.1/PortableGit-2.49.0-64-bit.7z.exe" -OutFile $gitZipPath
            Write-Host "Git scaricato con successo in $gitZipPath. Estrazione in corso..."
            
            # Percorso di estrazione
            $gitExtractPath = Join-Path -Path $baseDestinationFolder -ChildPath "git"

            # Esegui l'estrazione utilizzando il file autoestraente con /VERYSILENT
            Start-Process -FilePath $gitZipPath -ArgumentList "/VERYSILENT", "/DIR=$gitExtractPath" -Wait
            Write-Host "Git estratto con successo in $gitExtractPath."
        }
        catch {
            Write-Host "Errore durante il download o l'estrazione di Git: $_" -ForegroundColor Red
            exit 1
        }
    }
}

Write-Host "==============================================================================="
write-host "Clonazione dei repository..."
Write-Host "==============================================================================="

Write-Host "Inizio clonazione dei repository..."
# Funzione per mostrare lo stato di avanzamento
function Show-Progress($message, $current, $total) {
    Write-Host "$message [$current / $total]"
}

# Converti la password in una stringa in chiaro
$plainPassword = [Runtime.InteropServices.Marshal]::PtrToStringAuto(
    [Runtime.InteropServices.Marshal]::SecureStringToBSTR($password)
)

# Itera attraverso gli URL dei repository e clonali nelle cartelle corrispondenti
foreach ($repositoryUrl in $repositories.Keys) {
    $destinationFolder = Join-Path -Path $baseDestinationFolder -ChildPath $repositories[$repositoryUrl]

    Show-Progress "Clonazione di ${repositoryUrl}" ($repositories.Keys.IndexOf($repositoryUrl) + 1) $repositories.Count

    try {
        $authUrl = $repositoryUrl -replace "^(http[s]?://)", "`$1${username}:${plainPassword}@"
        & $gitPath clone $authUrl $destinationFolder -b Release
        Write-Host "Clonazione completata: $destinationFolder"
    }
    catch {
        Write-Host "Errore durante la clonazione di ${repositoryUrl}: $_" -ForegroundColor Red
    }
}

Write-Host "Tutte le operazioni di clonazione dei repository sono state completate."

Write-Host "==============================================================================="
Write-Host "Ripristino della solution nella cartella Microservizi..."
Write-Host "==============================================================================="

# Percorso della cartella Microservizi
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
}
catch {
    Write-Host "Errore durante il ripristino della solution: $_" -ForegroundColor Red
    exit 1
}

Write-Host "Esecuzione della build per la solution..."
try {
    # Usa il percorso di MSBuild determinato (scaricato o predefinito)
    & $msbuildPath $solutionFile.FullName /p:Configuration=Release /p:Platform="Any CPU"
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Errore durante la build della solution: $($solutionFile.FullName)" -ForegroundColor Red
        exit 1
    }
    Write-Host "Build completata con successo per la solution: $($solutionFile.FullName)"
}
catch {
    Write-Host "Errore durante la build della solution: $_" -ForegroundColor Red
    exit 1
}

Write-Host "Inizio del deploy per ogni sottocartella di Microservizi..."
$microserviziSubfolders = Get-ChildItem -Path $microserviziFolder -Directory

foreach ($subfolder in $microserviziSubfolders) {
    $publishProfilePath = Join-Path -Path $subfolder.FullName -ChildPath "Properties\PublishProfiles\FolderProfile.pubxml"
    $appPublishPath = Join-Path -Path $subfolder.FullName -ChildPath "bin\app.publish"

    # Salta il deploy se la cartella app.publish esiste già
    if (Test-Path $appPublishPath) {
        Write-Host "La cartella app.publish esiste già per $($subfolder.Name). Skipping deploy..." -ForegroundColor Yellow
        continue
    }    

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
    }
    catch {
        Write-Host "Errore durante il deploy per $($subfolder.FullName): $_" -ForegroundColor Red
        exit 1
    }
}

Write-Host "Deploy completato per tutte le sottocartelle di Microservizi."

Write-Host "==============================================================================="
Write-Host "Creazione Pacchetto di rilascio."
Write-Host "==============================================================================="

# Percorso della cartella di rilascio
$releaseFolder = "${baseDestinationFolder}\Package"
if (-not (Test-Path $releaseFolder)) {
    New-Item -Path $releaseFolder -ItemType Directory | Out-Null
}

# Percorso della cartella Landscape
$landscapeFolder = Join-Path -Path $baseDestinationFolder -ChildPath "Landscape"

# Percorso della cartella Microservizi
$microserviziFolder = Join-Path -Path $landscapeFolder -ChildPath "Microservizi"

# Percorso della cartella temporanea per il pacchetto
$tempPackageFolder = Join-Path -Path $releaseFolder -ChildPath "Beta80\Release\Landscape"
if (Test-Path $tempPackageFolder) {
    Remove-Item -Recurse -Force -Path $tempPackageFolder
}
New-Item -Path $tempPackageFolder -ItemType Directory -Force | Out-Null

# Copia lo script Landscape_Release.ps1
Write-Host "Copia dello script Landscape_Release.ps1..."
$releaseScriptPath = Join-Path -Path $landscapeFolder -ChildPath "Landscape_Release.ps1"
if (Test-Path $releaseScriptPath) {
    Copy-Item -Path $releaseScriptPath -Destination $tempPackageFolder
}
else {
    Write-Host "Errore: Landscape_Release.ps1 non trovato." -ForegroundColor Red
    exit 1
}

# Copia la cartella Microservizi
Write-Host "Copia della cartella Microservizi..."
$microserviziDestination = Join-Path -Path $tempPackageFolder -ChildPath "Microservizi"
New-Item -Path $microserviziDestination -ItemType Directory -Force | Out-Null

foreach ($subfolder in Get-ChildItem -Path $microserviziFolder -Directory) {
    $subfolderDestination = Join-Path -Path $microserviziDestination -ChildPath $subfolder.Name
    New-Item -Path $subfolderDestination -ItemType Directory -Force | Out-Null

    # Copia la cartella bin/app.publish
    $appPublishPath = Join-Path -Path $subfolder.FullName -ChildPath "bin\app.publish"
    if (Test-Path $appPublishPath) {
        Copy-Item -Path $appPublishPath -Destination (Join-Path -Path $subfolderDestination -ChildPath "bin/app.publish") -Recurse
    }
    else {
        Write-Host "Avviso: bin/app.publish non trovato per $($subfolder.Name)." -ForegroundColor Yellow
    }

    # Copia il Dockerfile
    $dockerfilePath = Join-Path -Path $subfolder.FullName -ChildPath "Dockerfile"
    if (Test-Path $dockerfilePath) {
        Copy-Item -Path $dockerfilePath -Destination $subfolderDestination
    }
    else {
        Write-Host "Avviso: Dockerfile non trovato per $($subfolder.Name)." -ForegroundColor Yellow
    }

    # Copia il file .dockerignore
    $dockerignorePath = Join-Path -Path $subfolder.FullName -ChildPath ".dockerignore"
    if (Test-Path $dockerignorePath) {
        Copy-Item -Path $dockerignorePath -Destination $subfolderDestination
    }
    else {
        Write-Host "Avviso: .dockerignore non trovato per $($subfolder.Name)." -ForegroundColor Yellow
    }

    # Copia il file .env
    $envFilePath = Join-Path -Path $subfolder.FullName -ChildPath ".env"
    if (Test-Path $envFilePath) {
        Copy-Item -Path $envFilePath -Destination $subfolderDestination
    }
    else {
        Write-Host "Avviso: .env non trovato per $($subfolder.Name)." -ForegroundColor Yellow
    }
}

# Copia la cartella Docker con il file docker-compose.yml
Write-Host "Copia della cartella Docker..."
$dockerFolderPath = Join-Path -Path $landscapeFolder -ChildPath "Docker"
$dockerDestination = Join-Path -Path $tempPackageFolder -ChildPath "Docker"
if (Test-Path $dockerFolderPath) {
    New-Item -Path $dockerDestination -ItemType Directory -Force | Out-Null
    $dockerComposePath = Join-Path -Path $dockerFolderPath -ChildPath "docker-compose.yml"
    if (Test-Path $dockerComposePath) {
        Copy-Item -Path $dockerComposePath -Destination $dockerDestination
    }
    else {
        Write-Host "Avviso: docker-compose.yml non trovato nella cartella Docker." -ForegroundColor Yellow
    }
}
else {
    Write-Host "Avviso: La cartella Docker non esiste." -ForegroundColor Yellow
}

# Crea il file .zip
Write-Host "Creazione del file .zip..."
$zipFilePath = Join-Path -Path $releaseFolder -ChildPath "Beta80_Release.zip"
if (Test-Path $zipFilePath) {
    Remove-Item -Path $zipFilePath -Force
}

Compress-Archive -Path (Join-Path -Path $releaseFolder -ChildPath "Beta80") -DestinationPath $zipFilePath


Write-Host "Pacchetto di rilascio creato con successo: $zipFilePath"

# Rimuovi la cartella temporanea
Remove-Item -Recurse -Force -Path (Join-Path -Path $releaseFolder -ChildPath "Beta80")

Write-Host "==============================================================================="
Write-Host "Script Landscape_CreaDeployPackage.ps1 completato con successo."
Write-Host "==============================================================================="


