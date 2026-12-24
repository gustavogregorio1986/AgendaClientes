$container = "agendaclientes-kafka"
$topic = "agenda.eventos"

docker compose restart api
Start-Sleep -Seconds 3
docker compose ps
docker compose logs --tail 50 api

dotnet run --project .\AgendaClientes\AgendaClientes.csproj --no-build

migration => quando tem muitas tabelas cria assim
Add-Migration AddEventosAgendaProcessados -Project AgendaClientes.Data -StartupProject AgendaClientes -Context AgendaClientesDbContext