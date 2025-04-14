param (
    [string]$username
)

$password = Read-Host "Inserisci la password" -AsSecureString
$baseDestinationFolder = "C:\Beta80\release"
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
Write-Host "Inizio dello script Landscape.ps1"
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
    } else {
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
} else {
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
Write-Host "Impostazione delle variabili d'ambiente da .env..."
Write-Host "==============================================================================="

# Percorso del file .env
$envFilePath = Join-Path -Path $baseDestinationFolder -ChildPath "\Landscape\Microservizi\AccessControl\.env"

# Verifica l'esistenza del file .env
if (-not (Test-Path -Path $envFilePath)) {
    Write-Host "Errore: Il file .env non esiste al percorso $envFilePath." -ForegroundColor Red
    exit 1
}

# Leggi il contenuto del file .env
$envFileContent = Get-Content -Path $envFilePath

# Imposta le variabili d'ambiente
foreach ($line in $envFileContent) {
    if ($line -match "^(.*?)=(.*)$") {
        $name = $matches[1]
        $value = $matches[2]
        [System.Environment]::SetEnvironmentVariable($name, $value, [System.EnvironmentVariableTarget]::Machine)
    }
}

# Verifica che le variabili d'ambiente siano state impostate correttamente
$allVariablesSet = $true
foreach ($line in $envFileContent) {
    if ($line -match "^(.*?)=(.*)$") {
        $name = $matches[1]
        $expectedValue = $matches[2]
        $actualValue = [System.Environment]::GetEnvironmentVariable($name, [System.EnvironmentVariableTarget]::Machine)
        if ($actualValue -ne $expectedValue) {
            Write-Output "Errore: La variabile d'ambiente '$name' non è stata impostata correttamente."
            $allVariablesSet = $false
        }
    }
}

if ($allVariablesSet) {
    Write-Output "Tutte le variabili d'ambiente sono state impostate correttamente."
} else {
    Write-Output "Alcune variabili d'ambiente non sono state impostate correttamente."
    return;
}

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
} catch {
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
} catch {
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
    } catch {
        Write-Host "Errore durante il deploy per $($subfolder.FullName): $_" -ForegroundColor Red
        exit 1
    }
}

Write-Host "Deploy completato per tutte le sottocartelle di Microservizi."

Write-Host "==============================================================================="
Write-Host "Verifica dell'esistenza della rete Docker 'landscape_default'..."
Write-Host "==============================================================================="

# Verifica dell'esistenza della rete Docker 'landscape_default'
try {
    $networkExists = docker network ls --filter "name=^landscape_default$" --format "{{.Name}}" | Select-String -Pattern "^landscape_default$"
    if ($networkExists) {
        Write-Host "La rete 'landscape_default' esiste. Rimozione in corso..."
        docker network rm landscape_default
        Write-Host "Rete 'landscape_default' rimossa con successo."
    } else {
        Write-Host "La rete 'landscape_default' non esiste. Nessuna azione necessaria."
    }
} catch {
    Write-Host "Errore durante la verifica o la rimozione della rete 'landscape_default': $_" -ForegroundColor Red
    exit 1
}

Write-Host "==============================================================================="
Write-Host "Esecuzione di docker-compose up --build con isolamento Hyper-V nella directory Docker..."
Write-Host "==============================================================================="

# Percorso della cartella Docker
$dockerComposeFolder = "C:\Beta80\release\Landscape\Docker"

# Verifica se la cartella esiste
if (-not (Test-Path $dockerComposeFolder -PathType Container)) {
    Write-Host "Errore: la cartella Docker non esiste al percorso $dockerComposeFolder." -ForegroundColor Red
    exit 1
}

# Spostati nella directory Docker ed esegui il comando docker-compose
try {
    Set-Location -Path $dockerComposeFolder
    docker-compose up --build
    Write-Host "Comando docker-compose up --build eseguito con successo con isolamento Hyper-V."
} catch {
    Write-Host "Errore durante l'esecuzione di docker-compose: $_" -ForegroundColor Red
    exit 1
}

Write-Host "==============================================================================="
Write-Host "Script Landscape.ps1 completato con successo."
Write-Host "==============================================================================="

# Fine dello script
# Assicurati di eseguire questo script con i privilegi necessari per evitare problemi di autorizzazione.
# Puoi eseguire questo script in PowerShell con il comando:
# .\Landscape.ps1 -username "tuo_username"
# Assicurati di sostituire "tuo_username" con le credenziali corrette.
# Inoltre, assicurati di avere i permessi necessari per eseguire i comandi e accedere alle cartelle specificate.
# Se hai bisogno di eseguire questo script con privilegi elevati, puoi farlo in PowerShell come amministratore.
# Assicurati di avere installato Git, NuGet e Docker prima di eseguire questo script.




