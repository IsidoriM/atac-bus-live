#=====================================
FROM mcr.microsoft.com/windows/servercore:ltsc2019
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2019
WORKDIR /inetpub/wwwroot

# Copia i file della cartella fonts nella directory temporanea
COPY /fonts /temp-fonts

# Copia i font nella directory di sistema di Windows
RUN powershell -Command "Copy-Item -Path 'C:\\temp-fonts\\*' -Destination 'C:\\Windows\\Fonts' -Recurse -Force"

# Copia l'applicazione
COPY /bin/app.publish /inetpub/wwwroot

