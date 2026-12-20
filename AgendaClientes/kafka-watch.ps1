$container = "agendaclientes-kafka"
$topic = "agenda.eventos"

docker compose up -d


docker exec $container /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --create --if-not-exists --topic $topic --partitions 1 --replication-factor 1