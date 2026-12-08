FROM node:20 AS web
WORKDIR /web
COPY app/package*.json ./
RUN npm ci
COPY app/ .
RUN npx ng build

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS api
WORKDIR /src
COPY api/MiniDynamics.Api/ MiniDynamics.Api/
RUN dotnet publish MiniDynamics.Api -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:11.0
RUN apt-get update && apt-get install -y --no-install-recommends python3 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=api /out .
COPY --from=web /web/dist/minidynamics-ui/browser ./wwwroot
COPY sim/cabinet_sim.py ./sim/cabinet_sim.py
ENV PORT=8080
EXPOSE 8080
CMD ["sh", "-c", "python3 -u /app/sim/cabinet_sim.py & exec dotnet /app/MiniDynamics.Api.dll"]