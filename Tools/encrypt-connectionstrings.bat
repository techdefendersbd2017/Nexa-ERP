@echo off
rem Run as Administrator. Usage: encrypt-connectionstrings.bat "D:\Sites\NexaERP"
if "%~1"=="" (echo Give the site folder path & exit /b 1)
%windir%\Microsoft.NET\Framework64\v4.0.30319\aspnet_regiis.exe -pef "connectionStrings" "%~1" -prov "DataProtectionConfigurationProvider"
pause
