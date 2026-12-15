# Class-34: Kafka Log Pipeline — Producer/Consumer with Docker Compose

A complete Apache Kafka round-trip in ASP.NET Core: a **publisher** API accepts log entries over HTTP and produces them to a Kafka topic (Confluent.Kafka, idempotent producer), a **consumer** hosted service reads the topic back with manual offset commits and prints color-coded logs — all backed by a single-node KRaft broker from `docker-compose.yml`.

See [class-34/README.md](./class-34/README.md) for the full guide.

## Concepts covered

| Concept | Meaning |
| --- | --- |
| **Idempotent producer** | `Acks.All` + `EnableIdempotence` so retries can't duplicate messages; key = `{service}-{guid}`, JSON (camelCase) value, custom `producer`/`sent-at` headers. |
| **Consumer group** | `GroupId` + `AutoOffsetReset.Earliest`; subscribed manually in a `BackgroundService` consume loop. |
| **Manual commit** | `EnableAutoCommit=false` — offset committed only *after* the message is processed and printed, so crashes don't lose logs. |
| **Validation gate** | Publisher validates level/service/message and returns **400** with the collected errors before anything is produced. |
| **KRaft broker** | Single-node `apache/kafka` in Compose (broker+controller roles, `PLAINTEXT://localhost:9092`) — no Zookeeper. |

## Projects

| Project | What it teaches |
| --- | --- |
| `publisher` (:5007) | Minimal API `POST /api/logs` → validation → `LogProducer.ProduceAsync` → `202` with topic/partition/offset. |
| `consumer` (:5038) | `LogConsumer` hosted service: consume → parse → color-coded console output by level → manual commit. |
| `docker-compose.yml` | The Kafka broker both apps talk to. |

## How to run

```bash
cd class-34
docker compose up -d                 # Kafka on localhost:9092
dotnet run --project consumer        # terminal 1: prints logs as they arrive
dotnet run --project publisher       # terminal 2: http://localhost:5007
# POST /api/logs (see publisher/publisher.http) and watch the consumer terminal
```
