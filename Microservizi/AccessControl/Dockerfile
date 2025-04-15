#=====================================
 FROM mcr.microsoft.com/windows/servercore:ltsc2019
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2019
WORKDIR /inetpub/wwwroot
COPY /bin/app.publish /inetpub/wwwroot
RUN mkdir /inetpub/wwwroot/logs
