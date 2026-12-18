# EventApp — BFF exam project

Standalone System Integration exam demo: one Backend-for-Frontend aggregates **Programme** and **Attendance** for two client shapes (mobile programme vs organiser overview), compared conceptually with direct client-to-service calls.

## Layout

```text
exam/
├── EventApp.sln
├── docker-compose.yml
├── services/
│   ├── programme/     # owns sessions / rooms          → :5101
│   ├── attendance/    # owns check-ins / venue         → :5102
│   └── bff/           # aggregates + reshapes + auth   → :5100
└── tests/             # BFF behaviour (WireMock stubs)
```

## Demo event

All seed data uses event id:

`aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa`

## Run with Docker

```bash
docker compose up --build
```

| Service | URL |
|---|---|
| BFF Swagger | http://localhost:5100/swagger |
| Programme | http://localhost:5101/swagger |
| Attendance | http://localhost:5102/swagger |

### Token + happy path

```bash
# 1) Demo JWT (teaching faucet — not a real IdP)
curl -sS -X POST http://localhost:5100/faucet \
  -H "Content-Type: application/json" \
  -d "{\"claims\":{\"sub\":\"mobile-user\",\"role\":\"attendee\"}}"

# 2) Mobile-shaped programme (paste token)
curl -i http://localhost:5100/mobile/events/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/programme \
  -H "Authorization: Bearer PASTE_TOKEN"

# 3) Organiser overview
curl -i http://localhost:5100/organiser/events/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/overview \
  -H "Authorization: Bearer PASTE_TOKEN"

# 4) Partial failure: attendance forced down, programme still returned
curl -i "http://localhost:5100/organiser/events/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/overview?forceAttendanceFailure=true" \
  -H "Authorization: Bearer PASTE_TOKEN"
```

### Direct calls (comparison baseline)

```bash
curl -i http://localhost:5101/api/events/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/programme
curl -i http://localhost:5102/api/events/aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa/attendance
```

Direct service ports are intentionally open (no JWT) so the synopsis can discuss auth-boundary trade-offs: BFF as the authenticated edge vs client talking to every service.

## Run locally without Docker

Three terminals from `exam/`:

```bash
dotnet run --project services/programme --launch-profile http
dotnet run --project services/attendance --launch-profile http
dotnet run --project services/bff --launch-profile http
```

## Tests

```bash
dotnet test EventApp.sln
```

Current automated coverage focuses on the BFF:

- compact mobile payload shape
- organiser aggregation when both dependencies are healthy
- partial failure when Attendance returns 503
- unauthorized access without a Bearer token


Latency test

```bash
dotnet test EventApp.sln --filter "FullyQualifiedName~LatencyComparisonTests" --logger "console;verbosity=detailed"
```