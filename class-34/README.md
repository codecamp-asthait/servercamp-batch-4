# Class-34: Kafka Log Pipeline — Producer/Consumer with Docker Compose

A log-ingestion pipeline built end-to-end in one evening (Nov 4–5): an HTTP **publisher** validates and produces log entries to a Kafka topic; a **consumer** background service reads them back, prints them color-coded by level, and manually commits offsets. The broker itself is a single-node KRaft `apache/kafka` container from the root `docker-compose.yml`.

## Concepts covered

| Concept | Meaning | Where |
| --- | --- | --- |
| **Validation gate** | `POST /api/logs` checks level ∈ {DEBUG, INFO, WARN, ERROR, FATAL}, `service` required ≤100 chars, `message` required ≤1000 chars; any failure → **400 `{ errors }`** and nothing is produced. Valid → **202 Accepted** with topic/partition/offset/timestamp. | `publisher/Program.cs:11` |
| **Idempotent producer** | `ProducerConfig { Acks = All, EnableIdempotence = true, ClientId = "log-producer" }`; `IAsyncDisposable` flushes (10s) on dispose. | `publisher/Services/LogProducer.cs:19` |
| **Message shape** | Key `{service}-{guid}`, value = camelCase JSON of the request, headers `producer: learning-kafka` and `sent-at: <ISO-8601 UTC>`. Topic from `Kafka:Topic` config (default `logs`). | `LogProducer.cs:38` |
| **Consumer group & reset** | `GroupId` from `Kafka:ConsumerGroup` (default `log-consumer-group`), `AutoOffsetReset.Earliest` (new group reads from the beginning), `ClientId` per machine. | `consumer/Workers/LogConsumer.cs:19` |
| **Manual commit** | `EnableAutoCommit = false`; `Commit(result)` runs only after the entry is parsed and printed — a crash before commit redelivers rather than loses. | `LogConsumer.cs:24`, `:80` |
| **Consume loop** | `BackgroundService.ExecuteAsync`: `Subscribe(topic)`, blocking `Consume(stoppingToken)` loop, `JsonDocument` parsing by property name (case-insensitive), separate catches for `ConsumeException` / `JsonException` / generic, `Close()` on shutdown. | `LogConsumer.cs:31` |
| **Color-coded output** | INFO→green, WARN→yellow, ERROR→red, DEBUG→gray, else white: `[HH:mm:ss.fff] [LEVEL] [service] Partition:P Offset:O \| message`. | `LogConsumer.cs:59` |
| **KRaft broker (Compose)** | One `apache/kafka:latest` container acting as broker+controller (`KAFKA_PROCESS_ROLES`, quorum voter `1@localhost:9093`), `PLAINTEXT://localhost:9092` advertised, offsets replication factor 1. | `docker-compose.yml` |

**Known limitations:** the producer's `producer`/`sent-at` headers are not read by the consumer; `TryGetString` can return `null` into the non-nullable `LogEntry` strings (missing JSON fields → warnings/empty handling is manual); there is a single consumer with no partitioning/parallelism, rebalance, or dead-letter handling; topic creation is left to broker auto-create.

**Snapshot note:** the publisher branch adds the validation gate return (`400` before producing) — in the original Nov 4 code the collected `errors` list was never returned and invalid entries were published anyway.

## Projects

| Project | Role |
| --- | --- |
| `publisher` (:5007) | Minimal API (`POST /api/logs`) + `LogProducer` Singleton. Sample request in `publisher/publisher.http`. |
| `consumer` (:5038) | `LogConsumer` hosted service (no endpoints — output is console logs). |
| `docker-compose.yml` (class root) | Kafka broker both apps connect to via `Kafka:BootstrapServers` (`localhost:9092` in both `appsettings.json` files). |

## Suggested learning order

1. **Start the broker, then the consumer** — watch it subscribe and wait (Earliest reset means it will replay from the start).
2. **Send a log or two via the publisher** (`publisher.http`) — compare the `202` response (partition/offset) with the consumer's colored line and its committed-offset log.
3. **Break it on purpose** — POST an invalid level/oversized message (now 400s at the gate), and kill the consumer mid-stream to see redelivery from the last committed offset.

## How to run

```bash
cd class-34
docker compose up -d                          # Kafka KRaft broker on localhost:9092
dotnet run --project consumer                 # terminal 1 — consume + print + manual commit
dotnet run --project publisher                # terminal 2 — http://localhost:5007
# POST /api/logs from publisher/publisher.http and watch terminal 1
docker compose down                           # cleanup (add -v to wipe topic data)
```
