## Endpoints principais
- `GET /api/AgendaDisponibilidade/configuracoes` — consulta configurações da agenda
- `GET /api/agendamentos` — lista agendamentos por período
- `POST /api/agendamentos` — cria um agendamento (candidato a publicar em `agenda.eventos`)
- `PATCH /api/agendamentos/{id}/cancelar` — cancela um agendamento (`Admin`)

## Autenticação e segurança
- A API usa autenticação em `AgendamentosController` (`[Authorize]`) e controle de perfil (`Admin` no cancelamento).
- Não versionar segredos reais, chaves de API ou `appsettings.Development.json` com credenciais no repositório.

## Testes
```powershell
dotnet test
