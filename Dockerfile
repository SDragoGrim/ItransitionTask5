FROM node:24-alpine AS client
WORKDIR /client
COPY itransitiontask5.client/package*.json ./
RUN npm ci
COPY itransitiontask5.client/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS server
WORKDIR /src
COPY ItransitionTask5.Server/ ./ItransitionTask5.Server/
RUN dotnet publish ItransitionTask5.Server/ItransitionTask5.Server.csproj -c Release -o /app -p:SkipClient=true

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=server /app ./
COPY --from=client /client/dist ./wwwroot
ENV ASPNETCORE_HTTP_PORTS=10000
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 10000
ENTRYPOINT ["dotnet", "ItransitionTask5.Server.dll"]
