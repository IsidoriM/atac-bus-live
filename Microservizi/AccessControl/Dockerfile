#=====================================
 FROM mcr.microsoft.com/windows/servercore:ltsc2019
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2019
WORKDIR /inetpub/wwwroot
COPY ${source:-obj/Docker/publish} /inetpub/wwwroot
RUN	NET USER enel "Admin_2024!" /ADD
RUN	NET LOCALGROUP "Administrators" "enel" /add
RUN icacls 'c:/inetpub/wwwroot' /grant 'Everyone:(OI)(CI)F' /T
RUN cmd 

